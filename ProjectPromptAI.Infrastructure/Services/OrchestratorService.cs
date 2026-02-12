using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.Services;

public class OrchestratorService : IOrchestratorService
{
    private readonly IProjectAnalyzer _projectAnalyzer;
    private readonly IPromptGenerator _promptGenerator;
    private readonly IQAService _qaService;
    private readonly IAIProvider _aiProvider;

    public OrchestratorService(
        IProjectAnalyzer projectAnalyzer,
        IPromptGenerator promptGenerator,
        IQAService qaService, 
        IAIProvider aiProvider)
    {
        _projectAnalyzer = projectAnalyzer;
        _promptGenerator = promptGenerator;
        _qaService = qaService;
        _aiProvider = aiProvider;
    }

    public async Task<ProjectContext> ScanProjectAsync(string path)
    {
        return await _projectAnalyzer.AnalyzeAsync(path);
    }

    public async Task<(string Prompt, PromptScore Score)> GenerateOptimizedPromptAsync(ProjectContext context, string userRequest)
    {
        // 0. Intelligent Context Refinement
        // Get relevant files (these are currently unsorted from analyzer, we should probably improve analyzer to sort them)
        // For now, let's trust the analyzer improved logic (which I will update next) or handle it here.
        var relevantFiles = await _projectAnalyzer.SearchRelevantFilesAsync(userRequest, context);
        
        // Take top 10 files for high precision
        var topRelevantFiles = (relevantFiles ?? new List<FileNode>()).Take(10).ToList();
        
        long totalReadBytes = 0;
        const long MaxTotalReadBytes = 2 * 1024 * 1024; // 2MB Limit total (Lowered from 5MB)

        // Ensure content is loaded for these files
        foreach (var file in topRelevantFiles)
        {
            if (totalReadBytes >= MaxTotalReadBytes) 
            {
                file.Content = string.Empty; // Don't even add a skip message, just keep it out of the prompt
                continue;
            }

            if (string.IsNullOrEmpty(file.Content) || file.Content.StartsWith("[Error"))
            {
                try 
                {
                    var fullPath = Path.Combine(context.RootPath, file.RelativePath);
                    if (File.Exists(fullPath))
                    {
                        var info = new FileInfo(fullPath);
                        if (info.Length < 500 * 1024) // 500KB Limit per file (Lowered from 1MB)
                        {
                            file.Content = await File.ReadAllTextAsync(fullPath);
                            totalReadBytes += info.Length;
                        }
                    }
                }
                catch { /* Quiet failure */ }
            }
        }

        // 0.5 Recursive Discovery (Intelligence Phase) - High precision only
        var secondOrderFiles = new List<FileNode>();
        var knownClassNames = context.AllFiles.Select(f => Path.GetFileNameWithoutExtension(f.FileName)).ToHashSet();

        foreach (var file in topRelevantFiles)
        {
            if (string.IsNullOrEmpty(file.Content)) continue;

            foreach (var className in knownClassNames)
            {
                if (className.Length < 6 || className == file.FileName) continue; // High signal only
                
                if (file.Content.Contains(className))
                {
                    var dep = context.AllFiles.FirstOrDefault(f => Path.GetFileNameWithoutExtension(f.FileName) == className);
                    if (dep != null && !topRelevantFiles.Any(r => r.RelativePath == dep.RelativePath))
                    {
                        secondOrderFiles.Add(dep);
                    }
                }
            }
        }

        // Add discovered second-order dependencies (limit to 5 ultra-relevant)
        foreach (var dep in secondOrderFiles.DistinctBy(d => d.RelativePath).Take(5))
        {
            if (totalReadBytes >= MaxTotalReadBytes) break;
            
            if (string.IsNullOrEmpty(dep.Content))
            {
                try 
                {
                    var fullPath = Path.Combine(context.RootPath, dep.RelativePath);
                    if (File.Exists(fullPath))
                    {
                        dep.Content = await File.ReadAllTextAsync(fullPath);
                        totalReadBytes += new FileInfo(fullPath).Length;
                    }
                }
                catch { /* Ignore */ }
            }
            topRelevantFiles.Add(dep);
        }

        // 1. Initial Prompt Generation with Deep Context
        context.RelevantFiles = topRelevantFiles.DistinctBy(f => f.RelativePath).ToList();
        var prompt = await _promptGenerator.GeneratePromptAsync(context, userRequest);

        // 2. Initial Evaluation
        var score = await _qaService.EvaluatePromptAsync(prompt, context);

        // 3. AI-Driven Iterative Improvement
        // Using real AI to summarize and optimize the prompt if we are below 90% quality
        if (score.OverallScore < 90)
        {
             // Give the AI a chance to "Build" the better prompt as requested
             var optimized = await _aiProvider.ImprovePromptAsync(prompt, score);
             if (!string.IsNullOrEmpty(optimized) && !optimized.Contains("Error:"))
             {
                 prompt = optimized;
                 // Final check
                 score = await _qaService.EvaluatePromptAsync(prompt, context);
             }
        }

        return (prompt, score);
    }
}

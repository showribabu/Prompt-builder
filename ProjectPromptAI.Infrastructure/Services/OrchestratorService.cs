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
        // 1. Initial Prompt Generation
        var prompt = await _promptGenerator.GeneratePromptAsync(context, userRequest);

        // 2. Initial Evaluation
        var score = await _qaService.EvaluatePromptAsync(prompt, context);

        // 3. Iterative Improvement Loop (simplified to 1 iteration for now)
        if (!score.IsPassing)
        {
            // Use AI (or heuristic logic) to improve the prompt
            // In a real implementation this would call an LLM with the request: "Improve this prompt to have better structure..."
            
            // For now, we will just simulate improvement by appending more context if score is low
            if (score.OverallScore < 85)
            {
               // Construct improvement request
               var improved = await _aiProvider.ImprovePromptAsync(prompt, score);
               prompt = improved;
               
               // Re-evaluate
               score = await _qaService.EvaluatePromptAsync(prompt, context);
            }
        }

        return (prompt, score);
    }
}

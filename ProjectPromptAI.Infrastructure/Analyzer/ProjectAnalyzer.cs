using System.Text;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Enums;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.Analyzer;

public class ProjectAnalyzer : IProjectAnalyzer
{
    private static readonly HashSet<string> IgnoredDirectories = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", ".idea", ".vscode", "bin", "obj", "node_modules", "dist", "build", "packages", "artifacts", "test-results"
    };

    private static readonly HashSet<string> IgnoredExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".dll", ".exe", ".pdb", ".so", ".dylib", ".zip", ".tar", ".gz", ".7z", ".png", ".jpg", ".jpeg", ".gif", ".ico", ".svg", ".mp4", ".mp3", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
    };

    public async Task<ProjectContext> AnalyzeAsync(string rootPath, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
            throw new DirectoryNotFoundException($"Directory not found: {rootPath}");

        var context = new ProjectContext
        {
            RootPath = rootPath,
            ProjectName = new DirectoryInfo(rootPath).Name,
            LastScannedData = DateTime.Now
        };

        context.RootNode = await ScanDirectoryAsync(new DirectoryInfo(rootPath), context, ct);
        
        // Post-scan analysis
        DetectProjectMetadata(context);

        return context;
    }

    private async Task<FileNode> ScanDirectoryAsync(DirectoryInfo dir, ProjectContext context, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var node = new FileNode
        {
            FileName = dir.Name,
            RelativePath = Path.GetRelativePath(context.RootPath, dir.FullName),
            IsDirectory = true
        };

        try
        {
            foreach (var file in dir.EnumerateFiles())
            {
                if (IgnoredExtensions.Contains(file.Extension)) continue;

                var fileNode = await ProcessFileAsync(file, context, ct);
                node.Children.Add(fileNode);
                context.AllFiles.Add(fileNode);
                context.TotalTokenCount += fileNode.TokenCount;
            }

            foreach (var subDir in dir.EnumerateDirectories())
            {
                if (IgnoredDirectories.Contains(subDir.Name)) continue;

                var subDirNode = await ScanDirectoryAsync(subDir, context, ct);
                node.Children.Add(subDirNode);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Log or handle access denied
        }
        catch (Exception ex)
        {
            // Log general error
            Console.WriteLine($"Error scanning directory {dir.FullName}: {ex.Message}");
        }

        return node;
    }

    private async Task<FileNode> ProcessFileAsync(FileInfo file, ProjectContext context, CancellationToken ct)
    {
        var node = new FileNode
        {
            FileName = file.Name,
            Extension = file.Extension.ToLowerInvariant(),
            RelativePath = Path.GetRelativePath(context.RootPath, file.FullName),
            IsDirectory = false,
            SizeBytes = file.Length
        };

        // Only read content for code files or small text files
        if (node.IsCodeFile || node.SizeBytes < 500 * 1024) // Limit content reading to 500KB
        {
            try
            {
                node.Content = await File.ReadAllTextAsync(file.FullName, ct);
                node.TokenCount = EstimateTokens(node.Content);
            }
            catch (Exception)
            {
                node.Content = "[Error reading file]";
            }
        }
        else
        {
            node.Content = "[File too large or binary]";
        }

        return node;
    }

    private int EstimateTokens(string content)
    {
        // Simple heuristic: ~4 characters per token
        if (string.IsNullOrEmpty(content)) return 0;
        return content.Length / 4;
    }

    private void DetectProjectMetadata(ProjectContext context)
    {
        // Simple heuristics for language detection
        var extensions = context.AllFiles.Select(f => f.Extension).GroupBy(e => e).OrderByDescending(g => g.Count());
        var topExtension = extensions.FirstOrDefault()?.Key;

        context.PrimaryLanguage = topExtension switch
        {
            ".cs" => ProjectLanguage.CSharp,
            ".ts" => ProjectLanguage.TypeScript,
            ".js" => ProjectLanguage.JavaScript,
            ".py" => ProjectLanguage.Python,
            ".java" => ProjectLanguage.Java,
            ".go" => ProjectLanguage.Go,
            ".rs" => ProjectLanguage.Rust,
            _ => ProjectLanguage.Unknown
        };

        // Architecture detection (heuristic)
        if (context.AllFiles.Any(f => f.RelativePath.Contains("Controllers") && f.RelativePath.Contains("Views")))
        {
            context.DetectedArchitecture = ArchitectureType.MVC;
        }
        else if (context.AllFiles.Any(f => f.RelativePath.Contains("ViewModels")))
        {
            context.DetectedArchitecture = ArchitectureType.MVVM;
        }
        else if (context.AllFiles.Any(f => f.RelativePath.Contains("Domain") && f.RelativePath.Contains("Application") && f.RelativePath.Contains("Infrastructure")))
        {
            context.DetectedArchitecture = ArchitectureType.CleanArchitecture;
        }
    }

    public async Task<List<FileNode>> SearchRelevantFilesAsync(string userRequest, ProjectContext context, CancellationToken ct = default)
    {
        var scoredFiles = new List<(FileNode File, int Score)>();
        var keywords = ExtractKeywords(userRequest);
        
        // Parallel or simple loop 
        foreach (var file in context.AllFiles)
        {
            ct.ThrowIfCancellationRequested();
            int score = CalculateRelevanceScore(file, keywords);
            if (score > 0)
            {
               scoredFiles.Add((file, score)); 
            }
        }
        
        // Sort by score descending
        var topFiles = scoredFiles
            .OrderByDescending(x => x.Score)
            .Take(50) // Return top 50 candidates
            .Select(x => x.File)
            .ToList();

        return topFiles;
    }

    private HashSet<string> ExtractKeywords(string userRequest)
    {
        var words = userRequest.Split(new[] { ' ', '.', ',', ':', ';', '!', '?', '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);
        var keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        foreach (var word in words)
        {
            if (word.Length > 2 && !IsStopWord(word))
            {
                keywords.Add(word);
                // Intelligent technical mapping
                var lowerWord = word.ToLower();
                
                // UI & State mappings
                if (lowerWord is "minimize" or "maximize" or "restore" or "window" or "topmost" or "foreground" or "focus" or "active") 
                { 
                    keywords.Add("Window"); keywords.Add("View"); keywords.Add("State"); keywords.Add("Visibility"); keywords.Add("Focussed"); 
                }
                
                // Core Feature mappings
                if (lowerWord is "break" or "idle" or "pause" or "stop" or "away") 
                { 
                    keywords.Add("Break"); keywords.Add("Idle"); keywords.Add("Session"); keywords.Add("Tracking"); keywords.Add("Status");
                }
                
                // Logic mappings
                if (lowerWord is "bug" or "fix" or "issue" or "error" or "broken" or "fail")
                {
                    keywords.Add("Service"); keywords.Add("Manager"); keywords.Add("Handler"); keywords.Add("Controller");
                }

                // Tech stack specific
                if (lowerWord is "binding" or "command" or "property" or "event" or "statechanged")
                {
                    keywords.Add("ViewModel"); keywords.Add("View"); keywords.Add("Handler");
                }
            }
        }
        return keywords;
    }

    private bool IsStopWord(string word)
    {
        var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) 
        { 
            "the", "and", "for", "that", "this", "with", "from", "have", "cannot", "what", "where", "when", "how", "should", "want", "into", "user", "reported"
        };
        return stopWords.Contains(word);
    }

    private int CalculateRelevanceScore(FileNode file, HashSet<string> keywords)
    {
        int score = 0;
        var fileName = file.FileName;
        var path = file.RelativePath;

        foreach (var keyword in keywords)
        {
            // Exact filename match (Very High)
            if (string.Equals(fileName, keyword + file.Extension, StringComparison.OrdinalIgnoreCase)) score += 50;
            
            // Keyword in filename (High)
            if (fileName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 20;
            
            // Keyword in path (Medium)
            if (path.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 10;

            // Interface matching (Medium)
            if (fileName.StartsWith("I" + keyword, StringComparison.OrdinalIgnoreCase)) score += 15;
            
            // ViewModel/Service preference for logic questions
            if (fileName.EndsWith("ViewModel.cs", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith("Service.cs", StringComparison.OrdinalIgnoreCase))
            {
                if (path.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 5;
            }
        }

        // Penalty for common/noise files if no match
        if (score > 0 && (path.Contains("Test") || path.Contains("Mock"))) score -= 5;
        
        return score;
    }
}

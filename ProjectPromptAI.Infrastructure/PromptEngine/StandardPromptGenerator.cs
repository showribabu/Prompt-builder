using System.Text;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.PromptEngine;

public class StandardPromptGenerator : IPromptGenerator
{
    private const int MaxTokenLimit = 100000; // Conservative limit for context

    public Task<string> GeneratePromptAsync(ProjectContext context, string userRequest, CancellationToken ct = default)
    {
        var sb = new StringBuilder();

        // 1. High-Density System Directive
        sb.AppendLine("## SYSTEM DIRECTIVE");
        sb.AppendLine("You are a Principal Software Engineer. Analyze the provided context and solve the request with absolute precision.");
        sb.AppendLine("- Adhere strictly to existing architectural patterns (MVVM, Clean Architecture).");
        sb.AppendLine("- Identify and fix the root cause, not just the symptoms.");
        sb.AppendLine("- Keep code changes minimal, performant, and safe.");
        sb.AppendLine();

        // 2. Reasoning Pathway (Intelligence Injection)
        sb.AppendLine("## CORE ARCHITECTURAL REASONING");
        if (userRequest.Contains("minimize", StringComparison.OrdinalIgnoreCase) || userRequest.Contains("window", StringComparison.OrdinalIgnoreCase))
        {
            sb.AppendLine("### WINDOW MANAGEMENT HEURISTICS");
            sb.AppendLine("- **Lifecycle Collision**: Check if a background service is forcing `WindowState = Normal` while a break or lock operation is active.");
            sb.AppendLine("- **Focus Contention**: Ensure `Activate()` or `Topmost = true` isn't being called inside an un-guarded timer or loop.");
            sb.AppendLine("- **State Sync**: Verify the ViewModel properly handles the 'Minimized' state transition during system-wide locks.");
        }
        else
        {
            sb.AppendLine("### GENERAL LOGIC HEURISTICS");
            sb.AppendLine("- **Data Integrity**: Verify state changes are properly notified to the UI layer via `INotifyPropertyChanged`.");
            sb.AppendLine("- **Resource Cleanup**: Ensure timers and event handlers are disposed to prevent memory leaks or redundant execution.");
        }
        sb.AppendLine();

        // 3. High-Fidelity Context (Optimized)
        sb.AppendLine("## SOURCE CODE CONTEXT");
        var processedFiles = new HashSet<string>();
        foreach (var file in context.RelevantFiles?.Take(10) ?? new List<FileNode>())
        {
            if (processedFiles.Contains(file.RelativePath) || string.IsNullOrWhiteSpace(file.Content)) continue;
            
            sb.AppendLine($"### [{file.RelativePath.ToUpper()}]");
            sb.AppendLine("```" + GetMarkdownLanguage(file.Extension));
            // Provide a slightly truncated but high-signal version if the file is large
            var content = file.Content.Length > 8000 ? file.Content.Substring(0, 8000) + "\n// ... [Content Truncated for Optimization]" : file.Content;
            sb.AppendLine(content.Trim());
            sb.AppendLine("```");
            sb.AppendLine();
            
            processedFiles.Add(file.RelativePath);
        }

        // 4. Execution Objective
        sb.AppendLine("## USER TASK");
        sb.AppendLine($"> {userRequest.Trim()}");

        return Task.FromResult(sb.ToString());
    }

    private void AppendFileStructure(StringBuilder sb, FileNode node, int depth, int maxDepth)
    {
        if (depth > maxDepth) return;

        var indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}- {node.FileName}{(node.IsDirectory ? "/" : "")}");

        if (node.IsDirectory && node.Children != null)
        {
            foreach (var child in node.Children.OrderBy(c => c.IsDirectory ? 0 : 1).Take(15)) // Show slightly more children
            {
                AppendFileStructure(sb, child, depth + 1, maxDepth);
            }
            if (node.Children.Count > 15)
            {
                sb.AppendLine($"{indent}  - ...");
            }
        }
    }

    private string GetMarkdownLanguage(string extension)
    {
        return extension switch
        {
            ".cs" => "csharp",
            ".ts" => "typescript",
            ".js" => "javascript",
            ".py" => "python",
            ".html" => "html",
            ".css" => "css",
            ".json" => "json",
            ".xml" => "xml",
            ".yml" => "yaml",
            _ => ""
        };
    }
}

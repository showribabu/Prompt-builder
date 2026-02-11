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

        // 1. Role & Objective
        sb.AppendLine("# ROLE");
        sb.AppendLine("You are an expert Senior Software Architect and Lead Developer.");
        sb.AppendLine("Your goal is to complete the user's task with the highest level of quality, following the project's existing patterns and architecture.");
        sb.AppendLine();

        // 2. Project Context - High Level
        sb.AppendLine("# PROJECT CONTEXT");
        sb.AppendLine($"Project Name: {context.ProjectName ?? "Unnamed Project"}");
        sb.AppendLine($"Primary Language: {context.PrimaryLanguage}");
        sb.AppendLine($"Architecture: {context.DetectedArchitecture}");
        if (context.DetectedFrameworks.Any())
        {
            sb.AppendLine($"Frameworks: {string.Join(", ", context.DetectedFrameworks)}");
        }
        sb.AppendLine();

        // 3. Project Structure
        sb.AppendLine("## FILE STRUCTURE");
        sb.AppendLine("The following is a high-level overview of the project structure:");
        // Use a breadth-first traversal or limited depth to show structure without overwhelming
        AppendFileStructure(sb, context.RootNode, 0, 2); 
        sb.AppendLine();

        // 4. Relevant File Contents
        sb.AppendLine("# RELEVANT FILES");
        sb.AppendLine("I have included the content of the most relevant files for this task below.");
        
        // Naive selection: Include all code files up to token limit
        // In a real implementation, we would use vector search or smart selection based on userRequest
        int currentTokens = 0;
        foreach (var file in context.AllFiles)
        {
            if (file.IsCodeFile && !string.IsNullOrWhiteSpace(file.Content))
            {
                if (currentTokens + file.TokenCount > MaxTokenLimit)
                {
                    sb.AppendLine($"\n[... Truncated due to length ...]");
                    break; 
                }

                sb.AppendLine($"\n## File: {file.RelativePath}");
                sb.AppendLine("```" + GetMarkdownLanguage(file.Extension));
                sb.AppendLine(file.Content);
                sb.AppendLine("```");
                
                currentTokens += file.TokenCount;
            }
        }
        sb.AppendLine();

        // 5. User Request
        sb.AppendLine("# TASK");
        sb.AppendLine("The user has requested the following:");
        sb.AppendLine($"> {userRequest}");
        sb.AppendLine();

        // 6. Guidelines & Constraints
        sb.AppendLine("# GUIDELINES");
        sb.AppendLine("- Maintain the existing architectural style (e.g., if MVVM, use ViewModels; if Clean Architecture, respect layers).");
        sb.AppendLine("- Use descriptive variable and method names.");
        sb.AppendLine("- Ensure all new code is properly error-handled and logged.");
        sb.AppendLine("- Do not remove existing functionality unless explicitly asked.");
        sb.AppendLine("- If you modify a file, output the *complete* file content or a very clear diff.");
        sb.AppendLine("- Prioritize type safety and performance.");

        return Task.FromResult(sb.ToString());
    }

    private void AppendFileStructure(StringBuilder sb, FileNode node, int depth, int maxDepth)
    {
        if (depth > maxDepth) return;

        var indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}- {node.FileName}{(node.IsDirectory ? "/" : "")}");

        if (node.IsDirectory && node.Children != null)
        {
            foreach (var child in node.Children.OrderBy(c => c.IsDirectory ? 0 : 1).Take(10)) // Limit children shown
            {
                AppendFileStructure(sb, child, depth + 1, maxDepth);
            }
            if (node.Children.Count > 10)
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

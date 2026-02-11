using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Core.Application.Services;

public interface IOrchestratorService
{
    Task<ProjectContext> ScanProjectAsync(string path);
    Task<(string Prompt, PromptScore Score)> GenerateOptimizedPromptAsync(ProjectContext context, string userRequest);
}

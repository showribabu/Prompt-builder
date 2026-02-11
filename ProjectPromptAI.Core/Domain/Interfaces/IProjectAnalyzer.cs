using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IProjectAnalyzer
{
    Task<ProjectContext> AnalyzeAsync(string rootPath, CancellationToken ct = default);
}

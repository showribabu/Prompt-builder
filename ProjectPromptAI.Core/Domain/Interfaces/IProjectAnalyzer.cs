using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IProjectAnalyzer
{
    Task<ProjectContext> AnalyzeAsync(string rootPath, CancellationToken ct = default);
    Task<List<FileNode>> SearchRelevantFilesAsync(string userRequest, ProjectContext context, CancellationToken ct = default);
}

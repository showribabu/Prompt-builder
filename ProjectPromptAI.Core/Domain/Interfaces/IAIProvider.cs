using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IAIProvider
{
    Task<string> AnalyzeProjectStructureAsync(string fileStructureSummary, string mainFilesContent);
    Task<string> ImprovePromptAsync(string currentPrompt, PromptScore currentScore);
}

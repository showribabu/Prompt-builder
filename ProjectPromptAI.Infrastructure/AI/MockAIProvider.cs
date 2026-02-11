using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.AI;

public class MockAIProvider : IAIProvider
{
    public Task<string> AnalyzeProjectStructureAsync(string fileStructureSummary, string mainFilesContent)
    {
        return Task.FromResult("This appears to be a standard MVVM project with clear separation of ViewModels and Views. Code style uses standard C# conventions.");
    }

    public Task<string> ImprovePromptAsync(string currentPrompt, PromptScore currentScore)
    {
        return Task.FromResult(currentPrompt + "\n\n# ADDED CONTEXT\n- Explicit error handling requirement added.\n- Unit test requirement added.");
    }
}

using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IQAService
{
    Task<PromptScore> EvaluatePromptAsync(string prompt, ProjectContext originalContext, CancellationToken ct = default);
}

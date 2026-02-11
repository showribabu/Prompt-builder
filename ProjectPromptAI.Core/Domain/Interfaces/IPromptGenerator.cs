using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IPromptGenerator
{
    Task<string> GeneratePromptAsync(ProjectContext context, string userRequest, CancellationToken ct = default);
}

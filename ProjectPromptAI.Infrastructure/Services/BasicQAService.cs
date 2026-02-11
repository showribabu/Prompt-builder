using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.Services;

public class BasicQAService : IQAService
{
    private readonly Random _random = new();

    public Task<PromptScore> EvaluatePromptAsync(string prompt, ProjectContext originalContext, CancellationToken ct = default)
    {
        // Simple heuristic scoring if AI is not used for evaluation
        var score = new PromptScore();
        
        // 1. Context Coverage (30%)
        // Check if key project info is present
        double coverage = 0;
        if (prompt.Contains(originalContext.ProjectName)) coverage += 0.3;
        if (prompt.Contains(originalContext.PrimaryLanguage.ToString())) coverage += 0.3;
        if (prompt.Contains(originalContext.DetectedArchitecture.ToString())) coverage += 0.4;
        score.ContextCoverageScore = coverage * 100;

        // 2. Clarity (20%)
        // Check for ambiguous words (simulated)
        double clarity = 0.8; // Baseline
        if (prompt.Length > 500) clarity += 0.2;
        score.ClarityScore = clarity * 100;

        // 3. Specificity (20%)
        // Check for specific constraints
        double specificity = 0;
        if (prompt.Contains("# GUIDELINES")) specificity += 1.0;
        score.SpecificityScore = specificity * 100;

        // 4. Structure (15%)
        // Markdown headers
        double structure = 0;
        if (prompt.Contains("# ROLE")) structure += 0.25;
        if (prompt.Contains("# PROJECT CONTEXT")) structure += 0.25;
        if (prompt.Contains("# TASK")) structure += 0.25;
        if (prompt.Contains("```")) structure += 0.25;
        score.StructureScore = structure * 100;

        // 5. Constraints (15%)
        // Negative constraints
        double constraints = 0;
        if (prompt.Contains("Do not")) constraints += 0.5;
        if (prompt.Contains("Ensure")) constraints += 0.5;
        score.ConstraintScore = constraints * 100;

        // Calculate Overall
        score.OverallScore = (score.ContextCoverageScore * 0.3) +
                             (score.ClarityScore * 0.2) +
                             (score.SpecificityScore * 0.2) +
                             (score.StructureScore * 0.15) +
                             (score.ConstraintScore * 0.15);

        if (score.OverallScore < 90)
        {
            score.Weaknesses.Add("Coverage might be missing architecture details.");
            score.ImprovementSuggestions.Add("Make sure to explicitly mention the project's architectural pattern.");
        }

        return Task.FromResult(score);
    }
}

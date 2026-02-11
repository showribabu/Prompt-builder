namespace ProjectPromptAI.Core.Domain.Entities;

public class PromptScore
{
    public double OverallScore { get; set; }
    public double ContextCoverageScore { get; set; }
    public double ClarityScore { get; set; }
    public double SpecificityScore { get; set; }
    public double StructureScore { get; set; }
    public double ConstraintScore { get; set; }
    
    public List<string> Weaknesses { get; set; } = new();
    public List<string> ImprovementSuggestions { get; set; } = new();
    
    public bool IsPassing => OverallScore >= 90.0;
}

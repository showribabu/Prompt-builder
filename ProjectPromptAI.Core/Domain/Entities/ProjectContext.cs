using ProjectPromptAI.Core.Domain.Enums;

namespace ProjectPromptAI.Core.Domain.Entities;

public class ProjectContext
{
    public string RootPath { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public ProjectLanguage PrimaryLanguage { get; set; } = ProjectLanguage.Unknown;
    public ArchitectureType DetectedArchitecture { get; set; } = ArchitectureType.Unknown;
    public List<string> DetectedFrameworks { get; set; } = new();
    
    // Core file structure
    public FileNode RootNode { get; set; } = new();
    
    // Extracted flat list of relevant files for easy access
    public List<FileNode> AllFiles { get; set; } = new List<FileNode>();
    public List<FileNode> RelevantFiles { get; set; } = new List<FileNode>();
    
    // AI Analysis result
    public string Summary { get; set; } = string.Empty;
    public string EntryPoint { get; set; } = string.Empty;
    public List<string> KeyDependencies { get; set; } = new();
    
    public int TotalTokenCount { get; set; }
    public DateTime LastScannedData { get; set; }
}

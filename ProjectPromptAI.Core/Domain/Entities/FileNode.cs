namespace ProjectPromptAI.Core.Domain.Entities;

public class FileNode
{
    public string RelativePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
    public long SizeBytes { get; set; }
    public int TokenCount { get; set; }
    public List<FileNode> Children { get; set; } = new();

    public bool IsCodeFile => !string.IsNullOrEmpty(Extension) && 
        (Extension == ".cs" || Extension == ".ts" || Extension == ".js" || 
         Extension == ".py" || Extension == ".java" || Extension == ".go" || 
         Extension == ".rs" || Extension == ".cpp" || Extension == ".h" ||
         Extension == ".swift" || Extension == ".kt" || Extension == ".html" || 
         Extension == ".css" || Extension == ".json" || Extension == ".xml" || 
         Extension == ".yaml" || Extension == ".yml" || Extension == ".md");
}

using ProjectPromptAI.Infrastructure.Analyzer;
using Xunit;

namespace ProjectPromptAI.Tests;

public class ProjectAnalyzerTests
{
    [Fact]
    public async Task AnalyzeAsync_ShouldReturnProjectContext_WhenDirectoryExists()
    {
        // Arrange
        var analyzer = new ProjectAnalyzer();
        var tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDirectory);
        File.WriteAllText(Path.Combine(tempDirectory, "test.cs"), "public class Test {}");

        try
        {
            // Act
            var context = await analyzer.AnalyzeAsync(tempDirectory);

            // Assert
            Assert.NotNull(context);
            Assert.Equal(tempDirectory, context.RootPath);
            Assert.Contains(context.AllFiles, f => f.FileName == "test.cs");
            Assert.Equal("public class Test {}", context.AllFiles.First(f => f.FileName == "test.cs").Content);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public async Task AnalyzeAsync_ShouldIgnoreIgnoredDirectories()
    {
        // Arrange
        var analyzer = new ProjectAnalyzer();
        var tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDirectory);
        Directory.CreateDirectory(Path.Combine(tempDirectory, ".git"));
        File.WriteAllText(Path.Combine(tempDirectory, ".git", "HEAD"), "ref: refs/heads/main");

        try
        {
            // Act
            var context = await analyzer.AnalyzeAsync(tempDirectory);

            // Assert
            Assert.NotNull(context);
            Assert.DoesNotContain(context.AllFiles, f => f.FileName == "HEAD");
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }
}

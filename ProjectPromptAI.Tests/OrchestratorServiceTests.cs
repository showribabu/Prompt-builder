using Moq;
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;
using ProjectPromptAI.Infrastructure.Services;
using Xunit;

namespace ProjectPromptAI.Tests;

public class OrchestratorServiceTests
{
    [Fact]
    public async Task GenerateOptimizedPromptAsync_ShouldReturnPromptAndScore()
    {
        // Arrange
        var mockAnalyzer = new Mock<IProjectAnalyzer>();
        var mockGenerator = new Mock<IPromptGenerator>();
        var mockQA = new Mock<IQAService>();
        var mockAI = new Mock<IAIProvider>();

        var context = new ProjectContext();
        mockGenerator.Setup(g => g.GeneratePromptAsync(It.IsAny<ProjectContext>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync("Generated Prompt");

        mockQA.Setup(q => q.EvaluatePromptAsync(It.IsAny<string>(), It.IsAny<ProjectContext>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(new PromptScore { OverallScore = 95 });

        var service = new OrchestratorService(mockAnalyzer.Object, mockGenerator.Object, mockQA.Object, mockAI.Object);

        // Act
        var result = await service.GenerateOptimizedPromptAsync(context, "Test Request");

        // Assert
        Assert.Equal("Generated Prompt", result.Prompt);
        Assert.Equal(95, result.Score.OverallScore);
    }
}

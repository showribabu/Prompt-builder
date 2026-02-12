using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;

namespace ProjectPromptAI.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IOrchestratorService _orchestrator;
    
    // State
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAnalyze))]
    [NotifyCanExecuteChangedFor(nameof(AnalyzeProjectCommand))]
    private string _projectPath = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAnalyze))]
    [NotifyCanExecuteChangedFor(nameof(AnalyzeProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(GeneratePromptCommand))]
    private ProjectContext? _currentContext;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGenerate))]
    [NotifyCanExecuteChangedFor(nameof(GeneratePromptCommand))]
    private string _userRequest = string.Empty;

    [ObservableProperty]
    private string _generatedPrompt = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScoreColorBackground))]
    private PromptScore? _currentScore;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAnalyze))]
    [NotifyPropertyChangedFor(nameof(CanGenerate))]
    [NotifyCanExecuteChangedFor(nameof(AnalyzeProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(GeneratePromptCommand))]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = "Ready for Analysis";

    [ObservableProperty]
    private string _aiHealthMessage = "Intelligence: Local Heuristics (Set GEMINI_API_KEY for Advanced LLM)";

    [ObservableProperty]
    private bool _isAnalysisComplete;

    [ObservableProperty]
    private bool _isPromptGenerated;

    public bool CanAnalyze => true; 
    public bool CanGenerate => true;

    public IBrush ScoreColorBackground => (CurrentScore?.OverallScore >= 80) 
        ? new SolidColorBrush(Color.Parse("#28A745"), 0.4) 
        : new SolidColorBrush(Color.Parse("#DC3545"), 0.4);

    public MainViewModel(IOrchestratorService orchestrator)
    {
        _orchestrator = orchestrator;
    }

    // Default constructor for design-time data if needed
    public MainViewModel() 
    {
        _orchestrator = null!; 
    }

    public event Action? RequestFolderSelection;

    [RelayCommand]
    private void SelectFolder()
    {
        RequestFolderSelection?.Invoke();
    }
    
    // Method to set path from View
    public void SetProjectPath(string path)
    {
        ProjectPath = path;
    }

    [RelayCommand]
    private async Task AnalyzeProjectAsync()
    {
        if (string.IsNullOrWhiteSpace(ProjectPath)) 
        {
            StatusMessage = "⚠️ Please select a folder first!";
            return;
        }

        if (IsLoading) return;

        try
        {
            IsLoading = true;
            IsAnalysisComplete = false;
            StatusMessage = "🔍 Scanning repository architecture...";
            
            CurrentContext = await _orchestrator.ScanProjectAsync(ProjectPath);
            
            StatusMessage = $"✅ Analysis complete. Indexed {CurrentContext.AllFiles.Count} files.";
            IsAnalysisComplete = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            AnalyzeProjectCommand.NotifyCanExecuteChanged();
            GeneratePromptCommand.NotifyCanExecuteChanged();
        }
    }

    [RelayCommand]
    private async Task GeneratePromptAsync()
    {
        if (CurrentContext == null) 
        {
            StatusMessage = "⚠️ You must 'Start Analysis' before generating!";
            return;
        }

        if (string.IsNullOrWhiteSpace(UserRequest))
        {
            StatusMessage = "⚠️ Please describe what you want to fix!";
            return;
        }

        if (IsLoading) return;

        try
        {
            IsLoading = true;
            StatusMessage = "🧠 Engineering optimized context...";

            var result = await _orchestrator.GenerateOptimizedPromptAsync(CurrentContext, UserRequest);
            
            GeneratedPrompt = result.Prompt;
            CurrentScore = result.Score;
            
            StatusMessage = $"✨ Prompt engineered successfully ({CurrentScore.OverallScore:F1}%)";
            IsPromptGenerated = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Configuration error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            AnalyzeProjectCommand.NotifyCanExecuteChanged();
            GeneratePromptCommand.NotifyCanExecuteChanged();
        }
    }

    public event Action<string>? RequestCopy;

    [RelayCommand]
    private void CopyPrompt()
    {
        if (string.IsNullOrEmpty(GeneratedPrompt)) return;
        RequestCopy?.Invoke(GeneratedPrompt);
        StatusMessage = "Prompt copied to clipboard!";
    }
}

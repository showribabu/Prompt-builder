using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;

namespace ProjectPromptAI.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IOrchestratorService _orchestrator;
    
    // State
    [ObservableProperty]
    private string _projectPath = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAnalyze))]
    private ProjectContext? _currentContext;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGenerate))]
    private string _userRequest = string.Empty;

    [ObservableProperty]
    private string _generatedPrompt = string.Empty;

    [ObservableProperty]
    private PromptScore? _currentScore;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _isAnalysisComplete;

    [ObservableProperty]
    private bool _isPromptGenerated;

    public bool CanAnalyze => !string.IsNullOrEmpty(ProjectPath);
    public bool CanGenerate => CurrentContext != null && !string.IsNullOrWhiteSpace(UserRequest);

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
        if (string.IsNullOrWhiteSpace(ProjectPath)) return;

        try
        {
            IsLoading = true;
            StatusMessage = "Analyzing project structure...";
            
            CurrentContext = await _orchestrator.ScanProjectAsync(ProjectPath);
            
            StatusMessage = $"Analysis complete. Found {CurrentContext.AllFiles.Count} files.";
            IsAnalysisComplete = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task GeneratePromptAsync()
    {
        if (CurrentContext == null) return;

        try
        {
            IsLoading = true;
            StatusMessage = "Generating optimized prompt...";

            var result = await _orchestrator.GenerateOptimizedPromptAsync(CurrentContext, UserRequest);
            
            GeneratedPrompt = result.Prompt;
            CurrentScore = result.Score;
            
            StatusMessage = $"Prompt generated with score: {CurrentScore.OverallScore:F1}%";
            IsPromptGenerated = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error generating prompt: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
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

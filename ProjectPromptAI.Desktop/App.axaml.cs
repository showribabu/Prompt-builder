using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Interfaces;
using ProjectPromptAI.Desktop.ViewModels;
using ProjectPromptAI.Desktop.Views;
using ProjectPromptAI.Infrastructure.AI;
using ProjectPromptAI.Infrastructure.Analyzer;
using ProjectPromptAI.Infrastructure.PromptEngine;
using ProjectPromptAI.Infrastructure.Services;
using System;

namespace ProjectPromptAI.Desktop;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // 1. Setup DI Container
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        // 2. Resolve Main Window and ViewModel
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = Services.GetRequiredService<MainWindow>();
            var mainViewModel = Services.GetRequiredService<MainViewModel>();
            
            mainWindow.DataContext = mainViewModel;
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Infrastructure Services
        services.AddSingleton<IProjectAnalyzer, ProjectAnalyzer>();
        services.AddSingleton<IPromptGenerator, StandardPromptGenerator>();
        services.AddSingleton<IQAService, BasicQAService>();
        services.AddSingleton<IAIProvider, GeminiAIProvider>();
        
        // Application Services
        services.AddSingleton<IOrchestratorService, OrchestratorService>();

        // ViewModels
        services.AddTransient<MainViewModel>();

        // Views (optional, but good for form)
        services.AddTransient<MainWindow>();
    }
}
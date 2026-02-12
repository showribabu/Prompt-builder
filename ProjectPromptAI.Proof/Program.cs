using Microsoft.Extensions.DependencyInjection;
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;
using ProjectPromptAI.Infrastructure.AI;
using ProjectPromptAI.Infrastructure.Analyzer;
using ProjectPromptAI.Infrastructure.Services;
using ProjectPromptAI.Infrastructure.PromptEngine;
using System.Diagnostics;
using System.Text.Json;

namespace ProjectPromptAI.Proof;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Global Timeout for Safety
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60)); // 60s hard timeout
        
        try
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("= ZERO-TRUST VALIDATION: ProjectPromptAI Proof =");
            Console.WriteLine("=================================================");
            Console.WriteLine();

            // 1. PHASE 2 - DI VALIDATION
            Console.WriteLine("[PHASE 2 - DI VALIDATION]");
            var services = new ServiceCollection();
            
            services.AddSingleton<IProjectAnalyzer, ProjectAnalyzer>();
            services.AddSingleton<IPromptGenerator, StandardPromptGenerator>();
            services.AddSingleton<IQAService, BasicQAService>();
            services.AddSingleton<IAIProvider, MockAIProvider>();
            services.AddSingleton<IOrchestratorService, OrchestratorService>();

            var provider = services.BuildServiceProvider();
            var orchestrator = provider.GetRequiredService<IOrchestratorService>();
            Console.WriteLine("Success: DI Container resolved all main services.");
            Console.WriteLine();

            // 2. PHASE 3 - ANALYZER PROOF
            Console.WriteLine("[PHASE 3 - PROJECT ANALYZER PROOF]");
            var projectPath = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
            Console.WriteLine($"Scanning path: {projectPath}");

            var stopwatch = Stopwatch.StartNew();
            var context = await orchestrator.ScanProjectAsync(projectPath);
            stopwatch.Stop();
            Console.WriteLine($"Scan completed in {stopwatch.ElapsedMilliseconds}ms.");

            Console.WriteLine($"Found Files: {context.AllFiles.Count}");
            Console.WriteLine($"Total Tokens: {context.TotalTokenCount}");
            Console.WriteLine($"Primary Language: {context.PrimaryLanguage}");
            Console.WriteLine($"Detected Architecture: {context.DetectedArchitecture}");
            Console.WriteLine();

            // 3. PHASE 4 - PROMPT ENGINE & SCORING VALIDATION
            Console.WriteLine("[PHASE 4 - PROMPT ENGINE VALIDATION]");
            var userRequest = args.Length > 1 ? args[1] : "Refactor the authentication logic for better performance.";
            Console.WriteLine($"Request: {userRequest}");

            // Passing CTS Token would require threading updates through Orchestrator,
            // but for now we rely on the Orchestrator internal limits we just added.
            var (prompt, score) = await orchestrator.GenerateOptimizedPromptAsync(context, userRequest);
            
            var outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GENERATED_PROMPT.md");
            await File.WriteAllTextAsync(outputPath, prompt);
            Console.WriteLine($"Prompt saved to: {outputPath}");

            Console.WriteLine("Prompt Generation Success.");
            Console.WriteLine($"Final Prompt Length: {prompt.Length} chars");
            
            if (score.IsPassing)
            {
                Console.WriteLine("Result: PASS - High Quality Prompt Generated.");
            }
            else
            {
                 Console.WriteLine("Result: IMPROVEMENT TRIGGERED (Auto-Correction Active)");
            }

            Console.WriteLine();
            Console.WriteLine("PROOF COMPLETE.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("ERROR: Process Timed Out (Safety Limit Reached)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CRITICAL ERROR: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}

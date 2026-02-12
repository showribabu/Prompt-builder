# ROLE
You are an expert Senior Software Architect and Lead Developer.
Your goal is to complete the user's task with the highest level of quality, following the project's existing patterns and architecture.

# PROJECT CONTEXT
Project Name: Prompt builder
Primary Language: CSharp
Architecture: MVVM

## FILE STRUCTURE
The following is a high-level overview of the project structure:
- Prompt builder/
  - ProjectPromptAI.Core/
    - Application/
    - Domain/
    - Class1.cs
    - ProjectPromptAI.Core.csproj
  - ProjectPromptAI.Desktop/
    - ViewModels/
    - Views/
    - App.axaml
    - App.axaml.cs
    - app.manifest
    - Program.cs
    - ProjectPromptAI.Desktop.csproj
  - ProjectPromptAI.Infrastructure/
    - AI/
    - Analyzer/
    - PromptEngine/
    - Services/
    - Class1.cs
    - ProjectPromptAI.Infrastructure.csproj
  - ProjectPromptAI.Proof/
    - Program.cs
    - ProjectPromptAI.Proof.csproj
  - ProjectPromptAI.Tests/
    - OrchestratorServiceTests.cs
    - ProjectAnalyzerTests.cs
    - ProjectPromptAI.Tests.csproj
    - UnitTest1.cs
  - ARCHITECTURE.md
  - GENERATED_PROMPT.md
  - ProjectPromptAI.sln

# ANALYSIS & POTENTIAL LOCATIONS
Based on the codebase structure and your request, here are the likely areas of interest:
- No specific files identified with high confidence. Proceed with general discovery.

# RELEVANT FILES
I have included the content of the high-confidence files below to provide context.

## FILE: ARCHITECTURE.md
Role: Secondary Context
```
# ProjectPromptAI - Architecture & Implementation Plan

## 1. System Overview
**ProjectPromptAI** is a Windows Desktop Application designed to analyze local software projects and generate highly structured, context-aware prompts for AI coding assistants. It serves as a bridge between raw codebases and LLM context windows, prioritizing accuracy, structure, and token efficiency.

## 2. Technology Stack
- **Framework**: .NET 8 (LTS)
- **Language**: C# 12
- **UI Framework**: Avalonia UI (Cross-platform capable, strong Windows support)
- **Architecture Pattern**: MVVM (Model-View-ViewModel) with Clean Architecture principles.
- **DI Container**: Microsoft.Extensions.DependencyInjection
- **Logging**: Serilog (Structured logging)
- **JSON Serialization**: System.Text.Json (High performance)
- **Reactive Model**: ReactiveUI (for MVVM binding and commands)

## 3. Core Modules

### 3.1. Project Analyzer Engine
*   **Responsibility**: Recursively scans directories, builds file trees, detects languages/frameworks, and extracts content.
*   **Key Features**:
    *   `SmartScanner`: Ignores binary files, `.git`, `node_modules`, `bin/obj`.
    *   `ContentExtractor`: Reads text files with proper encoding detection.
    *   `token_estimator`: Rough token count estimation for context management.

### 3.2. AI Analysis Engine
*   **Responsibility**: Synthesizes raw file data into a coherent project model.
*   **Key Features**:
    *   `StructureIdentifier`: Identifies entry points (Main.cs, index.js) and architecture patterns (MVC, Clean, etc.).
    *   `SummaryGenerator`: Creates a high-level summary of the project state.

### 3.3. Prompt Generation Engine
*   **Responsibility**: Constructs the final prompt based on analysis data.
*   **Key Features**:
    *   `PromptBuilder`: Assembles the prompt using templates (Role, Context, Task, Constraints).
    *   `ContextOptimizer`: Prioritizes critical files if token limit is approached.

### 3.4. Prompt Quality Scoring Engine
*   **Responsibility**: Evaluates the generated prompt against quality metrics.
*   **Metrics**:
    *   Context Coverage (30%): Are core files included?
    *   Clarity (20%): Is language unambiguous?
    *   Specificity (20%): Are constraints explicit?
    *   Structure (15%): Is the format machine-readable?
    *   Constraints (15%): Are negative constraints present?

### 3.5. AI Provider Layer
*   **Interface**: `IAIProvider`
*   ** implementations**:
    *   `OpenAIProvider`: Connects to GPT-4o/GPT-4-Turbo.
    *   `ClaudeProvider`: Connects to Claude 3.5 Sonnet (via API).
    *   `MockProvider`: For testing/offline mode.

## 4. Architecture Layers (Clean Architecture)

### 4.1. Domain Layer (Core)
*   **Entities**: `ProjectContext`, `FileNode`, `AnalysisReport`, `GeneratedPrompt`.
*   **Interfaces**: `IProjectAnalyzer`, `IPromptGenerator`, `IQAService`.
*   **Enums**: `ProjectLanguage`, `ArchitectureType`.

### 4.2. Application Layer (Use Cases)
*   **Services**: Orchestrates the flow between Domain and Infrastructure.
*   **DTOs**: Transfer objects for UI/API communication.

### 4.3. Infrastructure Layer (External)
*   **FileAccess**: `System.IO` wrappers.
*   **AIClients**: HTTP clients for AI APIs.
*   **Logging**: Serilog implementation.

### 4.4. Presentation Layer (UI)
*   **Views**: Avalonia Windows/UserControls.
*   **ViewModels**: ReactiveUI view models managing state and commands.

## 5. Folder Structure
```
d:/Prompt builder/
├── src/
│   ├── ProjectPromptAI.Core/           # Domain & Application Layer (Interfaces, Models)
│   ├── ProjectPromptAI.Infrastructure/ # Implementation (File Access, AI Clients)
│   ├── ProjectPromptAI.Desktop/        # Presentation Layer (Avalonia UI)
│   └── ProjectPromptAI.Tests/          # Unit & Integration Tests
├── docs/                               # Documentation
└── ProjectPromptAI.sln                 # Solution File
```

## 6. Execution Plan
1.  **Solution Setup**: Initialize .NET solution and projects.
2.  **Domain Implementation**: Define core models and interfaces.
3.  **Infrastructure - Analyzer**: Implement file scanning and content extraction.
4.  **Application - Logic**: Implement prompt generation and scoring logic.
5.  **UI - Foundation**: Setup Avalonia, DI, and basic navigation.
6.  **UI - Features**: Implement Folder Selector, Dashboard, Prompt View.
7.  **Integration**: Connect UI to Backend Services.
8.  **Validation**: Test with sample projects (Self-scan).
9.  **QA Certification**: Run full test suite and validation checklist.

## 7. Security & Performance
*   **API Keys**: Stored in memory (SecureString) or DPAPI (if accumulation is needed), never plain test config.
*   **Large Projects**: Use `Directory.EnumerateFiles` (lazy loading) instead of `GetFiles`.
*   **Concurrency**: Use `Parallel.ForEach` for file reading where safe, `async/await` for all I/O.

```

## FILE: GENERATED_PROMPT.md
Role: Secondary Context
```
# ROLE
You are an expert Senior Software Architect and Lead Developer.
Your goal is to complete the user's task with the highest level of quality, following the project's existing patterns and architecture.

# PROJECT CONTEXT
Project Name: TimeChamp.Desktop.CSharp
Primary Language: CSharp
Architecture: MVVM

## FILE STRUCTURE
The following is a high-level overview of the project structure:
- TimeChamp.Desktop.CSharp/
  - custom-packages/
    - Squirrel/
  - DebuggingTools/
    - Browserurls/
  - SnovaMouseKeyHook/
    - SnovaMouseKeyHook/
  - Snovasys.ElasticAppender/
    - Elastic/
    - Models/
    - Utils/
    - ElasticAppender.cs
    - Snovasys.ElasticSearch.csproj
  - SnovasysAudioManager/
    - AudioLoggerProxy.cs
    - AudioManager.cs
    - SnovasysAudioManager.csproj
  - SnovasysAudioRecorderCore/
    - Interfaces/
    - OggWriter/
    - SnovasysAudioRecorderCore.csproj
    - SnovasysAudioRecorderCore.sln
  - SnovasysSpeedTestCore/
    - OpenAPIs/
    - Properties/
    - ISpeedTestCore.cs
    - ISpeedTestLogger.cs
    - packages.config
    - SnovasysSpeedTestCore.csproj
    - SpeedTestConfig.cs
    - SpeedTestRunner.cs
    - SpeedTestServer.cs
  - SnovasysVideoCapture/
    - AudioLibs/
    - Composer/
    - Config/
    - ExternalCommands/
    - Frames/
    - Interfaces/
    - LibOpus/
    - Logging/
    - Pipes/
    - VideoEncoders/
    - VideoRecorderThread/
    - VPXEnc/
    - SnovasysVideoCapture.csproj
    - VideoRecording.cs
  - SnovasysWindowsAudio/
    - OpusDotNet/
    - AudioCaptureConfig.cs
    - AudioDriver.cs
    - AudioDriverFactory.cs
    - AudioPacket.cs
    - AudioStreamSession.cs
    - OpusEncoderWrapper.cs
    - SnovasysWindowsAudio.csproj
    - SnovasysWindowsAudio.sln
  - TimeChamp.AlwaysOnService/
    - Properties/
    - App.config
    - LoggingManager.cs
    - packages.config
    - ProcessExtensions.cs
    - Program.cs
    - ProjectInstaller.cs
    - ProjectInstaller.Designer.cs
    - ProjectInstaller.resx
    - Retry.cs
    - smithhtmleditor.config.xml
    - smithhtmleditor.stylesheet.css
    - SystemInfo.cs
    - TimeChamp.AlwaysOnService.csproj
    - TimeChampService.cs
    - ...
  - TimeChamp.Aos/
    - AosApplicationMutexService.cs
    - App.config
    - EnvironmentSpecialFolderEnum.cs
    - LoggingManager.cs
    - packages.config
    - Program.cs
    - SystemInfo.cs
    - TimeChamp.Aos.csproj
    - TimeChampDerivedConstantsProvider.cs
    - TimeChampService.cs
    - WindowsConfigManager.cs
    - WindowsNativeEnvironmentWrapper.cs
  - TimeChamp.Desktop.Windows.FileContentReplace/
    - Properties/
    - Program.cs
    - TimeChamp.Desktop.Windows.FileContentReplace.csproj
  - TimeChamp.Desktop.Windows.Install/
    - App.config
    - app.manifest
    - LoggingManager.cs
    - Program.cs
    - TimeChamp.Desktop.Windows.Install.csproj
    - TimeChampInstaller.cs
    - TimeChampInstaller.txt
  - TimeChamp.Desktop.Windows.WinDefender/
    - App.config
    - app.manifest
    - Program.cs
    - TimeChamp.Desktop.Windows.WinDefender.csproj
    - WinDefenderAntiVirusService.cs
    - WinDefenderAntiVirusService.txt
  - TimeChamp.Installer.AlwaysOnService/
    - TimeChamp.Installer.AlwaysOnService.vdproj
  - ...

# ANALYSIS & POTENTIAL LOCATIONS
Based on the codebase structure and your request, here are the likely areas of interest:
- **TimeChamp.Tracker.Core\ActivityComponent\Interfaces\IFixedBreaksService.cs**: Likely handles Supporting Logic.
- **TimeChamp.Tracker.Core\ActivityComponent\FixedBreaksService.cs**: Likely handles Supporting Logic.
- **TimeChamp.Tracker.Core\ActivityComponent\Interfaces\IIdleTimeService.cs**: Likely handles Supporting Logic.
- **TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\IIdleTimeConfirmationViewModel.cs**: Likely handles Logic/State Management.
- **TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\ITrackingRepresentationViewModel.cs**: Likely handles Logic/State Management.

# RELEVANT FILES
I have included the content of the high-confidence files below to provide context.

## FILE: TimeChamp.Tracker.Core\ActivityComponent\Interfaces\IFixedBreaksService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.InMemoryDatabase;

namespace TimeChamp.Tracker.Core.ActivityComponent.Interfaces
{
    public interface IFixedBreaksService : IDisposable
    {
        void ScheduleFixedBreakTriggers();
        void TryFixedBreakStartAsync(CancellationToken? cancellationToken = null, ApplicationDateTimeEntity applicationDateTimeEntity = null);
        void TryFixedBreakEndAsync(CancellationToken? cancellationToken = null, ApplicationDateTimeEntity applicationDateTimeEntity = null);
        void TryFixedBreakEndSync(ApplicationDateTimeEntity applicationDateTimeEntity = null);
        void CloseAnyBreakSchedules();
        FixedBreakTimings GetFixedBreaksTimings();
        void RefreshFixedBreakScheduleTriggers();
    }
}

```

## FILE: TimeChamp.Tracker.Core\ActivityComponent\FixedBreaksService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.InMemoryDatabase;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.ApplicationCommands.Interfaces;
using TimeChamp.Tracker.Core.ApplicationCommands.MainQueue;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using Unity;

namespace TimeChamp.Tracker.Core.ActivityComponent
{
    public class FixedBreaksService : IFixedBreaksService
    {
        private readonly IInMemoryDb _inMemoryDb;
        private readonly IUnityContainer _unityContainer;
        private readonly IApplicationDateTimeService _applicationDateTimeService;
        private readonly ILoggingManager _loggingManager;
        private readonly ITaskManagementService _taskManagementService;

        private CancellationTokenSource _fixedBreakStartCancellationToken;
        private CancellationTokenSource _fixedBreakEndCancellationToken;

        private readonly ITimeChampCommandManager _eventsTimeChampCommandManager;

        public FixedBreaksService(IInMemoryDb inMemoryDb,
                                      IUnityContainer unityContainer,
                                      IApplicationDateTimeService applicationDateTimeService,
                                      ILoggingManager loggingManager,
                                      ITaskManagementService taskManagementService)
        {
            _inMemoryDb = inMemoryDb;
            _unityContainer = unityContainer;
            _applicationDateTimeService = applicationDateTimeService;
            _loggingManager = loggingManager;
            _taskManagementService = taskManagementService;

            _eventsTimeChampCommandManager = unityContainer.Resolve<ITimeChampCommandManager>(AppConstants.CommandManagerTypes.MainQueue);
        }


        public void ScheduleFixedBreakTriggers()
        {
            try
            {
                _loggingManager.Enter("ScheduleFixedBreakTriggers", "FixedBreaksService");

                var currentUtcDateTime = _applicationDateTimeService.GetCurrentUtcDateTime().RunningDateTime;

                if (_inMemoryDb.IsCurrentlyOnFixedBreak)
                {
                    _loggingManager.Info("Currently running fixed break");
                    _loggingManager.Info($"CurrentRunningFixedBreak => {_inMemoryDb.CurrentRunningFixedBreak}, end time =>{_inMemoryDb.CurrentRunningFixedBreak?.BreakEndTimeInUtc?.RunningDateTime.Ticks},current time => {currentUtcDateTime.Ticks}");

                    if (_inMemoryDb.CurrentRunningFixedBreak == null || _inMemoryDb.CurrentRunningFixedBreak.BreakEndTimeInUtc.RunningDateTime.Ticks <= currentUtcDateTime.Ticks)
                    {
                        _loggingManager.Info("Break time Completed but Break running yet. try to run TryFixedBreakEndSync");
                        ApplicationDateTimeEntity FixedBreakEndTime = _inMemoryDb.CurrentRunningFixedBreak == null ? null : _inMemoryDb?.CurrentRunningFixedBreak?.BreakEndTimeInUtc;
                        TryFixedBreakEndSync(FixedBreakEndTime);
                    }
                    if(_inMemoryDb.CurrentRunningFixedBreak != null && _inMemoryDb.CurrentRunningFixedBreak.BreakEndTimeInUtc.RunningDateTime.Ticks > currentUtcDateTime.Ticks)
                    {
                        _loggingManager.Info("Break time not Completed yet. try to set a trigger a feature event TryFixedBreakEndSync");
                        CloseAnyBreakSchedules();
                        _fixedBreakEndCancellationToken = new CancellationTokenSource();
                        _taskManagementService.TriggerActionAt(_inMemoryDb.CurrentRunningFixedBreak.BreakEndTimeInUtc,
                        _ => TryFixedBreakEndSync(),
                        _fixedBreakEndCancellationToken.Token);
                    }
                    if (_inMemoryDb.IsCurrentlyOnFixedBreak)
                    {
                        return;
                    }
                }

                if (!CheckForBreaksScheduleConfigChange())
                {
                    _loggingManager.Info("Breaks Schedule Config is not changed. So, return");
                    return;
                }

                CloseAnyBreakSchedules();

                _fixedBreakStartCancellationToken?.Cancel(false);
                _fixedBreakEndCancellationToken?.Cancel(false);

                if (_inMemoryDb.FixedBreakTimings == null)
                {
                    _loggingManager.Info("No FixedBreakTimings in InMemory. So, return");
                    return;
                }
                var breakStartTimeInUtc = _inMemoryDb.FixedBreakTimings.BreakStartTimeInUtc;
                var breakEndTimeInUtc = _inMemoryDb.FixedBreakTimings.BreakEndTimeInUtc;

                if (breakStartTimeInUtc != null)
                {
                    var breakStartDateTime = breakStartTimeInUtc.RunningDateTime;
                    if (breakStartDateTime.Ticks < currentUtcDateTime.Ticks)
                    {
                        _loggingManager.Info($"BreakStartTimeInUtc({breakStartDateTime}) < currentTime({currentUtcDateTime}). So, need to start fixed break");
                        TimeSpan timespanUntillEndtime = _applicationDateTimeService.GetCurrentUtcDateTime().GetTimeSpanUntil(breakEndTimeInUtc);
                        if (timespanUntillEndtime > new TimeSpan(0, 0, 10))
                        {
                            _loggingManager.Info("fixed break end time is greater than 10 sec timespan. so TryFixedBreakStartSync");
                            TryFixedBreakStartSync();
                        }
                        else
                        {
                            _loggingManager.Info($"fixed break end time is less than 10 sec timespan({timespanUntillEndtime}).");
                        }
                    }
                    else
                    {
                        _fixedBreakStartCancellationToken = new CancellationTokenSource();

                        _loggingManager.Info($"Creating a task schedule to start fixed break at {breakStartTimeInUtc}");

                        _taskManagementService.TriggerActionAt(breakStartTimeInUtc,
                            _ => TryFixedBreakStartSync(),
                            _fixedBreakStartCancellationToken.Token);
                    }
                }

                if (breakEndTimeInUtc != null)
                {
                    _fixedBreakEndCancellationToken = new CancellationTokenSource();
                    breakEndTimeInUtc = breakEndTimeInUtc.AddTimeSpan(TimeSpan.FromSeconds(1));
                    _loggingManager.Info($"Creating a task schedule to finish fixed break at {breakEndTimeInUtc}");
                    _taskManagementService.TriggerActionAt(breakEndTimeInUtc,
                        _ => TryFixedBreakEndSync(),
                        _fixedBreakEndCancellationToken.Token);
                }
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
            finally
            {
                _loggingManager.Exit("ScheduleFixedBreakTriggers", "FixedBreaksService");
            }
        }

        private bool CheckForBreaksScheduleConfigChange()
        {
            try
            {
                _loggingManager.Enter("FixedBreaksService CheckForBreaksScheduleConfigChange");
                if (_inMemoryDb == null || _inMemoryDb.TrackerConfigFromServer == null)
                {
                    _loggingManager.Info("In memory db or server configuration entity or FixedBreaksSchedule is empty.");
                    return false;
                }

                FixedBreakTimings fixedBreakDetails = GetFixedBreaksTimings();

                string inMemoryBreakTimings = _inMemoryDb.FixedBreakTimings?.ToString();
                string newlyCreatedBreakTimings = fixedBreakDetails?.ToString();

                if (inMemoryBreakTimings != newlyCreatedBreakTimings)
                {
                    _inMemoryDb.FixedBreakTimings = fixedBreakDetails;
                    _loggingManager.Info($"Detected FixedBreakTimings => {_inMemoryDb.FixedBreakTimings}");
                    return true;
                }

                _loggingManager.Info($"FixedBreakTimings => {inMemoryBreakTimings} were not changed ");
                return false;
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
                return false;
            }
            finally
            {
                _loggingManager.Exit("FixedBreaksService CheckForBreaksScheduleConfigChange");
            }
        }

        public void TryFixedBreakStartAsync(CancellationToken? cancellationToken = null, ApplicationDateTimeEntity applicationDateTimeEntity = null)
        {
            _loggingManager.Enter("TryFixedBreakStartAsync", "FixedBreaksService ");
            applicationDateTimeEntity ??= _applicationDateTimeService.GetCurrentUtcDateTime();

            FixedBreakStartCommand fixedBreakStartCommand = _unityContainer.Resolve<FixedBreakStartCommand>();

            fixedBreakStartCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            fixedBreakStartCommand.Description = $"Fixed break Start Async at {applicationDateTimeEntity}";
            fixedBreakStartCommand.CancellationToken = cancellationToken;

            _eventsTimeChampCommandManager.QueueCommandForExecution(fixedBreakStartCommand);
            _loggingManager.Exit("TryFixedBreakStartAsync", "FixedBreaksService ");
        }

        public void TryFixedBreakStartSync(ApplicationDateTimeEntity applicationDateTimeEntity = null)
        {
            _loggingManager.Enter("TryFixedBreakStartSync", "FixedBreaksService ");
            applicationDateTimeEntity ??= _applicationDateTimeService.GetCurrentUtcDateTime();
            FixedBreakStartCommand fixedBreakStartCommand = _unityContainer.Resolve<FixedBreakStartCommand>();

            fixedBreakStartCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            fixedBreakStartCommand.Description = $"Fixed break Start Sync at {applicationDateTimeEntity}";

            fixedBreakStartCommand.Execute().ConfigureAwait(false);
            _loggingManager.Exit("TryFixedBreakStartSync", "FixedBreaksService ");
        }

        public void TryFixedBreakEndSync(ApplicationDateTimeEntity applicationDateTimeEntity = null)
        {
            _loggingManager.Enter("TryFixedBreakEndSync", "FixedBreaksService ");
            applicationDateTimeEntity ??= _applicationDateTimeService.GetCurrentUtcDateTime();

            FixedBreakEndCommand fixedBreakEndCommand = _unityContainer.Resolve<FixedBreakEndCommand>();

            fixedBreakEndCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            fixedBreakEndCommand.Description = $"Fixed break end at {applicationDateTimeEntity}";
            fixedBreakEndCommand.Execute().ConfigureAwait(false);
            _loggingManager.Exit("TryFixedBreakEndSync", "FixedBreaksService ");

        }
        public void TryFixedBreakEndAsync(CancellationToken? cancellationToken = null, ApplicationDateTimeEntity applicationDateTimeEntity = null)
        {
            _loggingManager.Enter("TryFixedBreakEndAsync", "FixedBreaksService ");
            applicationDateTimeEntity ??= _applicationDateTimeService.GetCurrentUtcDateTime();

            FixedBreakEndCommand fixedBreakEndCommand = _unityContainer.Resolve<FixedBreakEndCommand>();

            fixedBreakEndCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            fixedBreakEndCommand.Description = $"Fixed break end at {applicationDateTimeEntity}";
            fixedBreakEndCommand.CancellationToken = cancellationToken;

            _eventsTimeChampCommandManager.QueueCommandForExecution(fixedBreakEndCommand);
            _loggingManager.Exit("TryFixedBreakEndAsync", "FixedBreaksService ");
        }

        public void CloseAnyBreakSchedules()
        {
            _loggingManager.Enter("CloseAnyBreakSchedules", "FixedBreaksService");
            _loggingManager.Info("Closed all Break Schedules");
            _fixedBreakStartCancellationToken?.Cancel(false);
            _fixedBreakEndCancellationToken?.Cancel(false);

            _fixedBreakStartCancellationToken = null;
            _fixedBreakEndCancellationToken = null;
            _loggingManager.Exit("CloseAnyBreakSchedules", "FixedBreaksService");
        }

        public FixedBreakTimings GetFixedBreaksTimings()
        {
            try
            {
                _loggingManager.Enter("GetFixedBreaksTimings", "FixedBreaksService");
                List<BreaksModel> fixedBreakSchedules = _inMemoryDb.TrackerConfigFromServer.Breaks;

                if (fixedBreakSchedules == null || fixedBreakSchedules.Count == 0)
                {
                    _loggingManager.Info("Could not find fixed breaks for the user.");
                    return null;
                }

                ApplicationDateTimeEntity currentDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();
                long currentUtcDateTimeTicks = currentDateTimeEntity.RunningDateTime.Ticks;
                DateTime currentDate = currentDateTimeEntity.RunningDate;
                DayOfWeek currentTimeSheetDayEnum = currentDate.DayOfWeek;


                fixedBreakSchedules = fixedBreakSchedules.Where(x => (DayOfWeek)x.DayOfWeekEnum - 1 == currentTimeSheetDayEnum).ToList();

                if (fixedBreakSchedules.Count < 1)
                {
                    _loggingManager.Info("fixedBreakSchedules count is < 1");
                    return null;
                }

                List<FixedBreakTimings> fixedBreaksList = new List<FixedBreakTimings>();

                fixedBreakSchedules.ForEach(breakDetails =>
                {
                    if (breakDetails.BreakStartTime != null && breakDetails.BreakEndTime != null)
                    {
                        fixedBreaksList.Add(new FixedBreakTimings()
                        {
                            BreakStartTimeInUtc = new ApplicationDateTimeEntity(new DateTime(currentDate.AddMilliseconds(breakDetails.BreakStartTime.Value.TotalMilliseconds).Ticks)),
                            BreakEndTimeInUtc = new ApplicationDateTimeEntity(new DateTime(currentDate.AddMilliseconds(breakDetails.BreakEndTime.Value.TotalMilliseconds).Ticks))
                        });
                    }

                });

                if (fixedBreaksList.Count < 1)
                {
                    _loggingManager.Info("fixedBreaksList count is < 1");
                    return null;
                }

                // Ignoring the past time period schedule timings
                fixedBreaksList = fixedBreaksList.Where(x => !(currentUtcDateTimeTicks >= x.BreakEndTimeInUtc.RunningDateTime.Ticks)).ToList();
                if (fixedBreaksList.Count == 0)
                {
                    _loggingManager.Info("Could not find fixed breaks for the user at current time period");
                    return null;
                }

                fixedBreaksList = fixedBreaksList.OrderBy(x => x.BreakStartTimeInUtc).ToList();

                return fixedBreaksList[0];
            }
            catch (Exception ex)
            {
                _loggingManager.Error("GetFixedBreaksTimings", ex);
                return null;
            }
            finally
            {
                _loggingManager.Exit("GetFixedBreaksTimings", "FixedBreaksService");
            }
        }

        public void RefreshFixedBreakScheduleTriggers()
        {
            _loggingManager.Enter("RefreshFixedBreakScheduleTriggers", "FixedBreaksService");
            CloseAnyBreakSchedules();
            _inMemoryDb.FixedBreakTimings = null;
            ScheduleFixedBreakTriggers();
            _loggingManager.Exit("RefreshFixedBreakScheduleTriggers", "FixedBreaksService");
        }

        //public void CheckFixedBreaksWorking()
        //{
        //    if (_inMemoryDb.IsThereAnActiveShiftNow() && _inMemoryDb.FixedBreakTimings is { BreakStartTimeInUtc: not null, BreakEndTimeInUtc: not null })
        //    {
        //        var currentUtcDateTime = _applicationDateTimeService.GetCurrentUtcDateTime().RunningDateTime.AddSeconds(1);

        //        var breakTimings = _inMemoryDb.CurrentRunningFixedBreak ?? _inMemoryDb.FixedBreakTimings;
        //        if (breakTimings == null)
        //        {
        //            _loggingManager.Info("CurrentRunningFixedBreak and FixedBreakTimings are null in inmemory");
        //            return;
        //        }
        //        var breakStartTimeInUtc = breakTimings.BreakStartTimeInUtc.RunningDateTime;
        //        var breakEndTimeInUtc = breakTimings.BreakEndTimeInUtc.RunningDateTime;

        //        _loggingManager.Info($"currentUtcDateTime: {currentUtcDateTime}, breakStartTimeInUtc: {breakStartTimeInUtc}, breakEndTimeInUtc: {breakEndTimeInUtc}");

        //        if (breakStartTimeInUtc.Ticks < currentUtcDateTime.Ticks && breakEndTimeInUtc.Ticks < currentUtcDateTime.Ticks && _inMemoryDb.IsCurrentlyOnFixedBreak)
        //        {
        //            _loggingManager.Info("Break end time has passed, but the fixed break has not ended");
        //            _fixedBreakEndCancellationToken?.Cancel(false);
        //            TryFixedBreakEndSync();
        //        }

        //        if (breakStartTimeInUtc.Ticks < currentUtcDateTime.Ticks && breakEndTimeInUtc.Ticks > currentUtcDateTime.Ticks && !_inMemoryDb.IsCurrentlyOnFixedBreak)
        //        {
        //            _loggingManager.Info("Break start time has passed, but the fixed break has not started");
        //            _fixedBreakStartCancellationToken?.Cancel(false);
        //            TryFixedBreakStartSync();
        //        }
        //    }
        //    else
        //    {
        //        _loggingManager.Info($"No active shift or FixedBreakTimings are null: {_inMemoryDb.FixedBreakTimings}");
        //    }
        //}

        public void Dispose()
        {
        }
    }
}

```

## FILE: TimeChamp.Tracker.Core\ActivityComponent\Interfaces\IIdleTimeService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TimeChamp.Tracker.Core.ActivityComponent.ApplicationEventArgs;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.DatabaseComponent.DbEntities;

namespace TimeChamp.Tracker.Core.ActivityComponent.Interfaces
{
    public interface IIdleTimeService
    {
        void MarkRunningActivityAsIdle(ActivityLogAppEntity activityLogAppEntity, ApplicationDateTimeEntity applicationDateTimeEntity, string eventReason, bool showBreakReasons = false);
        void KickStartIdleProcessWithNewActivityStart(ActivityLogAppEntity activityLogAppEntity, ApplicationDateTimeEntity applicationDateTimeEntity);

        Task UpdateIdleRecordAsWorkingOrNonWorking(bool isWorking, string eventReason,
            ApplicationDateTimeEntity applicationDateTimeEntity = null,BreakReasonsModel breakReason = null, bool isCompletedFromIdleSleep = false, string description = null);
        Task ForceCloseIdleRecord(string eventReason, ApplicationDateTimeEntity applicationDateTimeEntity = null);
        void DiscardIfAnyIdleSessionRunning(bool refreshUi = true);
        void CloseHalfIdleTimer();

        void DisposeHalfIdleTimerAfterComingFromSleep();
        void CloseHalfIdleTimerNoUiRefresh();
        void UpdateSplittedIdleRecordsAsWorkingOrNonWorking(List<ActivityLogAppEntity> idleActivitySplitsList);
        event EventHandler FullIdleTimerCompletedHandler;
        void MarkRecentIdleActivityAsIdle(ApplicationDateTimeEntity applicationDateTimeEntity, string eventReason, bool showBreakReasons = false);
        void CheckAndReinitializeIdle(TrackerActivityEventArgs trackerActivityEventArgs);
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\IIdleTimeConfirmationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.ViewComponent.ViewModels;

namespace TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels
{
    public interface IIdleTimeConfirmationViewModel : INotifyPropertyChanged
    {
        event EventHandler IdleConfirmationCompletedHandler;
        event EventHandler CurrentIdleSplitCompletedHandler;
        bool IsWorkDescriptionVisible { get; set; }
        bool IsIdleSplitScreenEnabled { get; set; }
        bool AbilityToSelectBreakReasons { get; }
        bool AbilityToSplitAwayTime { get; }
        string CompleteWorkingValidationMessage { get; set; }
        string WorkDescription { get; set; }
        string EditedIdleStart { get; set; }
        string EditedIdleEnd { get; set; }
        bool IsOtherOptionSelected { get; set; }
        bool IsCreateSplitEnabled { get; set; }
        bool IsIdleActivitySplitsListVisible { get; set; }
        bool DisableSplitAddAndPrimarySubmitDisabled { get; set; }
        bool DisableWorkingTypeChangeOption { get; set; }

        Guid OthersBreakReasonId { get; set; }

        BreakReasonsModel SelectedBreakReason { get; set; }
        List<SplitedTimeSpans> SplitedTimeSpans { get; set; }
        void LoadBreakReasons();
        void SetSplitedActivities();
        void RefreshBreakReasonsUi();
        event IdleLogEventHandler IdleConfirmationAsWorkingHandler;
        event IdleSplitComboTextChangeEventHandler IdleSplitComboTextChangeEventHandler;
        ObservableCollection<BreakReasonsModel> WorkingTypeBreakReasonsCollection { get; set; }

        void SetFromAndToTimesComboItems(TimeSpan actualIdleStartTime, TimeSpan actualIdleEndTime);

        ObservableCollection<BreakReasonsModel> BreakReasonsCollection { get; set; }

        void SplitWithSelectedTimings(IdleSplitInputModel idleSplitInputModel);
        void ApplySearchForBreakOptions(string searchText);
        public ObservableCollection<BreakQuestion> CurrentBreakQuestions { get; set; }
        public int CurrentQuestionIndex { get; set; }
        public List<QuestionResponses> LocalBreakOptionResponseModel { get; set; }
        ObservableCollection<BreakReasonsModel> AllBreakReasonsCollection { get; set; }
        ObservableCollection<BreakReasonsModel> NonWorkingTypeBreakReasonsCollection { get; set; }
        bool IsUserClickedYes { get; set; }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\ITrackingRepresentationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.ViewComponent.Common;

namespace TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels
{
    public interface ITrackingRepresentationViewModel : INotifyPropertyChanged
    {
        bool IsFinishEnabled { get; }
        bool IsStartEnabled { get; }
        bool IsBreakInEnabled { get; }
        bool IsBreakOutEnabled { get; }
        bool AreResumeOptionsVisible { get; set; }
        bool AreBreakOptionsVisible { get; set; }
        bool IsRollBackPunchCardEnabled { get; }
        bool IsSettingsVisible { get; set; }
        bool AreMoreOptionsVisible { get; set; }
        bool IsMyActivityVisible { get; set;}
        bool IsTimerVisible { get; set;}
        bool IsSummaryVisible { get; set; }
        bool IsAppSummaryDetailsVisible { get; set; }
        bool IsEventsVisible { get; set; }
        bool IsOtherOptionSelected { get; set; }
        public string BreakOptionValidationMessage { get; set; }
        ObservableCollection<BreakReasonsModel> BreakReasonsCollection { get; set; }
        BreakReasonsModel SelecetdBreakReason { get; set; }
        string UserTypedReason { get; set; }
        Guid OthersBreakReasonId { get; set; }

        event EventHandler LoadMyActivitiesEventHandler;
        event EventHandler LoadTimeSummaryEventHandler;
        event EventHandler LoadAppSummaryEventHandler;
        event EventHandler LoadSettingsEventHandler;
        event EventHandler LoadEventsEventHandler;
        event EventHandler SwitchToHomeViewEventHandler;
        event EventHandler BreakOptionsEnableHandler;
        event EventHandler BreakOptionsResetHandler;

        void UndoFinishTime();
        public RelayCommand StartCommand { get; }
        public RelayCommand FinishCommand { get; }
        public RelayCommand BreakInCommand { get; }
        public RelayCommand BreakOutCommand { get; }

        public RelayCommand PauseCommand { get; }
        public RelayCommand ResumeCommand { get; }
        public RelayCommand TakeBreakCommand { get; }
        public RelayCommand BreakReasonSelectionCommand { get; }
        public StringRelayCommand ResumeAfterAPeriodCommand { get; set; }
        string Title { get;  }
        bool ResumeAfterAPeriodCommandActive { get; set; }

        void LoadSummaryDetails();
        void LoadAppSummaryDetails();
        void LoadActivityDetails();
        void LoadSettings();
        void LoadTimerDetails();
        void LoadMoreOptions();
        void RefreshView();
        void LoadEventsDetails();
        void LoadBreakReasons();
        void BreakReasonSelectCommandHandler();
        void ApplySearchForBreakOptions(string searchText);
        public bool AbilityToPause { get; }
        public bool AbilityToResume { get; }
        public bool EligibleForAutoResume { get; }
        public bool AbilityToFinish { get; }

        public bool AreQuestionsVisible { get; }
        public bool ShowDescriptionBox { get; }

        public  ObservableCollection<BreakQuestion> CurrentBreakQuestions { get; set; }
        public int CurrentQuestionIndex { get; set; }


        public List<QuestionResponses> LocalBreakOptionResponseModel { get; set; }


    }
}
```

## FILE: TimeChamp.Tracker.Windows\MaintenanceComponent\StartUpManagerService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Text.RegularExpressions;
using IWshRuntimeLibrary;
using Microsoft.Win32;
using Microsoft.Win32.TaskScheduler;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces;
using TimeChamp.Tracker.Windows.ConfigComponent;
using Unity;
using File = System.IO.File;
using Task = System.Threading.Tasks.Task;

namespace TimeChamp.Tracker.Windows.MaintenanceComponent
{
    public class StartUpManagerService : IStartUpManagerService
    {
        private readonly ITimeChampDerivedConstantsProvider _timeChampDerivedConstantsProvider;
        private readonly IUnityContainer _unityContainer;
        private readonly ILoggingManager _loggingManager;
        private readonly IDeviceContextRegistryService _deviceContextRegistryService;
        private readonly IInMemoryDb _inMemoryDb;

        public StartUpManagerService(ITimeChampDerivedConstantsProvider timeChampDerivedConstantsProvider,
                                     IUnityContainer unityContainer,
                                     ILoggingManager loggingManager,
                                     IDeviceContextRegistryService deviceContextRegistryService,
                                     IInMemoryDb inMemoryDb)
        {
            _timeChampDerivedConstantsProvider = timeChampDerivedConstantsProvider;
            _unityContainer = unityContainer;
            _loggingManager = loggingManager;
            _deviceContextRegistryService = deviceContextRegistryService;
            _inMemoryDb = inMemoryDb;
        }

        public void AddApplicationToCurrentUserStartup()
        {
            _loggingManager.Enter("StartUpManagerService AddApplicationToCurrentUserStartup");
            SetStartRegistryKeys();

            Task.Factory.StartNew(() =>
            {
                Utilities.TryCatch("Installing shortcut in the startup", TaskSchedulerSetupInSilentMode);
            });
            _loggingManager.Exit("StartUpManagerService AddApplicationToCurrentUserStartup");
        }

        private void SetStartRegistryKeys()
        {
            Utilities.TryCatch("Setting the current executing assembly as the startup app", () =>
            {
                using (RegistryKey key =
                       Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (key != null)
                    {
                        key.SetValue(_timeChampDerivedConstantsProvider.StartupUserRegistryFullKey, $"\"{_timeChampDerivedConstantsProvider.TimeChampApplicationExeFullPath}\"");
                    }
                }
                using (RegistryKey key =
                     Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", true))
                {
                    if (key != null)
                    {
                        key.SetValue(_timeChampDerivedConstantsProvider.StartupUserRegistryFullKey, new byte[] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary);
                    }
                }
                using (RegistryKey keyAos =
                       Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (keyAos != null)
                    {
                        keyAos.SetValue(_timeChampDerivedConstantsProvider.AosStartupUserRegistryFullKey, $"\"{_timeChampDerivedConstantsProvider.AosApplicationExeFullPath}\"");
                    }
                }
                using (RegistryKey key = 
                    Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", true))
                {
                    if (key != null)
                    {
                        key.SetValue(_timeChampDerivedConstantsProvider.AosStartupUserRegistryFullKey, new byte[] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary);
                    }
                }
            });
        }

        private void InstallShortcutInStartUp()
        {
            Utilities.TryCatch("Installing shortcut in the startup", () =>
            {
                _timeChampDerivedConstantsProvider.LogEntries();

                if (!File.Exists(_timeChampDerivedConstantsProvider.StartupShortCutPathLink))
                {
                    WshShell wsh = new WshShell();
                    IWshShortcut shortcut = wsh.CreateShortcut(_timeChampDerivedConstantsProvider.StartupShortCutPathLink);
                    shortcut.TargetPath = _timeChampDerivedConstantsProvider.TimeChampApplicationExeFullPath;
                    shortcut.WindowStyle = 1;
                    shortcut.Description = _timeChampDerivedConstantsProvider.TimeChampCurrentProductName;
                    shortcut.WorkingDirectory = _timeChampDerivedConstantsProvider.TimeChampProductBaseFolder;
                    shortcut.Save();
                }


                if (!File.Exists(_timeChampDerivedConstantsProvider.AosStartupShortCutPathLink))
                {
                    WshShell wsh = new WshShell();
                    IWshShortcut shortcut = wsh.CreateShortcut(_timeChampDerivedConstantsProvider.AosStartupShortCutPathLink);
                    shortcut.TargetPath = _timeChampDerivedConstantsProvider.AosApplicationExeFullPath;
                    shortcut.WindowStyle = 1;
                    shortcut.Description = _timeChampDerivedConstantsProvider.TimeChampCurrentProductName;
                    shortcut.WorkingDirectory = _timeChampDerivedConstantsProvider.TimeChampProductBaseFolder;
                    shortcut.Save();
                }
            });
        }

        private void TaskSchedulerSetupInSilentMode()
        {
            _loggingManager.Enter("StartUpManagerService TaskSchedulerSetupInSilentMode");

#if !DEBUG
            ISilentModeHelper silentModeHelper = new WindowsSilentModeHelper(new WindowsConfigManager(), _loggingManager, new IoWrapper(), _inMemoryDb);

            if (silentModeHelper.IsTheApplicationRunningInSilentMode(true))
            {
                CreateTaskScheduler("SvcVtt");
            }
#endif
            _loggingManager.Exit("StartUpManagerService TaskSchedulerSetupInSilentMode");
        }

        public void CreateTaskScheduler(string prefix)
        {
            _loggingManager.Enter("StartUpManagerService CreateTaskScheduler");
            ITimeChampDerivedConstantsProvider timeChampDerivedConstantsProvider =
                _unityContainer.Resolve<ITimeChampDerivedConstantsProvider>();
            DeleteTaskScheduler();
            string deviceId = _deviceContextRegistryService.GetDeviceContextFromRegistryKey().DeviceId;

            Utilities.TryCatch("Setting up task " + prefix, () =>
            {
                DailyTrigger unboundTrigger = new DailyTrigger();
                using (TaskService taskService = new TaskService())
                {
                    TaskDefinition taskDefinition = TaskService.Instance.NewTask();
                    taskDefinition.Settings.DisallowStartIfOnBatteries = false;
                    taskDefinition.Settings.StopIfGoingOnBatteries = false;
                    taskDefinition.Settings.StartWhenAvailable = true;
                    taskDefinition.Settings.Hidden = false;
                    taskDefinition.Settings.RestartCount = 30;
                    taskDefinition.Settings.AllowHardTerminate = false;
                    taskDefinition.Settings.RunOnlyIfIdle = false;
                    taskDefinition.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
                    taskDefinition.Settings.RestartInterval = TimeSpan.FromMinutes(1);
                    taskDefinition.Settings.AllowDemandStart = true;
                    taskDefinition.RegistrationInfo.Author = "Organization";
                    taskDefinition.RegistrationInfo.Date = DateTime.Now.AddMinutes(10);
                    taskDefinition.RegistrationInfo.Description = "Executing Tasks";
                    unboundTrigger.StartBoundary = DateTime.Now.AddMinutes(5);
                    unboundTrigger.Repetition.Duration = TimeSpan.Zero;
                    unboundTrigger.Repetition.Interval = TimeSpan.FromMinutes(5);
                    unboundTrigger.Enabled = true;
                    taskDefinition.Triggers.Add(unboundTrigger);
                    taskDefinition.Actions.Add(new ExecAction(timeChampDerivedConstantsProvider.TimeChampApplicationExeFullPath, null, null));
                    taskService.RootFolder.RegisterTaskDefinition(prefix + "-Start-" + deviceId, taskDefinition);

                }
            });

            Utilities.TryCatch("Setting up aos task " + prefix, () =>
            {
                DailyTrigger unboundTrigger = new DailyTrigger();
                using (TaskService taskService = new TaskService())
                {
                    TaskDefinition taskDefinition = TaskService.Instance.NewTask();
                    taskDefinition.Settings.DisallowStartIfOnBatteries = false;
                    taskDefinition.Settings.StopIfGoingOnBatteries = false;
                    taskDefinition.Settings.StartWhenAvailable = true;
                    taskDefinition.Settings.Hidden = false;
                    taskDefinition.Settings.RestartCount = 30;
                    taskDefinition.Settings.AllowHardTerminate = false;
                    taskDefinition.Settings.RunOnlyIfIdle = false;
                    taskDefinition.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
                    taskDefinition.Settings.RestartInterval = TimeSpan.FromMinutes(1);
                    taskDefinition.Settings.AllowDemandStart = true;
                    taskDefinition.RegistrationInfo.Author = "Organization";
                    taskDefinition.RegistrationInfo.Date = DateTime.Now.AddMinutes(10);
                    taskDefinition.RegistrationInfo.Description = "Executing Tasks";
                    unboundTrigger.StartBoundary = DateTime.Now.AddMinutes(5);
                    unboundTrigger.Repetition.Duration = TimeSpan.Zero;
                    unboundTrigger.Repetition.Interval = TimeSpan.FromMinutes(5);
                    unboundTrigger.Enabled = true;
                    taskDefinition.Triggers.Add(unboundTrigger);
                    taskDefinition.Actions.Add(new ExecAction(timeChampDerivedConstantsProvider.AosApplicationExeFullPath, null, null));
                    taskService.RootFolder.RegisterTaskDefinition("aos" + prefix + "-Start-" + deviceId, taskDefinition);
                }
            });
        }
        
        public void DeleteTaskScheduler(string prefix = null)
        {
            Utilities.TryCatch("Delete task scheduler" + prefix, () =>
            {
                string pattern = @"\b(?:[Aa][Oo][Ss])?(TimeChamp|SvcVtt)-Start-\b";
                Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);

                //string deviceId = _deviceContextRegistryService.GetDeviceContextFromRegistryKey().DeviceId;
                using (TaskService taskService = new TaskService())
                {
                    TaskCollection TasksList = taskService.RootFolder.GetTasks(regex);
                    foreach (var task in TasksList)
                    {
                        taskService.RootFolder.DeleteTask(task.Name,false);
                    }
                }
            });
               
        }
    }
}
```

## FILE: TimeChamp.Tracker.Windows\ViewComponent\WindowsOsSpecificOperationsService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces;

namespace TimeChamp.Tracker.Windows.ViewComponent
{
    public class WindowsOsSpecificOperationsService : IOsSpecificOperationService
    {
        private readonly ILoggingManager _loggingManager;
        private readonly ITaskWrapper _taskWrapper;

        [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeleteFile(string name);
        public void UnblockPath(string path)
        {
            _loggingManager.Enter("UnblockPath", "WindowsOsSpecificOperationsService");
            string[] files = System.IO.Directory.GetFiles(path);
            string[] dirs = System.IO.Directory.GetDirectories(path);

            foreach (string file in files)
            {
                UnblockFile(file);
            }

            foreach (string dir in dirs)
            {
                UnblockPath(dir);
            }
            _loggingManager.Exit("UnblockPath", "WindowsOsSpecificOperationsService");
        }

        public bool UnblockFile(string fileName)
        {
            _loggingManager.Info("Enter & exit","UnblockPath", "WindowsOsSpecificOperationsService");
            return DeleteFile(fileName + ":Zone.Identifier");

        }

        public WindowsOsSpecificOperationsService(ILoggingManager loggingManager, ITaskWrapper taskWrapper)
        {
            _loggingManager = loggingManager;
            _taskWrapper = taskWrapper;
        }

        public void HideViewsOnSilentMode()
        {

        }
      
        public void Restart()
        {
            _loggingManager.Info("Application being restarted");
            _taskWrapper.ExecuteFunctionInUiThread("Restarting Timechamp", () =>
            {
                System.Windows.Forms.Application.Restart();
                System.Windows.Application.Current.Shutdown();
            });

        }

        public void Shutdown()
        {
            _loggingManager.Info("Request in for shutting down.");
            Thread.Sleep(TimeSpan.FromSeconds(2));
            Environment.Exit(0);
        }
    }
}

```

## FILE: TimeChamp.Tracker.Windows\ViewComponent\Services\WindowsNotificationService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System.Windows;
using System.Windows.Forms;
using TimeChamp.Tracker.Core.Properties;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.Services;
using MessageBox = System.Windows.MessageBox;

namespace TimeChamp.Tracker.Windows.ViewComponent.Services
{
    public class WindowsNotificationService : INotificationService
    {
        public void ShowAlertMessage(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK);
        }

        public void ShowInternetConnectionAlert()
        {
            MessageBox.Show(Resources.InternetAlertInfo, Resources.Network, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowNotification(string text, string tipText)
        {
            //var assembly = Assembly.GetExecutingAssembly();
            //var resourceName = AppConstants.AssemblyName + ".Snovasys_Logo.ico";
            //var nam1e = assembly.GetName();
            var notifyIcon = new NotifyIcon
            { 
                //Icon = new Icon(assembly.GetManifestResourceStream(resourceName)),

                Text = text,

                BalloonTipText = tipText,

                BalloonTipIcon = System.Windows.Forms.ToolTipIcon.None,

                Visible = true
            };
            notifyIcon.BalloonTipTitle = "Time Champ";
            notifyIcon.ShowBalloonTip(3000);
            notifyIcon.Dispose();
        }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ActivityComponent\EnsureTrackingService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Threading;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces;

namespace TimeChamp.Tracker.Core.ActivityComponent
{
    public class EnsureTrackingService : IEnsureTrackingService
    {
        private readonly IInMemoryDb _inMemoryDb;
        private readonly IApplicationDateTimeService _applicationDateTimeService;
        private readonly ITaskWrapper _taskWrapper;
        private readonly ILoggingManager _loggingManager;
        private readonly IDateCalendarService _dateCalendarService;
        private readonly IActivityController _activityController;
        private readonly ISilentModeHelper _silentModeHelper;
        private readonly IFixedBreaksService _fixedBreaksService;

        public EnsureTrackingService(
            IInMemoryDb inMemoryDb,
            IApplicationDateTimeService applicationDateTimeService,
            ITaskWrapper taskWrapper,
            ILoggingManager loggingManager,
            IDateCalendarService dateCalendarService,
            ISilentModeHelper silentModeHelper,
            IActivityController activityController,
            IFixedBreaksService fixedBreaksService)
        {
            _inMemoryDb = inMemoryDb;
            _applicationDateTimeService = applicationDateTimeService;
            _taskWrapper = taskWrapper;
            _loggingManager = loggingManager;
            _dateCalendarService = dateCalendarService;
            _activityController = activityController;
            _silentModeHelper = silentModeHelper;
            _fixedBreaksService = fixedBreaksService;
        }

        public void TriggerEnsureTracking()
        {
            _loggingManager.Enter("TriggerEnsureTracking", "EnsureTrackingService");
            _loggingManager.Info("if the application is in silent mode configuration changes"+_inMemoryDb.TrackerConfigFromServer.TrackerSettings.IsEmployeeCodeRequiredBeforeTracking);
            _taskWrapper.ExecuteFunctionInNewThread("Trigger Ensure Tracking Service",         
                () =>
                {
                    while (true)
                    {
                        _loggingManager.Info("Trigger Ensure Tracking Service => start");
                        if (_inMemoryDb.TrackerConfigFromServer != null && (_silentModeHelper.IsTheApplicationRunningInSilentMode(true) 
                                                                        || !_inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToPause))
                        {
                            bool shouldLockScreenTimeBeRemoved = _inMemoryDb.TrackerConfigFromServer.TrackerSettings.ShouldLockScreenTimeBeRemoved;

                            if ((!_inMemoryDb.TrackingInProgress
                                 || _inMemoryDb.TimeSummaryAppEntity == null
                                 || _inMemoryDb.TimeSummaryAppEntity.StartDateTimeEntity == null)
                                && _inMemoryDb.IsThereAnActiveShiftNow()
                                && !_inMemoryDb.IsCurrentlyOnFixedBreak
                                && (!shouldLockScreenTimeBeRemoved || (!_inMemoryDb.IsSystemCurrentlyLocked && shouldLockScreenTimeBeRemoved)))
                            {
                                _loggingManager.Info("Attempting to start the tracking as Tracker is not progress");
                                if ((_inMemoryDb.TrackerConfigFromServer.TrackerSettings.IsEmployeeCodeRequiredBeforeTracking && !string.IsNullOrWhiteSpace(_inMemoryDb.UserContextAppEntity.EmployeeCode)) || !_inMemoryDb.TrackerConfigFromServer.TrackerSettings.IsEmployeeCodeRequiredBeforeTracking || _silentModeHelper.IsTheApplicationRunningInSilentMode(true))
                                {
                                    bool isRequiredtoStart = true;

                                    if (!_silentModeHelper.IsTheApplicationRunningInSilentMode() && _inMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning)
                                    {
                                        _loggingManager.Info("Detected the Interactive with AbilityToPause => false,so skipping the start tracking due to personal mode is in active from TriggerEnsureTracking");
                                        isRequiredtoStart = false;
                                    }

                                    if (isRequiredtoStart)
                                    {
                                        _loggingManager.Info("Attempted to start the tracking as Tracker is not progress");
                                        _activityController.StartTracking(false, _applicationDateTimeService.GetCurrentUtcDateTime());
                                    }
                                }
                                Thread.Sleep(TimeSpan.FromSeconds(30));
                            }
                        }

                        Thread.Sleep(TimeSpan.FromSeconds(60));

                        _dateCalendarService.ScheduleShiftTriggers();
                        
                        _loggingManager.Info("Trigger Ensure Tracking Service => complete");
                    }
                });
            _loggingManager.Exit("TriggerEnsureTracking", "EnsureTrackingService");
        }
    }
}

```

## FILE: TimeChamp.Tracker.Core\ActivityComponent\IdleTimeService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using TimeChamp.Tracker.Core.ActivityComponent.ApplicationEventArgs;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.ActivityComponent.Models;
using TimeChamp.Tracker.Core.ApplicationCommands.ActivityQueue;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.DatabaseComponent.DbEntities;
using TimeChamp.Tracker.Core.InMemoryDatabase.AppEntities;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ServerComponent.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.Views;
using Unity;

namespace TimeChamp.Tracker.Core.ActivityComponent
{
    public class IdleTimeService : IIdleTimeService
    {
        private readonly IInMemoryDb _inMemoryDb;
        private readonly IApplicationDateTimeService _applicationDateTimeService;
        private readonly ILoggingManager _loggingManager;
        private readonly IUnityContainer _unityContainer;
        private readonly IUserNotificationViewModel _userNotificationViewModel;
        private readonly IApplicationEventsService _applicationEventsService;
        private readonly IKeyActionsLogger _keyActionsLogger;
        private readonly IUserService _userService;
        private readonly ITaskWrapper _taskWrapper;
        private Timer _fullIdleTimer;
        private Timer _halfIdleTimer;
        private Timer _idleAlertTimer;
        private Timer _idlePopupTimer;
        public event EventHandler FullIdleTimerCompletedHandler;
        private readonly ISummariesLogger _summariesLogger;

        public IdleTimeService(IInMemoryDb inMemoryDb,
                               IApplicationDateTimeService applicationDateTimeService,
                               ILoggingManager loggingManager,
                               IUnityContainer unityContainer,
                               IUserNotificationViewModel userNotificationViewModel,
                               IApplicationEventsService applicationEventsService,
                               IKeyActionsLogger keyActionsLogger,
                               IUserService userService,
                               ITaskWrapper taskWrapper,
                               ISummariesLogger summariesLogger)
        {
            _inMemoryDb = inMemoryDb;
            _applicationDateTimeService = applicationDateTimeService;
            _loggingManager = loggingManager;
            _unityContainer = unityContainer;
            _userNotificationViewModel = userNotificationViewModel;
            _applicationEventsService = applicationEventsService;
            _keyActionsLogger = keyActionsLogger;
            _userService = userService;
            _taskWrapper = taskWrapper;
            _summariesLogger = summariesLogger;
        }

        public void KickStartIdleProcessWithNewActivityStart(ActivityLogAppEntity activityLogAppEntity, ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            _loggingManager.Enter("KickStartIdleProcessWithNewActivityStart", "IdleTimeService");

            _loggingManager.Info($"Disposing half idle timer at KickStartIdleProcessWithNewActivityStart -{activityLogAppEntity}");
            _halfIdleTimer?.Dispose();
            _fullIdleTimer?.Dispose();
            _idleAlertTimer?.Dispose();
            _idlePopupTimer?.Dispose();
            ControlIdlePopupTimer(false, "reseting popup timer");

            _inMemoryDb.IdleConstructionIdleLogEntity = null;
            _inMemoryDb.IdleConstructionActivityLogEntity = null;

            if (_inMemoryDb.TrackerConfigFromServer.TrackerSettings.StopIdleFunctionality)
            {
                _loggingManager.Info("Idle functionality stops in teardown functionality");
                return;
            }

            int trackerSettingsIdleTimeFrequency = GetIdleTimeFrequency(activityLogAppEntity);
            int idleTimePopupAfterIdleStarted = _inMemoryDb.TrackerConfigFromServer.TrackerSettings.IdlePopupAfterIdleDetectedInMinutes;

            if (trackerSettingsIdleTimeFrequency == 0)
            {
                _loggingManager.Info($"No Idle time is configured for {activityLogAppEntity.ApplicationName}. The calculation of idle time has been halted.");
                return;
            }

            int trackerSettingsHalfIdleTimeConversionMilliseconds = _inMemoryDb.TrackerConfigFromServer.TrackerSettings.HalfIdleTimeConversionMilliseconds;
            int trackerSettingsFullIdleTimeConversionMilliseconds = _inMemoryDb.TrackerConfigFromServer.TrackerSettings.FullIdleTimeConversionMilliseconds;

            int idleTimeAlertConfigurationInMinutes =
                _inMemoryDb.UserContextAppEntity.IdleTimeAlertInMin is { } and not 0
                    ? _inMemoryDb.UserContextAppEntity.IdleTimeAlertInMin.Value
                    : _inMemoryDb.TrackerConfigFromServer.TrackerSettings.IdleTimeAlertInMinutes;

            _halfIdleTimer = new Timer(trackerSettingsIdleTimeFrequency * trackerSettingsHalfIdleTimeConversionMilliseconds);

            _halfIdleTimer.Elapsed += (_, _) => MarkPotentialIdleNotification(activityLogAppEntity, applicationDateTimeEntity);
            _halfIdleTimer.AutoReset = false;
            _halfIdleTimer.Start();

            _fullIdleTimer = new Timer(trackerSettingsIdleTimeFrequency * trackerSettingsFullIdleTimeConversionMilliseconds);
            _fullIdleTimer.Elapsed += (_, _) => MarkApplicationIdleTimeStarted("Countdown Timer Completed");
            _fullIdleTimer.AutoReset = false;
            _fullIdleTimer.Start();

            _idlePopupTimer = new Timer((trackerSettingsIdleTimeFrequency + idleTimePopupAfterIdleStarted) * trackerSettingsFullIdleTimeConversionMilliseconds);
            _idlePopupTimer.Elapsed += (_, _) => { 
                ControlIdlePopupTimer(true, "Popup Timer Completed");
                ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
                if (trackerInteractiveViewModel?.IsIdleFullConfirmationVisible == true)
                {
                    ITrackerInteractiveControl trackerInteractiveControl = _unityContainer.Resolve<ITrackerInteractiveControl>();
                    trackerInteractiveControl?.BringToForeground();
                }
            };
            _idlePopupTimer.AutoReset = false;
            _idlePopupTimer.Start();

            _idleAlertTimer = new Timer(TimeSpan.FromMinutes(idleTimeAlertConfigurationInMinutes).TotalMilliseconds);
            _idleAlertTimer.Elapsed += (_, _) => ProcessIdleTimeAlert();
            _idleAlertTimer.AutoReset = false;
            _idleAlertTimer.Start();
            _loggingManager.Exit("KickStartIdleProcessWithNewActivityStart", "IdleTimeService");
        }

        private void ControlIdlePopupTimer(bool status, string decsription, bool noNeedRefresh = false)
        {
            _loggingManager.Enter("RefreshUi", "OpenIdlePopupTimer");
            _loggingManager.Info($"{decsription}");
            ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
            trackerInteractiveViewModel.IsIdlePopupOpened = status;
            if (!noNeedRefresh)
            {
                trackerInteractiveViewModel.RefreshIdleRelatedValues();
            }
            _loggingManager.Exit("RefreshUi", "OpenIdlePopupTimer");
        }

        private int GetIdleTimeFrequency(ActivityLogAppEntity activityLogAppEntity)
        {
            var idletimeFrequency = _inMemoryDb.TrackerConfigFromServer.TrackerSettings.IdleTimeFrequency;
            if (activityLogAppEntity is { ApplicationIdleTimeConfig: not null })
            {
                _loggingManager.Info($"Detected ApplicationIdleTimeConfig => {activityLogAppEntity.ApplicationIdleTimeConfig}");

                idletimeFrequency = (int)activityLogAppEntity.ApplicationIdleTimeConfig;
            }
            return idletimeFrequency;
        }

        private void ProcessIdleTimeAlert()
        {
            Utilities.TryCatchAsync("Processing idle time alert", async () =>
            {
                if (!_inMemoryDb.IsThereAnActiveShiftNow())
                {
                    _loggingManager.Info("There is no valid shift. So, not Processing Idle Time Alert");
                    return;
                }

                ApplicationDateTimeEntity currentApplicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();

                ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

                if (idleConstructionIdleLogEntity == null)
                {
                    _loggingManager.Info("Did not find any idle record. So ignoring to send alert to manager");
                    return;
                }

                ApplicationDateTimeEntity idleStartTime = new ApplicationDateTimeEntity(idleConstructionIdleLogEntity.ApplicationStartTime);

                TimeTrackerConfigModel trackerConfigFromServer = _inMemoryDb.TrackerConfigFromServer;

                if (trackerConfigFromServer.WorkHours != null
                    && trackerConfigFromServer.WorkHours.Count > 0
                    && _inMemoryDb.UserContextAppEntity != null)
                {
                    SendIdleTimeEmailToManagerInputModel sendIdleTimeEmailToManagerInputModel = new SendIdleTimeEmailToManagerInputModel
                    {
                        IdleTime = Convert.ToInt32(idleStartTime.GetTimeSpanUntil(currentApplicationDateTimeEntity).TotalMinutes),
                        OffSet = trackerConfigFromServer.TrackerSettings.OffSet,
                        TimeZone = trackerConfigFromServer.WorkHours[0].TimeZoneShortName,
                        TimeZoneAbbrevation = trackerConfigFromServer.WorkHours[0].TimeZoneShortName,
                        TimeZoneName = trackerConfigFromServer.WorkHours[0].TimeZoneShortName,
                        DesktopDeviceId = _inMemoryDb.DeviceContextAppEntity.DeviceId,
                        CompanyId = _inMemoryDb.UserContextAppEntity.CompanyId
                    };

                    await _userService.SendIdleTimeEmailToManager(sendIdleTimeEmailToManagerInputModel).ConfigureAwait(false);
                }
            }).ConfigureAwait(false);
        }

        private void MarkPotentialIdleNotification(
            ActivityLogAppEntity activityLogAppEntity,
            ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            try
            {
                _loggingManager.Enter("MarkPotentialIdleNotification", "IdleTimeService");
                _loggingManager.Info("Idle Record Marked for half idle " + activityLogAppEntity);

                if (!_inMemoryDb.TrackingInProgress)
                {
                    DiscardIfAnyIdleSessionRunning();
                    _loggingManager.Info("TrackingInProgress is false. So return");
                    return;
                }

                if (activityLogAppEntity.Id != _inMemoryDb.ActivityStreamsForSyncAppEntity.RunningActivityLogAppEntity.Id)
                {
                    _loggingManager.Info("Try to run Idle record for previous activity. so, ignoring half idle");

                    HandleDummyIdleRecord(activityLogAppEntity);

                    return;
                }

                ActivityLogAppEntity idleLogAppEntity = CreateNewActivityForIdlePopup(activityLogAppEntity, applicationDateTimeEntity);

                _inMemoryDb.ActivityStreamsForSyncAppEntity.ActivityLogDbEntities[idleLogAppEntity.Id] = idleLogAppEntity;

                _inMemoryDb.IdleConstructionActivityLogEntity = activityLogAppEntity;
                _inMemoryDb.IdleConstructionIdleLogEntity = idleLogAppEntity;

                IHalfIdleTimeViewModel halfIdleTimeViewModel = _unityContainer.Resolve<IHalfIdleTimeViewModel>();
                halfIdleTimeViewModel.StartHalfIdleTime(GetIdleTimeFrequency(activityLogAppEntity));

                IIdleTimeConfirmationViewModel idleTimeConfirmationViewModel = _unityContainer.Resolve<IIdleTimeConfirmationViewModel>();
                idleTimeConfirmationViewModel.IsWorkDescriptionVisible = false;
                idleTimeConfirmationViewModel.IsIdleSplitScreenEnabled = false;

                _applicationEventsService.PushATrackerEvent("Idle countdown timer Started.", _applicationDateTimeService.GetCurrentUtcDateTime());

                RefreshUi();

                _userNotificationViewModel.Close();

                ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
                if (trackerInteractiveViewModel?.IsHalfIdleTimeVisible == true)
                {
                    ITrackerInteractiveControl trackerInteractiveControl = _unityContainer.Resolve<ITrackerInteractiveControl>();
                    trackerInteractiveControl?.BringToForeground();
                }
            }
            catch (Exception ex)
            {
                _loggingManager.Error(ex, "MarkPotentialIdleNotification", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("MarkPotentialIdleNotification", "IdleTimeService");
            }

        }

        private ActivityLogAppEntity CreateNewActivityForIdlePopup(ActivityLogAppEntity activityLogAppEntity, ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            _loggingManager.Info($"Creating New Activity For IdlePopup by using => {activityLogAppEntity}");
            DateTime runningTime = applicationDateTimeEntity.RunningDateTime;
            TimeSpan inactivityGap = runningTime - activityLogAppEntity.LastActiveOn;
            if (inactivityGap > AppConstants.TimerConstants.InactivityThreshold)
            {
                activityLogAppEntity.InactiveTime += inactivityGap.TotalMinutes;
            }
            activityLogAppEntity.ApplicationEndTime = runningTime;
            activityLogAppEntity.LastActiveOn = runningTime;
            _loggingManager.Info($"After end time updated EndTimeUpdated => {activityLogAppEntity}");

            _inMemoryDb.ActivityStreamsForSyncAppEntity.ActivityLogDbEntities.AddOrUpdate(activityLogAppEntity.Id, activityLogAppEntity, (_, _) => activityLogAppEntity);

            ActivityLogAppEntity idleLogAppEntity = activityLogAppEntity.Clone();

            idleLogAppEntity.Id = Guid.NewGuid();
            idleLogAppEntity.IsPotentialIdleRecord = true;
            idleLogAppEntity.ApplicationStartTime = runningTime;
            _loggingManager.Info($"newly created log for idle => {idleLogAppEntity}");
            _summariesLogger.Log($"Created New Activity For IdlePopup by using => {activityLogAppEntity} as => {idleLogAppEntity}");
            return idleLogAppEntity;
        }

        private void HandleDummyIdleRecord(ActivityLogAppEntity activityLogAppEntity)
        {
            _loggingManager.Enter("MarkPotentialIdleNotification", "IdleTimeService");
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (activityLogAppEntity.ApplicationEndTime != null)
            {
                var nextActivityRecord = _inMemoryDb.ActivityStreamsForSyncAppEntity
                        .ActivityLogDbEntities.Values.Where(x => x.ApplicationStartTime >= activityLogAppEntity.ApplicationEndTime)
                        .ToList().OrderBy(x => x.ApplicationStartTime).ToList()
                        .FirstOrDefault();
                if (nextActivityRecord != null)
                {
                    TimeSpan inactivityGap = nextActivityRecord.ApplicationStartTime - activityLogAppEntity.LastActiveOn;
                    if (inactivityGap > AppConstants.TimerConstants.InactivityThreshold)
                    {
                        activityLogAppEntity.InactiveTime += inactivityGap.TotalMinutes;
                    }
                    activityLogAppEntity.ApplicationEndTime = nextActivityRecord.ApplicationStartTime;
                    activityLogAppEntity.LastActiveOn = nextActivityRecord.ApplicationStartTime;
                }
            }
            _loggingManager.Exit("MarkPotentialIdleNotification", "IdleTimeService");
        }

        private void MarkApplicationIdleTimeStarted(string eventReason)
        {
            try
            {
                _loggingManager.Enter("MarkApplicationIdleTimeStarted", "IdleTimeService");
                if (!_inMemoryDb.TrackingInProgress)
                {
                    DiscardIfAnyIdleSessionRunning();
                    _loggingManager.Info("TrackingInProgress is false. So Return");
                    return;
                }

                ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

                _loggingManager.Info("Idle Record started and firing the started event " + idleConstructionIdleLogEntity);

                _applicationEventsService.PushATrackerEvent("Idle Countdown timer completed.", _applicationDateTimeService.GetCurrentUtcDateTime());

                if (idleConstructionIdleLogEntity != null)
                {
                    idleConstructionIdleLogEntity.IsPotentialIdleRecord = true;
                    idleConstructionIdleLogEntity.CompletedIdleCycle = true;
                    idleConstructionIdleLogEntity.ApplicationEndTime = _applicationDateTimeService.GetCurrentUtcDateTime().RunningDateTime;
                    idleConstructionIdleLogEntity.LastActiveOn = _applicationDateTimeService.GetCurrentUtcDateTime().RunningDateTime;

                    if (_inMemoryDb.IdleConstructionActivityLogEntity != null)
                    {
                        _inMemoryDb.IdleConstructionActivityLogEntity.ApplicationEndTime = idleConstructionIdleLogEntity.ApplicationStartTime;
                        _inMemoryDb.ActivityStreamsForSyncAppEntity.RunningActivityLogAppEntity = null;
                    }
                    FullIdleTimerCompletedHandler?.Invoke(this, EventArgs.Empty);
                    RefreshUi();

                    _loggingManager.Info("Complete Idle log entity " + idleConstructionIdleLogEntity);
                    _summariesLogger.Log("Complete Idle log entity " + idleConstructionIdleLogEntity);
                    StartIdle(new ApplicationDateTimeEntity(idleConstructionIdleLogEntity.ApplicationStartTime), eventReason);
                }
                else
                {
                    _loggingManager.Info("Idle Record disappeared after the half idle and before full idle.");
                }

                _userNotificationViewModel.Close();
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception, "MarkApplicationIdleTimeStarted", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("MarkApplicationIdleTimeStarted", "IdleTimeService");

            }
        }

        private void RefreshUi()
        {
            _loggingManager.Enter("RefreshUi", "IdleTimeService");
            ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
            trackerInteractiveViewModel.RefreshIdleRelatedValues();
            _loggingManager.Exit("RefreshUi", "IdleTimeService");
        }

        public void MarkRunningActivityAsIdle(ActivityLogAppEntity activityLogAppEntity, ApplicationDateTimeEntity applicationDateTimeEntity, string eventReason, bool showBreakReasons = false)
        {
            try
            {
                _loggingManager.Enter("MarkRunningActivityAsIdle", "IdleTimeService");
                if (!_inMemoryDb.TrackingInProgress)
                {
                    DiscardIfAnyIdleSessionRunning();
                    _loggingManager.Info("TrackingInProgress is false. So Return");
                    return;
                }

                _loggingManager.Info("MarkRunningActivityAsIdle entry");

                if (activityLogAppEntity != null)
                {
                    ActivityLogAppEntity idleLogAppEntity = CreateNewActivityForIdlePopup(activityLogAppEntity, applicationDateTimeEntity);

                    _inMemoryDb.ActivityStreamsForSyncAppEntity.ActivityLogDbEntities[idleLogAppEntity.Id] = idleLogAppEntity;

                    _inMemoryDb.IdleConstructionActivityLogEntity = activityLogAppEntity;
                    _inMemoryDb.IdleConstructionIdleLogEntity = idleLogAppEntity;

                    _loggingManager.Info("Idle Record started and firing the started event " + idleLogAppEntity);

                    idleLogAppEntity.IsPotentialIdleRecord = true;
                    idleLogAppEntity.CompletedIdleCycle = true;

                    if (_inMemoryDb.IdleConstructionActivityLogEntity != null)
                    {
                        _inMemoryDb.IdleConstructionActivityLogEntity.ApplicationEndTime = idleLogAppEntity.ApplicationStartTime;
                        _inMemoryDb.ActivityStreamsForSyncAppEntity.RunningActivityLogAppEntity = null;
                    }

                    StartIdle(new ApplicationDateTimeEntity(idleLogAppEntity.ApplicationStartTime), eventReason);
                    FullIdleTimerCompletedHandler?.Invoke(this, EventArgs.Empty);
                    if (showBreakReasons)
                    {
                        ControlIdlePopupTimer(true, "sleep during idle");
                        ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
                        if (trackerInteractiveViewModel?.IsIdleFullConfirmationVisible == true)
                        {
                            ITrackerInteractiveControl trackerInteractiveControl = _unityContainer.Resolve<ITrackerInteractiveControl>();
                            trackerInteractiveControl?.BringToForeground();
                        }
                    }
                    _summariesLogger.Log("Idle Record started and firing the started event " + idleLogAppEntity);
                }

                RefreshUi();

                _userNotificationViewModel.Close();
            }
            catch (Exception ex)
            {
                _loggingManager.Error(ex, "MarkRunningActivityAsIdle", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("MarkRunningActivityAsIdle", "IdleTimeService");
            }

        }

        public void CloseHalfIdleTimer()
        {
            try
            {
                _loggingManager.Enter("CloseHalfIdleTimer", "IdleTimeService");
                ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

                if (idleConstructionIdleLogEntity != null)
                {
                    _inMemoryDb.IdleConstructionIdleLogEntity = null;
                    _inMemoryDb.IdleConstructionActivityLogEntity = null;

                    _loggingManager.Info("Disposing half idle timer at CloseHalfIdleTimer in side idleConstructionIdleLogEntity != null");
                    _halfIdleTimer?.Dispose();
                    _fullIdleTimer?.Dispose();
                    _idlePopupTimer?.Dispose();
                    ControlIdlePopupTimer(false, "reseting popup timer");
                    RefreshUi();

                    return;
                }

                _loggingManager.Info("Disposing half idle timer at CloseHalfIdleTimer out side idleConstructionIdleLogEntity != null");

                _halfIdleTimer?.Dispose();
                _fullIdleTimer?.Dispose();
                _idlePopupTimer?.Dispose();
                ControlIdlePopupTimer(false, "reseting popup timer");

                RefreshUi();
            }
            catch (Exception ex)
            {

                _loggingManager.Error(ex, " CloseHalfIdleTimer", "IdleTimeService");

            }
            finally
            {
                _loggingManager.Exit("CloseHalfIdleTimer", "IdleTimeService");

            }

        }

        public void CloseHalfIdleTimerNoUiRefresh()
        {
            try
            {
                _loggingManager.Enter("CloseHalfIdleTimerNoUiRefresh", "IdleTimeService");
                ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

                if (idleConstructionIdleLogEntity != null)
                {
                    _loggingManager.Info("idleConstructionIdleLogEntity is not null. And Disposing idle timers");

                    _inMemoryDb.IdleConstructionIdleLogEntity = null;
                    _inMemoryDb.IdleConstructionActivityLogEntity = null;

                    _halfIdleTimer?.Dispose();
                    _fullIdleTimer?.Dispose();
                    _idlePopupTimer?.Dispose();
                    ControlIdlePopupTimer(false, "reseting popup timer", true);

                    return;
                }

                _halfIdleTimer?.Dispose();
                _fullIdleTimer?.Dispose();
                _idlePopupTimer?.Dispose();
                ControlIdlePopupTimer(false, "reseting popup timer", true);
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
            finally
            {
                _loggingManager.Exit("CloseHalfIdleTimerNoUiRefresh", "IdleTimeService");
            }
        }

        private async Task CompleteIdleSession(string eventReason, ActivityLogAppEntity idleConstructionIdleLogEntity = null)
        {
            _loggingManager.Info("Completing the idle session");

            idleConstructionIdleLogEntity ??= _inMemoryDb.IdleConstructionIdleLogEntity.Clone();

            if (idleConstructionIdleLogEntity != null)
            {
                _loggingManager.Info($"Closing the session. Disposing half idle timer at CompleteIdleSession -{eventReason} in side idleConstructionIdleLogEntity != null where {idleConstructionIdleLogEntity}");
                _halfIdleTimer?.Dispose();
                _fullIdleTimer?.Dispose();
                _idlePopupTimer?.Dispose();
                ControlIdlePopupTimer(false, "reseting popup timer");

                await CompleteIdle(idleConstructionIdleLogEntity, eventReason).ConfigureAwait(false);

                RefreshUi();
                _loggingManager.Exit("CompleteIdleSession", "IdleTimeService");
                return;
            }

            _loggingManager.Info("Disposing idle timers.");
            _loggingManager.Info($"Disposing half idle timer at CompleteIdleSession -{eventReason} outside side idleConstructionIdleLogEntity != null where {idleConstructionIdleLogEntity}");
            _halfIdleTimer?.Dispose();
            _fullIdleTimer?.Dispose();
            _idlePopupTimer?.Dispose();
            ControlIdlePopupTimer(false, "reseting popup timer");

            await CompleteIdle(null, eventReason).ConfigureAwait(false);

            RefreshUi();
            _loggingManager.Exit("CompleteIdleSession", "IdleTimeService");
        }

        public void DiscardIfAnyIdleSessionRunning(bool refreshUi = true)
        {
            try
            {
                _loggingManager.Enter("DiscardIfAnyIdleSessionRunning", "IdleTimeService");
                ApplicationDateTimeEntity applicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();

                IDayActivitySummaryService dayActivitySummaryService = ApplicationUnityConfig.UnityContainer.Resolve<IDayActivitySummaryService>();

                DayActivitySummaryModel theCurrentRunningActivity = dayActivitySummaryService.GetTheCurrentRunningActivity(applicationDateTimeEntity);

                if (theCurrentRunningActivity is { TrackerStatus: TrackerStatusEnum.Idle })
                {
                    dayActivitySummaryService.CloseIfAnyActivityInProgress(applicationDateTimeEntity);
                }

                ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

                if (idleConstructionIdleLogEntity != null)
                {
                    _loggingManager.Info("Closing the session");

                    _inMemoryDb.IdleConstructionIdleLogEntity = null;
                    _inMemoryDb.IdleConstructionActivityLogEntity = null;

                    _loggingManager.Info("Disposing idle timers.");
                    _loggingManager.Info($"Disposing half idle timer at DiscardIfAnyIdleSessionRunning in side idleConstructionIdleLogEntity != null");
                    _halfIdleTimer?.Dispose();
                    _fullIdleTimer?.Dispose();
                    _idlePopupTimer?.Dispose();
                    ControlIdlePopupTimer(false, "reseting popup timer", !refreshUi);

                    if (refreshUi)
                    {
                        RefreshUi();
                    }
                    return;
                }

                _loggingManager.Info("Disposing idle timers.");
                _loggingManager.Info($"Disposing half idle timer at DiscardIfAnyIdleSessionRunning out side idleConstructionIdleLogEntity != null");
                _halfIdleTimer?.Dispose();
                _fullIdleTimer?.Dispose();
                _idlePopupTimer?.Dispose();
                ControlIdlePopupTimer(false, "reseting popup timer", !refreshUi);

                if (refreshUi)
                {
                    RefreshUi();
                }
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception, "DiscardIfAnyIdleSessionRunning", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("DiscardIfAnyIdleSessionRunning", "IdleTimeService");
            }
        }

        public async Task UpdateIdleRecordAsWorkingOrNonWorking(bool isWorking, string eventReason, ApplicationDateTimeEntity applicationDateTimeEntity = null,
            BreakReasonsModel breakReason = null, bool isCompletedFromIdleSleep = false, string description = null)
        {
            _loggingManager.Enter("UpdateIdleRecordAsWorkingOrNonWorking", "IdleTimeService");
            _loggingManager.Info($"Updating idle records as working or non working. {isWorking}, isCompletedFromIdleSleep {isCompletedFromIdleSleep}, description {description}");

            applicationDateTimeEntity ??= _applicationDateTimeService.GetCurrentUtcDateTime().AddTimeSpan(TimeSpan.FromMilliseconds(-400));

            ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity?.Clone();

            if (idleConstructionIdleLogEntity != null)
            {
                DayActivitySummaryModel mostRecentActivity = _unityContainer.Resolve<IDayActivitySummaryService>().GetTheMostRecentActivity();

                if (mostRecentActivity.EndApplicationDateTimeEntity != null &&
                    mostRecentActivity.EndApplicationDateTimeEntity.RunningDateTime > idleConstructionIdleLogEntity.ApplicationStartTime)
                {
                    _loggingManager.Error($"Found the idle related bug. {mostRecentActivity} along with {idleConstructionIdleLogEntity}");

                    idleConstructionIdleLogEntity.ApplicationStartTime = mostRecentActivity.EndApplicationDateTimeEntity.RunningDateTime;
                }

                idleConstructionIdleLogEntity.ApplicationEndTime = applicationDateTimeEntity.RunningDateTime;
                idleConstructionIdleLogEntity.LastActiveOn = applicationDateTimeEntity.RunningDateTime;
                idleConstructionIdleLogEntity.IsPotentialIdleRecord = false;
                idleConstructionIdleLogEntity.ConvertedFromIdle = isWorking;
                idleConstructionIdleLogEntity.ConfirmedAsIdle = true;
                idleConstructionIdleLogEntity.BreakReasonId ??= breakReason?.Id;
                idleConstructionIdleLogEntity.BreakReason ??= breakReason?.BreakReason;
                idleConstructionIdleLogEntity.BreakQuestionResponses ??= breakReason?.BreakQuestionResponses;
                idleConstructionIdleLogEntity.UserComments ??= description;
                idleConstructionIdleLogEntity.IsSystemWakeUpFromIdleSleep = isCompletedFromIdleSleep;

                _loggingManager.Info($"Sending the idleConstructionIdleLogEntity for the CompleteIdleSession => {idleConstructionIdleLogEntity}");
                _summariesLogger.Log($"Sending the idleConstructionIdleLogEntity for the CompleteIdleSession => {idleConstructionIdleLogEntity}");

                _inMemoryDb.ActivityStreamsForSyncAppEntity.ActivityLogDbEntities.AddOrUpdate(idleConstructionIdleLogEntity.Id, idleConstructionIdleLogEntity, (_, _) => idleConstructionIdleLogEntity);

                await CompleteIdleSession(eventReason, idleConstructionIdleLogEntity).ConfigureAwait(false);
            }
            _loggingManager.Exit("UpdateIdleRecordAsWorkingOrNonWorking", "IdleTimeService");
        }

        private void StartIdle(ApplicationDateTimeEntity applicationDateTimeEntity, string eventReason)
        {
            _loggingManager.Enter("StartIdle", "IdleTimeService");
            StartIdleCommand startIdleCommand = _unityContainer.Resolve<StartIdleCommand>();

            startIdleCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            startIdleCommand.Description = $"Idle time Start at {applicationDateTimeEntity}";
            startIdleCommand.EventReason = eventReason;

            string startExecution = $"[IDLE-TIME-SERVICE][START-EXECUTION][{startIdleCommand.ShortCode}][{startIdleCommand.CommandId}]{startIdleCommand.Description}";

            _keyActionsLogger.Log(startExecution);
            _loggingManager.Info(startExecution);

            startIdleCommand.ExecuteSync();

            string completedExecution = $"[IDLE-TIME-SERVICE][COMPLETE-EXECUTION][{startIdleCommand.ShortCode}][{startIdleCommand.CommandId}]{startIdleCommand.Description}";
            _keyActionsLogger.Log(completedExecution);
            _loggingManager.Info(completedExecution);

            RefreshUi();
            _loggingManager.Exit("StartIdle", "IdleTimeService");
        }

        private async Task CompleteIdle(ActivityLogAppEntity activityLogAppEntity, string eventReason)
        {
            _loggingManager.Enter("CompleteIdle", "IdleTimeService");
            ApplicationDateTimeEntity applicationDateTimeEntity = activityLogAppEntity == null
                                            ? _applicationDateTimeService.GetCurrentUtcDateTime()
                                            : new ApplicationDateTimeEntity(activityLogAppEntity.ApplicationEndTime);

            CompleteIdleCommand completeIdleCommand = _unityContainer.Resolve<CompleteIdleCommand>();

            completeIdleCommand.Payload = activityLogAppEntity;
            completeIdleCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            completeIdleCommand.Description = $"Idle time Complete at {applicationDateTimeEntity}";
            completeIdleCommand.EventReason = eventReason;

            string startExecution = $"[IDLE-TIME-SERVICE][START-EXECUTION][{completeIdleCommand.ShortCode}][{completeIdleCommand.CommandId}]{completeIdleCommand.Description}";

            _keyActionsLogger.Log(startExecution);
            _loggingManager.Info(startExecution);

            await completeIdleCommand.ExecuteSync().ConfigureAwait(false);

            string completedExecution = $"[IDLE-TIME-SERVICE][COMPLETE-EXECUTION][{completeIdleCommand.ShortCode}][{completeIdleCommand.CommandId}]{completeIdleCommand.Description}";
            _keyActionsLogger.Log(completedExecution);
            _loggingManager.Info(completedExecution);

            RefreshUi();
            _loggingManager.Exit("CompleteIdle", "IdleTimeService");
        }


        public async Task ForceCloseIdleRecord(string eventReason, ApplicationDateTimeEntity applicationDateTimeEntity = null)
        {
            _loggingManager.Enter("ForceCloseIdleRecord", "IdleTimeService");
            if (_inMemoryDb.IdleConstructionIdleLogEntity != null && _inMemoryDb.IdleConstructionIdleLogEntity.CompletedIdleCycle)
            {
                BreakReasonsModel OthersBreakReason = null;
                List<BreakReasonsModel> AllBreakReasonsList = _inMemoryDb.TrackerConfigFromServer.BreakOptions;
                if (AllBreakReasonsList != null && _inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true)
                {
                    OthersBreakReason = AllBreakReasonsList.Where(x => x.BreakReason.ToLower() == "others").FirstOrDefault();
                }
                await UpdateIdleRecordAsWorkingOrNonWorking(false, eventReason, applicationDateTimeEntity, OthersBreakReason).ConfigureAwait(false);
            }
            _loggingManager.Exit("ForceCloseIdleRecord", "IdleTimeService");
        }

        public void DisposeHalfIdleTimerAfterComingFromSleep()
        {
            _loggingManager.Enter("DisposeHalfIdleTimerAfterComingFromSleep", "IdleTimeService");
            if (_halfIdleTimer != null)
            {
                _loggingManager.Info("Disposing half idle timer after coming from sleep.");
                _halfIdleTimer?.Dispose();
            }
            else
            {
                _loggingManager.Info("Did not find any half idle timer after coming from sleep");
            }
            _loggingManager.Exit("DisposeHalfIdleTimerAfterComingFromSleep", "IdleTimeService");
        }

        public void UpdateSplittedIdleRecordsAsWorkingOrNonWorking(List<ActivityLogAppEntity> idleActivitySplitsList)
        {
            _loggingManager.Enter("UpdateSplittedIdleRecordsAsWorkingOrNonWorking", "IdleTimeService");
            if (idleActivitySplitsList == null || idleActivitySplitsList.Count == 0)
            {
                _loggingManager.Info("idleActivitySplitsList are empty");
                return;
            }
            ActivityLogAppEntity idleConstructionIdleLogEntity = _inMemoryDb.IdleConstructionIdleLogEntity;

            if (idleConstructionIdleLogEntity != null)
            {
                _loggingManager.Info("Closing the session");

                _inMemoryDb.IdleConstructionIdleLogEntity = null;
                _inMemoryDb.IdleConstructionActivityLogEntity = null;
            }

            _loggingManager.Info("Disposing idle timers.");
            _halfIdleTimer?.Dispose();
            _fullIdleTimer?.Dispose();
            _idlePopupTimer?.Dispose();
            ControlIdlePopupTimer(false, "reseting popup timer");

            var applicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime().AddTimeSpan(TimeSpan.FromMilliseconds(-400));
            idleActivitySplitsList = idleActivitySplitsList.OrderByDescending(x => x.ApplicationEndTime).ThenByDescending(x => x.ApplicationStartTime).ToList();
            var index = 0;
            idleActivitySplitsList.ForEach(x =>
                {
                    index++;

                    if (index == 1)
                    {
                        DayActivitySummaryModel mostRecentActivity = _unityContainer.Resolve<IDayActivitySummaryService>().GetTheMostRecentActivity();

                        if (mostRecentActivity.EndApplicationDateTimeEntity != null &&
                            mostRecentActivity.EndApplicationDateTimeEntity.RunningDateTime > x.ApplicationStartTime)
                        {
                            _loggingManager.Error($"Found the idle related bug. {mostRecentActivity} along with {x}");

                            x.ApplicationStartTime = mostRecentActivity.EndApplicationDateTimeEntity.RunningDateTime;
                        }
                        x.ApplicationEndTime = applicationDateTimeEntity.RunningDateTime;
                    }
                    x.IsPotentialIdleRecord = false;
                    x.ConfirmedAsIdle = true;
                    x.IsSplittedRecord = true;
                });

            _taskWrapper.ExecuteAsyncFunctionInNewThread("CompleteIdleTimeSplit", async () =>
            {
                await CompleteIdleTimeSplit(idleActivitySplitsList).ConfigureAwait(false);

            });

            RefreshUi();
            _loggingManager.Exit("UpdateSplittedIdleRecordsAsWorkingOrNonWorking", "IdleTimeService");
        }
        private async Task CompleteIdleTimeSplit(List<ActivityLogAppEntity> splittedIdlesList)
        {
            _loggingManager.Enter("CompleteIdleTimeSplit", "IdleTimeService");

            splittedIdlesList = splittedIdlesList.OrderByDescending(x => x.ApplicationEndTime).ThenByDescending(x => x.ApplicationStartTime).ToList();

            ApplicationDateTimeEntity applicationDateTimeEntity = splittedIdlesList.Count > 0
                                            ? _applicationDateTimeService.GetCurrentUtcDateTime()
                                            : new ApplicationDateTimeEntity(splittedIdlesList[0].ApplicationEndTime);

            CompleteIdleSplitCommandCommand completeIdleSplitCommandCommand = _unityContainer.Resolve<CompleteIdleSplitCommandCommand>();

            completeIdleSplitCommandCommand.Payload = splittedIdlesList;
            completeIdleSplitCommandCommand.TriggeredApplicationDateTimeEntity = applicationDateTimeEntity;
            completeIdleSplitCommandCommand.Description = $"Splitted Idle time Complete at {applicationDateTimeEntity}";
            completeIdleSplitCommandCommand.EventReason = "Set Summaries For splitted Idles";

            string startExecution = $"[IDLE-TIME-SERVICE][START-EXECUTION][{completeIdleSplitCommandCommand.ShortCode}][{completeIdleSplitCommandCommand.CommandId}]{completeIdleSplitCommandCommand.Description}";

            _keyActionsLogger.Log(startExecution);
            _loggingManager.Info(startExecution);

            await completeIdleSplitCommandCommand.ExecuteSync().ConfigureAwait(false);

            string completedExecution = $"[IDLE-TIME-SERVICE][COMPLETE-EXECUTION][{completeIdleSplitCommandCommand.ShortCode}][{completeIdleSplitCommandCommand.CommandId}]{completeIdleSplitCommandCommand.Description}";
            _keyActionsLogger.Log(completedExecution);
            _loggingManager.Info(completedExecution);
            _loggingManager.Exit("CompleteIdleTimeSplit", "IdleTimeService");

        }
        public void MarkRecentIdleActivityAsIdle(ApplicationDateTimeEntity applicationDateTimeEntity, string eventReason, bool showBreakReasons = false)
        {
            try
            {
                _loggingManager.Enter("MarkRecentIdleActivityAsIdle", "IdleTimeService");

                if (!_inMemoryDb.TrackingInProgress)
                {
                    DiscardIfAnyIdleSessionRunning();
                    _loggingManager.Info("TrackingInProgress is false. So Return");
                    return;
                }

                _loggingManager.Info("MarkRecentIdleActivityAsIdle entry");

                ApplicationDateTimeEntity timeSheetDate = AppEntityBase.GetTimeSheetDate(applicationDateTimeEntity);
                ActivityLogAppEntity idleLogAppEntity = _inMemoryDb.ActivityStreamsForSyncAppEntity.ActivityLogDbEntities.Values
                                                        .Where(x => x.TimeSheetDate == timeSheetDate.RunningDateTime && x.UserId == _inMemoryDb.UserContextAppEntity.UserId && ((x.IsPotentialIdleRecord && x.CompletedIdleCycle)||x.ConfirmedAsIdle))
                                                        .OrderByDescending(x => x.ApplicationStartTime).FirstOrDefault();

                if(idleLogAppEntity==null)
                {
                    idleLogAppEntity = new ActivityLogAppEntity();
                }

                idleLogAppEntity.IsPotentialIdleRecord = true;
                idleLogAppEntity.CompletedIdleCycle = true;
                _inMemoryDb.IdleConstructionActivityLogEntity = idleLogAppEntity;
                _inMemoryDb.IdleConstructionIdleLogEntity = idleLogAppEntity;

                _loggingManager.Info("Idle Record detected as recent summary now firing the started event " + idleLogAppEntity);

                StartIdle(applicationDateTimeEntity, eventReason);

                FullIdleTimerCompletedHandler?.Invoke(this, EventArgs.Empty);

                if (showBreakReasons)
                {
                    ControlIdlePopupTimer(true, "Recent activity summary detected as idle");
                    ITrackerInteractiveViewModel trackerInteractiveViewModel = _unityContainer.Resolve<ITrackerInteractiveViewModel>();
                    if (trackerInteractiveViewModel?.IsIdleFullConfirmationVisible == true)
                    {
                        ITrackerInteractiveControl trackerInteractiveControl = _unityContainer.Resolve<ITrackerInteractiveControl>();
                        trackerInteractiveControl?.BringToForeground();
                    }
                }

                RefreshUi();
                _userNotificationViewModel.Close();
            }
            catch (Exception ex)
            {
                _loggingManager.Error(ex, "MarkRecentIdleActivityAsIdle", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("MarkRecentIdleActivityAsIdle", "IdleTimeService");
            }

        }

        public void CheckAndReinitializeIdle(TrackerActivityEventArgs trackerActivityEventArgs)
        {
            try
            {
                _loggingManager.Enter("CheckAndReinitializeIdle", "IdleTimeService");
                //Re-initialize the idle if recent activity summary is idle
                IDayActivitySummaryService dayActivitySummaryService = ApplicationUnityConfig.UnityContainer.Resolve<IDayActivitySummaryService>();
                DayActivitySummaryModel mostRecentActivity = dayActivitySummaryService.GetTheCurrentRunningActivity(trackerActivityEventArgs.TrackedDateTime, true);
                if (_inMemoryDb.TrackerConfigFromServer.TrackerSettings.BlockScreensOnIdle &&
                    mostRecentActivity != null && mostRecentActivity.TrackerStatus == TrackerStatusEnum.Idle
                    && _inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true
                    && _inMemoryDb.TrackerConfigFromServer.BreakOptions?.Count > 0
                    && (mostRecentActivity.BreakReasonId == null || mostRecentActivity.BreakReasonId == Guid.Empty)
                    && mostRecentActivity.EndApplicationDateTimeEntity != null 
                    && mostRecentActivity.EndApplicationDateTimeEntity.GetTimeSpanUntil(trackerActivityEventArgs.TrackedDateTime) > TimeSpan.FromSeconds(3))
                {
                    _loggingManager.Info("Recent activity summary detected as Idle, so reinitializing the idle popup in progress");
                    DisposeHalfIdleTimerAfterComingFromSleep();
                    if (mostRecentActivity.EndApplicationDateTimeEntity != null)
                    {
                        mostRecentActivity = _inMemoryDb.DayActivitySummaryModels.Where(x => x.Id == mostRecentActivity.Id).FirstOrDefault();
                        mostRecentActivity.EndApplicationDateTimeEntity = null;
                    }
                    MarkRecentIdleActivityAsIdle(trackerActivityEventArgs.TrackedDateTime, "Persisting Idle State", true);
                    dayActivitySummaryService.PersistSummaries(trackerActivityEventArgs.TrackedDateTime);
                    _loggingManager.Info("Completed the reinitializing the idle popup where recent activity summary is idle");
                }
            }
            catch(Exception ex)
            {
                _loggingManager.Error(ex, "CheckAndReinitializeIdle", "IdleTimeService");
            }
            finally
            {
                _loggingManager.Exit("CheckAndReinitializeIdle", "IdleTimeService");
            }
        }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ActivityComponent\IEnsureTrackingService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Core.ActivityComponent
{
    public interface IEnsureTrackingService
    {
        void TriggerEnsureTracking();
    }
}
```

## FILE: TimeChamp.Tracker.Core\MaintenanceComponent\Interfaces\IStartUpManagerService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces
{
    public interface IStartUpManagerService
    {
        void AddApplicationToCurrentUserStartup();
        void CreateTaskScheduler(string prefix);
        void DeleteTaskScheduler(string prefix = null);
    }
}
```

## FILE: TimeChamp.Tracker.Core\ServerComponent\Interfaces\ITrackerLogsService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TimeChamp.Tracker.Core.ActivityComponent.Models;

namespace TimeChamp.Tracker.Core.ServerComponent.Interfaces
{
    public interface ITrackerLogsService
    {
        void FetchLogsAndPushToServer(DateTime uploadHitOn);
        Task<List<LogsOutputModel>> SystemInfoFetchLogsFilesAndPushToServer();
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\IHalfIdleTimeViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp

namespace TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels
{
    public interface IHalfIdleTimeViewModel
    {
        void HandleWindowClickedToProveAsWorking();
        void StartHalfIdleTime(int? frequency = null);
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\ITrackerInteractiveViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels
{
    public interface ITrackerInteractiveViewModel : INotifyPropertyChanged
    {
        event EventHandler LogoutUserHandler;
        event EventHandler SwitchViewHandler;

        bool IsSplashScreenVisible { get; set; }
        bool IsLoginViewVisible { get; set; }
        bool IsForgotPasswordVisible { get; set; }
        bool IsPunchCardViewVisible { get; }
        bool IsPlayStorePopupVisible { get; set; }
        bool IsPauseOrResumeViewVisible { get; }
        bool IsAnyViewVisible { get; }
        bool IsTrackerOptionsVisible { get; }
        bool IsHalfIdleTimeVisible { get; }
        bool IsIdleFullConfirmationVisible { get; }
        bool IsToubleshootAlertMessageVisible { get; }
        bool IsSyncAlertMessageVisible { get; }
        bool IsTrackingTroubleshootAlertVisible { get; }

        bool IsWindowShouldBeDisplayedOnTop { get; }
        bool IsReadOnlyViewVisible { get; }
        bool IsAppStorePopupVisible { get; set; }
        bool IsSyncMessagePopupOpened { get; set; }
        bool IsTroubleShootMessagePopupVisible { get; }
        bool IsNotStartedAlertMessagePopUpOpend { get; set; }
        string SetDashboardUrl();
        string SetEditTimeUrl();
        void LogoutCommandHandler();
        void RefreshVisibilities();
        Task TryToTroubleShootSyncProblem();
        Task TryToTroubleShootNotWorkStartingProblem();
        void SwitchToOtherRepresentation();
        void RefreshIdleRelatedValues();
        void SwitchIntoPersonalMode();
        void SwithIntoWorkingModeFromPersonalMode();
        bool IsExitVisible { get; }
        bool AbilityToViewEditTime { get; }
        bool AbilityToViewMyDashBoard { get; }
        bool IsIdlePopupOpened { get; set; }
        bool CanTakeViolationReasonsFromUser { get;}
        bool BlockAutoUserCreation { get; }
        bool IsEmployeeCodeView { get; set; }

    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\Interfaces\ViewModels\ITrackerUsageViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;

namespace TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels
{
    public interface ITrackerUsageViewModel : IDisposable
    {
        bool canViewIdleTime { get; }
        bool IsPersonalVisible { get; }
        bool IsUncheck { get; }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\ViewModels\HalfIdleTimeViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Timers;
using TimeChamp.Tracker.Core.ActivityComponent;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;

namespace TimeChamp.Tracker.Core.ViewComponent.ViewModels
{
    public class HalfIdleTimeViewModel : ViewModelBase, IHalfIdleTimeViewModel
    {
        private readonly ILoggingManager _loggingManager;
        private readonly IApplicationEventsService _applicationEventsService;
        private readonly IApplicationDateTimeService _applicationDateTimeService;
        private readonly IActivityApplicationTracking _activityApplicationTracking;


        private double _fullIdleTimeCountDown;
        private DateTime _currentTime;
        private DateTime _finalFullIdleTime;

        private Timer _halfIdleTimeTimer;

        public HalfIdleTimeViewModel(IInMemoryDb inMemoryDb,
                                     ILoggingManager loggingManager,
                                     IApplicationEventsService applicationEventsService,
                                     IApplicationDateTimeService applicationDateTimeService,
                                     IActivityApplicationTracking activityApplicationTracking)
        {
            InMemoryDb = inMemoryDb;
            _loggingManager = loggingManager;
            _applicationEventsService = applicationEventsService;
            _applicationDateTimeService = applicationDateTimeService;
            _activityApplicationTracking = activityApplicationTracking;

        }

        public IInMemoryDb InMemoryDb { get; }

        public double FullIdleTimeCountDown
        {
            get => _fullIdleTimeCountDown >= 0 ? _fullIdleTimeCountDown : 0;
            set
            {
                _fullIdleTimeCountDown = value;
                OnPropertyChanged();
            }
        }

        public void HandleWindowClickedToProveAsWorking()
        {
            try
            {
                _loggingManager.Info($"Clicked the countdown timer at the count of {(int)TimeSpan.FromMilliseconds(Convert.ToDouble(FullIdleTimeCountDown)).TotalSeconds}");
                ApplicationDateTimeEntity currentTime = _applicationDateTimeService.GetCurrentUtcDateTime();
                _activityApplicationTracking.ProduceDummyClick(currentTime, true);
                _applicationEventsService.PushATrackerEvent($"User reacted to countdown timer at the count of {(int)TimeSpan.FromMilliseconds(Convert.ToDouble(FullIdleTimeCountDown)).TotalSeconds}.", currentTime);
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
        }

        public void StartHalfIdleTime(int? frequency = null)
        {
            try
            {
                DisposeTimer();

                _loggingManager.Info("Starting Half Idle time");
                _finalFullIdleTime = DateTime.UtcNow.AddMilliseconds((frequency ?? InMemoryDb.TrackerConfigFromServer.TrackerSettings.IdleTimeFrequency) * (InMemoryDb.TrackerConfigFromServer.TrackerSettings.FullIdleTimeConversionMilliseconds - InMemoryDb.TrackerConfigFromServer.TrackerSettings.HalfIdleTimeConversionMilliseconds));
                _currentTime = DateTime.UtcNow;
                FullIdleTimeCountDown = (_finalFullIdleTime - _currentTime).TotalMilliseconds;
                _halfIdleTimeTimer = new Timer(1);
                _halfIdleTimeTimer.Elapsed += (_, _) =>
                {
                    DoHalfIdleTimeCountDown();
                };
                _halfIdleTimeTimer.AutoReset = true;
                _halfIdleTimeTimer.Start();
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
        }

        private void DoHalfIdleTimeCountDown()
        {
            Utilities.TryCatch(null, () =>
            {
                _currentTime = DateTime.UtcNow;

                if (FullIdleTimeCountDown <= 0)
                {
                    DisposeTimer();
                }
                else
                {
                    FullIdleTimeCountDown = (_finalFullIdleTime - _currentTime).TotalMilliseconds;
                }
            });
        }

        private void DisposeTimer()
        {
            try
            {
                if (_halfIdleTimeTimer != null)
                {
                    _halfIdleTimeTimer.Stop();
                    _halfIdleTimeTimer.Dispose();
                }
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
        }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\ViewModels\IdleTimeConfirmationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.ConfigManager;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.DatabaseComponent.DbEntities;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Common;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;

namespace TimeChamp.Tracker.Core.ViewComponent.ViewModels
{
    public class IdleTimeConfirmationViewModel : ViewModelBase, IIdleTimeConfirmationViewModel
    {
        private readonly ILoggingManager _loggingManager;
        private readonly IConfigManager _configManager;
        private readonly IIdleTimeService _idleTimeService;
        private readonly ITaskWrapper _taskWrapper;

        private bool _isWorkDescriptionVisible;
        private bool _isOtherOptionTextBoxVisible;
        private bool _isUserClickedYes;

        private string _completeWorkingValidationMessage;
        private string _workDescription;
        private bool _isIdleSplitScreenEnabled;
        private List<ActivityLogAppEntity> _idleActivitySplitsList = new();
        private List<SplitedTimeSpans> _splitedTimeSpans = new();
        private bool _isCreateSplitEnabled;
        private bool _disableSplitAddAndPrimarySubmitDisabled;
        private bool _isIdleActivitySplitsListVisible;
        private BreakReasonsModel _selectedBreakReason;
        private BreakQuestion _currentQuestion;
        private int _currentQuestionIndex;

        public event EventHandler IdleConfirmationCompletedHandler;
        public event EventHandler CurrentIdleSplitCompletedHandler;
        public ObservableCollection<BreakReasonsModel> WorkingTypeBreakReasonsCollection { get; set; }
        public ObservableCollection<BreakReasonsModel> NonWorkingTypeBreakReasonsCollection { get; set; }
        public ObservableCollection<BreakReasonsModel> AllBreakReasonsCollection { get; set; }
        public ObservableCollection<BreakReasonsModel> BreakReasonsCollection { get; set; }
        public ObservableCollection<BreakReasonsModel> SearchedBreakReasonsCollection { get; set; }
        public List<QuestionResponses> LocalBreakOptionResponseModel { get; set; } = new List<QuestionResponses>();
        public ObservableCollection<ComboTimeSpansModel> IdleSplitsTimeSpansComboList
        {
            get => _idleSplitsTimeSpansComboList;
            set
            {
                _idleSplitsTimeSpansComboList = value;
                OnPropertyChanged();
            }
        }
        public BreakReasonsModel SelectedBreakReason
        {
            get => _selectedBreakReason; set
            {
                _selectedBreakReason = value;
                OnPropertyChanged();
            }
        }
        public IdleTimeConfirmationViewModel(ILoggingManager loggingManager,
                                             IConfigManager configManager,
                                             IInMemoryDb inMemoryDb,
                                             IIdleTimeService idleTimeService,
                                             ITaskWrapper taskWrapper)
        {
            _loggingManager = loggingManager;
            _configManager = configManager;
            _idleTimeService = idleTimeService;
            _taskWrapper = taskWrapper;
            InMemoryDb = inMemoryDb;
            WorkingCommand = new RelayCommand(WorkingCommandHandler);
            NotWorkingCommand = new RelayCommand(NotWorkingCommandHandler);
            EnableIdleSplitScreenCommand = new RelayCommand(EnableIdleSplitScreenCommandHandler);
            DisableIdleSplitScreenCommand = new RelayCommand(DisableIdleSplitScreenCommandHandler);
            SubmitAwayTimeTimeCommand = new RelayCommand(SubmitAwayTimeCommandHandler);
            ResetSplitTimingsCommand = new RelayCommand(ResetSplitTimingsCommandHandler);
            SubmitSplittedIdleTimingsCommand = new RelayCommand(SubmitSplittedIdleTimingsCommandHandler);
            BreakReasonsCollection = new ObservableCollection<BreakReasonsModel>();
            InMemoryDb.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(InMemoryDb.TrackerConfigFromServer))
                {
                    LoadBreakReasons();
                    OnPropertyChanged(nameof(AbilityToSelectBreakReasons));
                }
                if (args.PropertyName == nameof(InMemoryDb.IdleConstructionActivityLogEntity))
                {
                    DisableWorkingTypeChangeOption = false;
                    IsWorkDescriptionVisible = false;
                    IsIdleSplitScreenEnabled = false;
                }
            };
            _idleTimeService.FullIdleTimerCompletedHandler += (_, args) =>
            {
                if (!InMemoryDb.TrackerConfigFromServer.CanMarkIdleAsWorking && InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true && InMemoryDb.TrackerConfigFromServer.BreakOptions?.Count > 0)
                {
                    IsUserClickedYes = false;
                    IsWorkDescriptionVisible = true;
                    DisableWorkingTypeChangeOption = true;
                    LoadBreakReasons();
                    BreakReasonsCollection = AllBreakReasonsCollection;
                    SearchedBreakReasonsCollection = BreakReasonsCollection;
                    OnPropertyChanged(nameof(AbilityToSelectBreakReasons));
                    OnPropertyChanged(nameof(SearchedBreakReasonsCollection));
                    IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
                    IdleConfirmationAsWorkingHandler?.Invoke(this, new IdleLogEventArgs(InMemoryDb.IdleConstructionIdleLogEntity));

                }
            };
            PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(BreakReasonsCollection))
                {

                    OnPropertyChanged(nameof(IsDescriptionOnlyVisible));
                    OnPropertyChanged(nameof(AbilityToSelectBreakReasons));
                    OnPropertyChanged(nameof(CanGoNext));

                }
            };
        }
        public RelayCommand WorkingCommand { get; set; }
        public RelayCommand NotWorkingCommand { get; set; }
        public RelayCommand EnableIdleSplitScreenCommand { get; set; }
        public RelayCommand DisableIdleSplitScreenCommand { get; set; }
        public RelayCommand SubmitAwayTimeTimeCommand { get; set; }
        public RelayCommand ResetSplitTimingsCommand { get; set; }
        public RelayCommand SubmitSplittedIdleTimingsCommand { get; set; }

        public IInMemoryDb InMemoryDb { get; }
        public Guid OthersBreakReasonId { get; set; }
        private ObservableCollection<BreakQuestion> _currentBreakQuestions = new();
        public bool IsDescriptionOnlyVisible => CurrentBreakQuestions == null || CurrentBreakQuestions.Count == 0;
        public bool IsLastQuestion => CurrentBreakQuestions != null && CurrentQuestionIndex == CurrentBreakQuestions.Count - 1;
        public bool IsFirstQuestion => CurrentQuestionIndex <= 0;

        
        public ObservableCollection<BreakQuestion> CurrentBreakQuestions
        {
            get => _currentBreakQuestions;
            set
            {
                if (_currentBreakQuestions != value)
                {
                    _currentBreakQuestions = value;

                    if (_currentBreakQuestions != null && _currentBreakQuestions.Count > 0)
                    {
                        CurrentQuestionIndex = 0;
                        CurrentQuestion = _currentBreakQuestions[0];
                    }
                    else
                    {
                        CurrentQuestion = null;
                    }

                    OnPropertyChanged(nameof(CurrentBreakQuestions));
                    OnPropertyChanged(nameof(IsDescriptionOnlyVisible));
                    OnPropertyChanged(nameof(IsLastQuestion));

                    if (_currentQuestion != null)
                        _currentQuestion.PropertyChanged += OnCurrentQuestionPropertyChanged;

                }
            }
        }
        private void OnCurrentQuestionPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BreakQuestion.UserAnswer) ||
                e.PropertyName == nameof(BreakQuestion.SelectedOption))
            {
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(IdleSubmit));
            }
        }

        public bool IdleSubmit =>
     CurrentBreakQuestions == null || CurrentBreakQuestions.Count == 0 || 
    (
        IsLastQuestion &&
        (
            !CurrentQuestion.Manadatory ||  // Not mandatory → allow
            (CurrentQuestion.Manadatory && (
                !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer) ||
                (CurrentQuestion.SelectedOption != null && !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption.Value))
            ))
        )
    );

        public BreakQuestion CurrentQuestion
        {
            get => _currentQuestion;
            set
            {
                _currentQuestion = value;
                OnPropertyChanged(nameof(CanGoNext));

                if (_currentQuestion != null)
                    _currentQuestion.PropertyChanged -= OnCurrentQuestionPropertyChanged;

                _currentQuestion = value;

                if (_currentQuestion != null)
                    _currentQuestion.PropertyChanged += OnCurrentQuestionPropertyChanged;

                OnPropertyChanged(nameof(CurrentQuestion));

                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(IdleSubmit));


            }
        }
       
        public int CurrentQuestionIndex
        {
            get => _currentQuestionIndex;
            set
            {
                if (_currentQuestionIndex != value)
                {
                    _currentQuestionIndex = value;

                    if (CurrentBreakQuestions != null &&
                        _currentQuestionIndex >= 0 &&
                        _currentQuestionIndex < CurrentBreakQuestions.Count)
                    {
                        CurrentQuestion = CurrentBreakQuestions[_currentQuestionIndex];
                    }
                    OnPropertyChanged(nameof(CurrentQuestionNumber));
                    OnPropertyChanged(nameof(CurrentQuestionIndex));
                    OnPropertyChanged(nameof(CurrentQuestion));
                    OnPropertyChanged(nameof(IsFirstQuestion));
                    OnPropertyChanged(nameof(IsLastQuestion));
                    OnPropertyChanged(nameof(CanGoNext));
                    OnPropertyChanged(nameof(IdleSubmit));
                }
            }
        }
        public int CurrentQuestionNumber
        {
            get => _currentQuestionIndex + 1;
            set
            {

                CurrentQuestionIndex = value - 1;
            }
        }
        public ICommand GoToPreviousCommand => new RelayCommand(GoToPrevious, () => !IsFirstQuestion);
        public ICommand GoToNextCommand => new RelayCommand(GoToNext, () => !IsLastQuestion);

        private void GoToPrevious()
        {
            CompleteWorkingValidationMessage = null;

            StoreCurrentAnswerToLocalModel();
            if (CurrentQuestionIndex > 0)
            {
                CurrentQuestionIndex--;
            }
        }

        private void GoToNext()
        {
            if (CurrentQuestion.Manadatory && string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
            {
                CompleteWorkingValidationMessage = "This Question is Mandatory";
                return;
            }

            if (CurrentQuestion.QuestionType && !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
            {
                var validation = ValidateBreakDescription(CurrentQuestion.UserAnswer);
                if (!validation.IsValid)
                {
                    CompleteWorkingValidationMessage = validation.Message;
                    _loggingManager.Info($"Returning without pausing due to invalid break description: {validation.Message}");
                    return;
                }
            }

            CompleteWorkingValidationMessage = null;

            StoreCurrentAnswerToLocalModel();
            if (CurrentBreakQuestions != null && CurrentQuestionIndex < CurrentBreakQuestions.Count - 1)
            {
                CurrentQuestionIndex++;
            }
        }
        public bool CanGoNext
        {
            get
            {
                if (CurrentQuestion == null)
                    return false;

                if (!CurrentQuestion.Manadatory)
                    return true;

                if (!string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                    return true;

                if (CurrentQuestion.SelectedOption != null)
                    return !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption.Value);

                return false;
            }
        }

        private void StoreCurrentAnswerToLocalModel()
        {
            if (CurrentQuestion == null)
                return;

            Guid questionId = CurrentQuestion.Id;

            string responseValue = !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption?.Value)
                ? CurrentQuestion.SelectedOption.Value
                : CurrentQuestion.UserAnswer;

            var existing = LocalBreakOptionResponseModel
                .FirstOrDefault(q => q.QuestionId == questionId);

            if (existing != null)
            {
                existing.QuestionResponse = responseValue;
            }
            else
            {
                LocalBreakOptionResponseModel.Add(new QuestionResponses
                {
                    QuestionId = questionId,
                    QuestionResponse = responseValue
                });
            }
        }
        public bool IsOtherOptionSelected
        {
            get => _isOtherOptionTextBoxVisible;
            set
            {
                _isOtherOptionTextBoxVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsIdleActivitySplitsListVisible
        {
            get => _isIdleActivitySplitsListVisible;
            set
            {
                _isIdleActivitySplitsListVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsWorkDescriptionVisible
        {
            get => _isWorkDescriptionVisible;
            set
            {
                _isWorkDescriptionVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsUserClickedYes
        {
            get => _isUserClickedYes;
            set
            {
                _isUserClickedYes = value;
                OnPropertyChanged();
            }
        }

        public bool IsCreateSplitEnabled
        {
            get => _isCreateSplitEnabled;
            set
            {
                _isCreateSplitEnabled = value;
                OnPropertyChanged();
                RefreshIdleSplitsUi();
            }
        }

        public bool DisableSplitAddAndPrimarySubmitDisabled
        {
            get => _disableSplitAddAndPrimarySubmitDisabled;
            set
            {
                _disableSplitAddAndPrimarySubmitDisabled = value;
                OnPropertyChanged();
                RefreshIdleSplitsUi();
            }
        }
        private bool _isValidationVisible;
        private ObservableCollection<ComboTimeSpansModel> _idleSplitsTimeSpansComboList;
        private string _editedIdleStart;
        private string _editedIdleEnd;
        private bool _disableWorkingTypeChangeOption = false;

        public bool IsValidationVisible
        {
            get => _isValidationVisible;
            set
            {
                _isValidationVisible = value;
                OnPropertyChanged();
            }
        }


        public string CompleteWorkingValidationMessage
        {
            get => _completeWorkingValidationMessage;
            set
            {
                _completeWorkingValidationMessage = value;
                IsValidationVisible = _completeWorkingValidationMessage != null && _completeWorkingValidationMessage.Length > 0;
                OnPropertyChanged();
            }
        }

        public string WorkDescription
        {
            get => _workDescription;
            set
            {
                _workDescription = value;
                OnPropertyChanged();
            }
        }
        public string EditedIdleStart
        {
            get => _editedIdleStart;
            set
            {
                _editedIdleStart = value;
                CheckAndSetEditedTimeSpan(value, "EditedIdleStart");
                OnPropertyChanged();
            }
        }

        private void CheckAndSetEditedTimeSpan(string value, string propartyName)
        {
            CompleteWorkingValidationMessage = "";

            TimeSpan? timespan = ConvertStringToTimespan(value);

            if (timespan != null)
            {
                IdleSplitComboTextChangeEventHandler?.Invoke(this, new ComboTextChangeEventArgs(propartyName, (TimeSpan)timespan));
            }
            else
            {
                CompleteWorkingValidationMessage = IsIdleSplitScreenEnabled ? propartyName == "EditedIdleStart" ? "Select valid start time" : "Select valid end time" : "";
            }
        }

        private TimeSpan? ConvertStringToTimespan(string value)
        {
            if (TimeSpan.TryParseExact(value, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan timeSpan))
            {
                return timeSpan;
            }
            return null;
        }

        public string EditedIdleEnd
        {
            get => _editedIdleEnd;
            set
            {
                _editedIdleEnd = value;
                CheckAndSetEditedTimeSpan(value, "EditedIdleEnd");
                OnPropertyChanged();
            }
        }
        public bool IsIdleSplitScreenEnabled
        {
            get => _isIdleSplitScreenEnabled;
            set
            {
                _isIdleSplitScreenEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool DisableWorkingTypeChangeOption
        {
            get => _disableWorkingTypeChangeOption;
            set
            {
                _disableWorkingTypeChangeOption = value;
                OnPropertyChanged();
            }
        }
        public List<ActivityLogAppEntity> IdleActivitySplitsList
        {
            get => _idleActivitySplitsList;
            set
            {
                _idleActivitySplitsList = value;
                OnPropertyChanged();
            }
        }
        public List<SplitedTimeSpans> SplitedTimeSpans
        {
            get => _splitedTimeSpans;
            set
            {
                _splitedTimeSpans = value;
                OnPropertyChanged();
            }
        }

        public bool SplitAddButtonEnabled => IsCreateSplitEnabled && !DisableSplitAddAndPrimarySubmitDisabled;
        public bool PrimarySubmitButtonEnabled => !IsCreateSplitEnabled && !DisableSplitAddAndPrimarySubmitDisabled;

        public event IdleLogEventHandler IdleConfirmationAsWorkingHandler;
        public event IdleSplitComboTextChangeEventHandler IdleSplitComboTextChangeEventHandler;

        public bool AbilityToSplitAwayTime =>
            InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSplitAwayTime;
        public bool AbilityToSplitIdleSessions => (IsUserClickedYes || DisableWorkingTypeChangeOption) && AbilityToSelectBreakReasons && !IsIdleSplitScreenEnabled && AbilityToSplitAwayTime;
        public bool AbilityToSelectBreakReasons => InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true
            && BreakReasonsCollection.Count > 1;

        public void LoadBreakReasons()
        {
            try
            {
                _loggingManager.Info("Enter into LoadBreakReasons - IdleTimeConfirmationViewModel");
                WorkingTypeBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>();
                NonWorkingTypeBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>();
                AllBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>();

                if (InMemoryDb.TrackerConfigFromServer is { BreakOptions: { Count: > 0 } })
                {
                    if (_configManager.RunningPlatformEnum is Core.Common.Enums.PlatformEnum.Mac or Core.Common.Enums.PlatformEnum.Windows)
                    {
                        BreakReasonsModel breakReasonsModel = new BreakReasonsModel
                        {
                            BreakReason = "Select Reason",
                            Description = null
                        };
                        WorkingTypeBreakReasonsCollection.Add(breakReasonsModel);
                        NonWorkingTypeBreakReasonsCollection.Add(breakReasonsModel);
                        AllBreakReasonsCollection.Add(breakReasonsModel);
                    }

                    foreach (var breakOption in InMemoryDb.TrackerConfigFromServer.BreakOptions)
                    {
                        if (!breakOption.IsHidden)
                        {
                            AllBreakReasonsCollection.Add(breakOption);
                        }
                        if (breakOption.IsWorking && !breakOption.IsHidden)
                        {
                            WorkingTypeBreakReasonsCollection.Add(breakOption);
                        }
                        else if (!breakOption.IsWorking && !breakOption.IsHidden)
                        {
                            NonWorkingTypeBreakReasonsCollection.Add(breakOption);
                        }
                        if (breakOption.BreakReason == "Others")
                        {
                            OthersBreakReasonId = breakOption.Id;
                        }
                    }
                }
                _loggingManager.Info($"Found {AllBreakReasonsCollection.Count - 1} Idle reasons; {WorkingTypeBreakReasonsCollection.Count -1} - Working, {NonWorkingTypeBreakReasonsCollection.Count - 1} - NonWorking");

                BreakReasonsCollection = IsIdleSplitScreenEnabled || !InMemoryDb.TrackerConfigFromServer.CanMarkIdleAsWorking ? AllBreakReasonsCollection : IsUserClickedYes ? WorkingTypeBreakReasonsCollection : NonWorkingTypeBreakReasonsCollection;
                _loggingManager.Info($"IsIdleSplitScreenEnabled => {IsIdleSplitScreenEnabled} , IsUserClickedYes => {IsUserClickedYes}");

                SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(BreakReasonsCollection);
                RefreshBreakReasonsUi();
            }
            catch(Exception ex)
            {
                _loggingManager.Error(ex, "LoadBreakReasons", "IdleTimeConfirmationViewModel");
            }
        }
        public void ResetSplitScreenProperties()
        {
            if (AbilityToSplitAwayTime)
            {
                IsIdleSplitScreenEnabled = false;
                IdleActivitySplitsList?.Clear();
                CompleteWorkingValidationMessage = "";
                ResetSplitTimingsCommandHandler();
            }
        }
        public void WorkingCommandHandler()
        {
            try
            {
                _loggingManager.Info("User entered that he was working during idle time");

                SelectedBreakReason = null;
                ResetSplitScreenProperties();

                IsUserClickedYes = true;
                BreakReasonsCollection = WorkingTypeBreakReasonsCollection;

                if (InMemoryDb.IdleConstructionIdleLogEntity != null)
                {
                    InMemoryDb.IdleConstructionIdleLogEntity.IsWorkingTimeUnderConstruction = true;
                }

                IsWorkDescriptionVisible = true;
                SearchedBreakReasonsCollection = BreakReasonsCollection;
                RefreshBreakReasonsUi();

                IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
                SetIdleActivitySplitsList(new List<ActivityLogAppEntity> { InMemoryDb.IdleConstructionIdleLogEntity });
                IdleConfirmationAsWorkingHandler?.Invoke(this,
                    new IdleLogEventArgs(InMemoryDb.IdleConstructionIdleLogEntity));
            }
            catch (Exception ex)
            {
                _loggingManager.Error("Error at WorkingCommandHandler", ex);
            }
        }

        public void NotWorkingCommandHandler()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Non working command", () =>
            {
                ResetSplitScreenProperties();
                IsUserClickedYes = false;
                if (InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true)
                {
                    SelectedBreakReason = null;
                    BreakReasonsCollection = NonWorkingTypeBreakReasonsCollection;
                    IsWorkDescriptionVisible = true;
                    _loggingManager.Info("User conformed that he was not working during idle time");
                    SearchedBreakReasonsCollection = BreakReasonsCollection;
                    RefreshBreakReasonsUi();

                    IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
                    SetIdleActivitySplitsList(new List<ActivityLogAppEntity> { InMemoryDb.IdleConstructionIdleLogEntity });
                    IdleConfirmationAsWorkingHandler?.Invoke(this, new IdleLogEventArgs(InMemoryDb.IdleConstructionIdleLogEntity));
                }
                else
                {
                    SubmitNotWorkingTimeCommandHandler();
                }

            });
        }

        public void EnableIdleSplitScreenCommandHandler()
        {
            _taskWrapper.ExecuteFunctionInNewThread("EnableIdleSplitScreenCommandHandler", () =>
            {
                BreakReasonsCollection = AllBreakReasonsCollection;
                SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(AllBreakReasonsCollection);
                IsIdleSplitScreenEnabled = true;
                ResetSplitTimingsCommandHandler();
                RefreshBreakReasonsUi();
            });
        }

        public void DisableIdleSplitScreenCommandHandler()
        {
            _taskWrapper.ExecuteFunctionInNewThread("DisableIdleSplitScreenCommandHandler", () =>
            {
                IsIdleSplitScreenEnabled = false;
            });
        }


        public void SubmitNotWorkingTimeCommandHandler()
        {
            // ReSharper disable once AsyncVoidLambda
            _taskWrapper.ExecuteFunctionInNewThread("SubmitNotWorkingTimeCommandHandler", async () =>
            {
                try
                {
                    if (AbilityToSelectBreakReasons && CurrentBreakQuestions.Count > 0)
                    {
                        SelectedBreakReason.Description = null;
                    }

                    if (CurrentBreakQuestions.Count == 0 && !CheckSubmitValidations())
                    {
                        _loggingManager.Info("CheckSubmitValidations failed");
                        return;
                    }
                    if (CurrentBreakQuestions.Count > 0 && CurrentQuestion != null)
                    {
                        if (CurrentQuestion.Manadatory && string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                        {
                            CompleteWorkingValidationMessage = "This Question is Mandatory";
                            _loggingManager.Info("Returning without pausing as the last question is mandatory and unanswered.");
                            return;
                        }
                        if (CurrentQuestion.QuestionType && !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                        {
                            var validation = ValidateBreakDescription(CurrentQuestion.UserAnswer);
                            if (!validation.IsValid)
                            {
                                CompleteWorkingValidationMessage = validation.Message;
                                _loggingManager.Info($"Returning without pausing due to invalid break description in last question: {validation.Message}");
                                return;
                            }
                        }

                        StoreCurrentAnswerToLocalModel();
                    }

                    if (CurrentBreakQuestions.Count == 0 && InMemoryDb.IdleConstructionIdleLogEntity != null)
                    {
                        InMemoryDb.IdleConstructionIdleLogEntity.UserComments = WorkDescription;
                    }
                    if (AbilityToSelectBreakReasons && CurrentBreakQuestions.Count > 0)
                    {
                        SelectedBreakReason.QuestionResponseList = LocalBreakOptionResponseModel;
                    }

                    if (InMemoryDb.IdleConstructionIdleLogEntity != null)
                    {
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakReason = SelectedBreakReason?.BreakReason;
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakReasonId = SelectedBreakReason?.Id;
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakQuestionResponses = SelectedBreakReason?.BreakQuestionResponses;
                    }

                    await _idleTimeService.UpdateIdleRecordAsWorkingOrNonWorking(false, "User Confirmed Not Working", null, SelectedBreakReason);

                    IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);

                    IsWorkDescriptionVisible = false;

                    CompleteWorkingValidationMessage = string.Empty;
                    LocalBreakOptionResponseModel = new List<QuestionResponses>();
                }
                catch (Exception exception)
                {
                    _loggingManager.Error(exception);
                }
            });
        }

        private bool CheckSubmitValidations()
        {
            if (AbilityToSelectBreakReasons && SelectedBreakReason?.BreakReason is null or "Select Reason")
            {
                CompleteWorkingValidationMessage = "Please select the reason";
                _loggingManager.Warn(CompleteWorkingValidationMessage);

                return false;
            }
            if (CurrentBreakQuestions.Count == 0 && (AbilityToSelectBreakReasons || IsUserClickedYes) && string.IsNullOrWhiteSpace(WorkDescription))
            {
                CompleteWorkingValidationMessage = "Work description cannot be empty";
                _loggingManager.Warn(CompleteWorkingValidationMessage);

                return false;
            }
            if (CurrentBreakQuestions.Count == 0 && (AbilityToSelectBreakReasons || IsUserClickedYes))
            {
                var validateResult = ValidateBreakDescription(WorkDescription);
                if (((AbilityToSelectBreakReasons || IsUserClickedYes) && !validateResult.IsValid)
                      || (AbilityToSelectBreakReasons && !IsUserClickedYes && !validateResult.IsValid))
                {
                    CompleteWorkingValidationMessage = validateResult.Message;
                    _loggingManager.Warn(CompleteWorkingValidationMessage);
                    return false;
                }
            }
            if (WorkDescription is { Length: > 100 })
            {
                CompleteWorkingValidationMessage = "Work description cannot be more than 100 characters";
                _loggingManager.Warn(CompleteWorkingValidationMessage);

                return false;
            }
            return true;
        }
        public static ValidationResult ValidateBreakDescription(string input)
        {
            int letterOrDigitCount = input.Count(char.IsLetterOrDigit);
            input = input?.Trim() ?? "";
            if (input.Length < 2)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    Message = "Description must contain at least two letters or digits"
                };

            }

            if (letterOrDigitCount < 2)
            {
                if (letterOrDigitCount == 1)
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Message = "special characters alone or with one letter/digit are not allowed"
                    };
                }

                return new ValidationResult
                {
                    IsValid = false,
                    Message = "special characters alone or with one letter/digit are not allowed"
                };
            }

            return new ValidationResult
            {
                IsValid = true,
                Message = string.Empty
            };
        }

        public void SubmitWorkingTimeCommandHandler()
        {
            _taskWrapper.ExecuteFunctionInNewThread("SubmitWorkingTimeCommandHandler", () =>
            {
                // ReSharper disable once AsyncVoidLambda
                Utilities.TryCatch("Submitting idle time as working time", async () =>
                {

                    if (AbilityToSelectBreakReasons && CurrentBreakQuestions.Count > 0)
                    {
                        SelectedBreakReason.Description = null;
                    }

                    if (CurrentBreakQuestions.Count == 0 && !CheckSubmitValidations())
                    {
                        _loggingManager.Info("CheckSubmitValidations failed");
                        return;
                    }
                    if (CurrentBreakQuestions.Count > 0 && CurrentQuestion != null)
                    {
                        if (CurrentQuestion.Manadatory && string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                        {
                            CompleteWorkingValidationMessage = "This Question is Mandatory";
                            _loggingManager.Info("Returning without pausing as the last question is mandatory and unanswered.");
                            return;
                        }

                        if (CurrentQuestion.QuestionType && !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                        {
                            var validation = ValidateBreakDescription(CurrentQuestion.UserAnswer);
                            if (!validation.IsValid)
                            {
                                CompleteWorkingValidationMessage = validation.Message;
                                _loggingManager.Info($"Returning without pausing due to invalid break description in last question: {validation.Message}");
                                return;
                            }
                        }

                        StoreCurrentAnswerToLocalModel();
                    }

                    if (CurrentBreakQuestions.Count == 0 && InMemoryDb.IdleConstructionIdleLogEntity != null)
                    {
                        InMemoryDb.IdleConstructionIdleLogEntity.UserComments = WorkDescription;
                        InMemoryDb.IdleConstructionIdleLogEntity.IsWorkingTimeUnderConstruction = true;
                    }
                    if (AbilityToSelectBreakReasons && CurrentBreakQuestions.Count > 0)
                    {
                        SelectedBreakReason.QuestionResponseList = LocalBreakOptionResponseModel;
                    }

                    if (InMemoryDb.IdleConstructionIdleLogEntity != null)
                    {
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakReason = SelectedBreakReason?.BreakReason;
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakReasonId = SelectedBreakReason?.Id;
                        InMemoryDb.IdleConstructionIdleLogEntity.BreakQuestionResponses = SelectedBreakReason?.BreakQuestionResponses;
                    }

                    await _idleTimeService.UpdateIdleRecordAsWorkingOrNonWorking(true, "User Confirmed Working", null, SelectedBreakReason).ConfigureAwait(false);

                    IsWorkDescriptionVisible = false;
                    CompleteWorkingValidationMessage = string.Empty;
                    WorkDescription = string.Empty;

                    IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
                    
                });
            });
        }

        public void ResetSplitTimingsCommandHandler()
        {
            SplitedTimeSpans = new List<SplitedTimeSpans>();
            IdleActivitySplitsList = new List<ActivityLogAppEntity>();
            IsIdleActivitySplitsListVisible = IdleActivitySplitsList is { Count: > 0 };
            IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
            SetIdleActivitySplitsList(new List<ActivityLogAppEntity> { InMemoryDb.IdleConstructionIdleLogEntity });
            IdleConfirmationAsWorkingHandler?.Invoke(this, new IdleLogEventArgs(InMemoryDb.IdleConstructionIdleLogEntity));
            RefreshIdleSplitsUi();
        }

        public void SubmitSplittedIdleTimingsCommandHandler()
        {
            if (IdleActivitySplitsList is { Count: > 0 })
            {
                if (IdleActivitySplitsList.Count == 1)
                {
                    var idleLogRecord = IdleActivitySplitsList[0];
                    if (string.IsNullOrEmpty(idleLogRecord.UserComments))
                    {
                        CompleteWorkingValidationMessage = "Please add description";
                        return;
                    }
                    if (idleLogRecord.BreakReasonId == null || idleLogRecord.BreakReasonId == Guid.Empty)
                    {
                        CompleteWorkingValidationMessage = "Please select valid reason";
                        return;
                    }
                }
                _idleTimeService.UpdateSplittedIdleRecordsAsWorkingOrNonWorking(IdleActivitySplitsList);
            }
            IsIdleSplitScreenEnabled = false;
            IsWorkDescriptionVisible = false;
            CompleteWorkingValidationMessage = string.Empty;
            WorkDescription = string.Empty;
            IdleConfirmationCompletedHandler?.Invoke(this, EventArgs.Empty);
        }
        public void SetSplitedActivities()
        {
            if (SplitedTimeSpans.Count == 0)
            {
                _loggingManager.Info($"SplitedTimeSpans.Count == 0. So return");

                return;
            }
            ActivityLogAppEntity actualIdleActivity = InMemoryDb.IdleConstructionIdleLogEntity;
            var currentLocalDate = new ApplicationDateTimeEntity(actualIdleActivity.ApplicationStartTime).RunningDateTime.ToLocalTime().Date;

            var idleActivitySplitsListTemp = new List<ActivityLogAppEntity>();
            SplitedTimeSpans.ForEach(x =>
            {
                ActivityLogAppEntity splitedActivity = actualIdleActivity.Clone();
                splitedActivity.ApplicationStartTime = ConvertLocalTimeSpanIntoUtcDateTime(x.StartTime, currentLocalDate);
                splitedActivity.ApplicationEndTime = ConvertLocalTimeSpanIntoUtcDateTime(x.EndTime, currentLocalDate);
                splitedActivity.ConvertedFromIdle = x.BreakReasonId == Guid.Empty ? x.IsWorking : actualIdleActivity.ConvertedFromIdle;
                splitedActivity.UserComments = x.Description;
                splitedActivity.BreakReason = x.BreakReasonName;
                splitedActivity.BreakReasonId = x.BreakReasonId == Guid.Empty ? null : x.BreakReasonId;
                splitedActivity.Id = Guid.NewGuid();
                splitedActivity.IsSplittedRecord = true;

                idleActivitySplitsListTemp.Add(splitedActivity);
                _loggingManager.Info($"splitedActivity = > {splitedActivity}");

            });

            if (idleActivitySplitsListTemp is { Count: > 0 } && idleActivitySplitsListTemp.FindIndex(x => x.Id == actualIdleActivity.Id) == -1)
            {
                _loggingManager.Info($"1st Splitted Idle record Id changes from {idleActivitySplitsListTemp[0].Id} to {actualIdleActivity.Id}");
                idleActivitySplitsListTemp[0].Id = actualIdleActivity.Id;
            }
            SetIdleActivitySplitsList(idleActivitySplitsListTemp);
            DisableSplitAddAndPrimarySubmitDisabled = true;
            RefreshIdleSplitsUi();
            CurrentIdleSplitCompletedHandler?.Invoke(this, EventArgs.Empty);
        }

        private void SetIdleActivitySplitsList(List<ActivityLogAppEntity> idleActivitySplitsListTemp)
        {
            if (AbilityToSplitAwayTime)
            {
                IdleActivitySplitsList ??= new List<ActivityLogAppEntity>();
                IdleActivitySplitsList.Clear();
                IdleActivitySplitsList = idleActivitySplitsListTemp.OrderBy(x => x.ApplicationEndTime).ThenBy(x => x.ApplicationStartTime).ToList();
                IsIdleActivitySplitsListVisible = IdleActivitySplitsList is { Count: > 0 };
            }
        }

        private DateTime ConvertLocalTimeSpanIntoUtcDateTime(TimeSpan localTimeSpan, DateTime currentLocalDate)
        {
            var localDateTimeWithTimeSpan = currentLocalDate.Add(localTimeSpan);
            return localDateTimeWithTimeSpan.ToUniversalTime();
        }


        public void SubmitAwayTimeCommandHandler()
        {
            if (!InMemoryDb.TrackerConfigFromServer.CanMarkIdleAsWorking && InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectIdleReasons == true && InMemoryDb.TrackerConfigFromServer.BreakOptions?.Count > 0 && SelectedBreakReason != null)
            {
                IsUserClickedYes = SelectedBreakReason.IsWorking;
            }

            if (IsUserClickedYes)
            {
                SubmitWorkingTimeCommandHandler();
            }
            else
            {
                SubmitNotWorkingTimeCommandHandler();
            }
        }
        public void RefreshBreakReasonsUi()
        {
            OnPropertyChanged(nameof(WorkingTypeBreakReasonsCollection));
            OnPropertyChanged(nameof(NonWorkingTypeBreakReasonsCollection));
            OnPropertyChanged(nameof(AllBreakReasonsCollection));
            OnPropertyChanged(nameof(SearchedBreakReasonsCollection));
            OnPropertyChanged(nameof(BreakReasonsCollection));
            OnPropertyChanged(nameof(AbilityToSplitIdleSessions));
        }
        public void RefreshIdleSplitsUi()
        {
            OnPropertyChanged(nameof(SplitedTimeSpans));
            OnPropertyChanged(nameof(IdleActivitySplitsList));
            OnPropertyChanged(nameof(IsIdleActivitySplitsListVisible));
            OnPropertyChanged(nameof(IsCreateSplitEnabled));
            OnPropertyChanged(nameof(SplitAddButtonEnabled));
            OnPropertyChanged(nameof(PrimarySubmitButtonEnabled));
            OnPropertyChanged(nameof(DisableSplitAddAndPrimarySubmitDisabled));
            OnPropertyChanged(nameof(AbilityToSplitIdleSessions));
        }

        private TimeSpan RemoveExesMilliSecInTimeSpan(TimeSpan timespan)
        {
            return new TimeSpan(timespan.Hours, timespan.Minutes, timespan.Seconds);
        }
        public void SplitWithSelectedTimings(IdleSplitInputModel idleSplitInputModel)
        {
            _loggingManager.Info($"idleSplitInputModel => {idleSplitInputModel}");
            CompleteWorkingValidationMessage = string.Empty;

            if (!CheckSubmitValidations())
            {
                _loggingManager.Info("CheckSubmitValidations failed");
                return;
            }

            SplitedTimeSpans ??= new List<SplitedTimeSpans>();

            TimeSpan idleStartTime = idleSplitInputModel.IdleStartTime;
            TimeSpan actualIdleStartTime = idleSplitInputModel.ActualIdleStartTime;
            TimeSpan idleEndTime = idleSplitInputModel.IdleEndTime;
            TimeSpan actualIdleEndTime = idleSplitInputModel.ActualIdleEndTime;

            TimeSpan idleStartTimeWoMs = RemoveExesMilliSecInTimeSpan(idleStartTime);
            TimeSpan actualIdleStartTimeWoMs = RemoveExesMilliSecInTimeSpan(actualIdleStartTime);
            TimeSpan idleEndTimeWoMs = RemoveExesMilliSecInTimeSpan(idleEndTime);
            TimeSpan actualIdleEndTimeWoMs = RemoveExesMilliSecInTimeSpan(actualIdleEndTime);

            if (idleStartTimeWoMs > idleEndTimeWoMs)
            {
                CompleteWorkingValidationMessage = "Selected end time must be greater than start time";
                return;
            }

            if (actualIdleStartTimeWoMs > idleStartTimeWoMs || actualIdleEndTimeWoMs < idleStartTimeWoMs)
            {
                CompleteWorkingValidationMessage = "Selected start time must be in away period";
                return;
            }

            if (actualIdleStartTimeWoMs > idleEndTimeWoMs || actualIdleEndTimeWoMs < idleEndTimeWoMs)
            {
                CompleteWorkingValidationMessage = "Selected end time must be in away period";
                return;
            }
            if ((idleEndTimeWoMs - idleStartTimeWoMs).TotalMinutes < 1)
            {
                CompleteWorkingValidationMessage = "Selected period duration should not be less than 1 minute";
                return;
            }

            int selctedSplitIndex = SplitedTimeSpans.FindIndex(x => RemoveExesMilliSecInTimeSpan(x.StartTime) == actualIdleStartTimeWoMs && RemoveExesMilliSecInTimeSpan(x.EndTime) == actualIdleEndTimeWoMs);
            if (selctedSplitIndex > -1)
            {
                SplitedTimeSpans.RemoveAt(selctedSplitIndex);
            }


            if (idleStartTimeWoMs > actualIdleStartTimeWoMs && idleEndTimeWoMs == actualIdleEndTimeWoMs)
            {
                _loggingManager.Info($"IdleStartTime > ActualIdleStartTime && IdleEndTime == ActualIdleEndTime => true");
                SplitedTimeSpans split1 = new SplitedTimeSpans()
                {
                    StartTime = actualIdleStartTime,
                    EndTime = idleStartTime
                };
                SplitedTimeSpans split2 = new SplitedTimeSpans()
                {
                    StartTime = idleStartTime,
                    Description = WorkDescription,
                    BreakReasonId = SelectedBreakReason.Id,
                    BreakReasonName = SelectedBreakReason.BreakReason,
                    IsWorking = SelectedBreakReason.IsWorking,
                    EndTime = actualIdleEndTime
                };

                SplitedTimeSpans.Add(split1);
                SplitedTimeSpans.Add(split2);
            }
            else if (idleEndTimeWoMs < actualIdleEndTimeWoMs && idleStartTimeWoMs == actualIdleStartTimeWoMs)
            {
                _loggingManager.Info($"IdleEndTime < ActualIdleEndTime && IdleStartTime == ActualIdleStartTime => true");
                SplitedTimeSpans split1 = new SplitedTimeSpans()
                {
                    StartTime = actualIdleStartTime,
                    Description = WorkDescription,
                    BreakReasonId = SelectedBreakReason.Id,
                    BreakReasonName = SelectedBreakReason.BreakReason,
                    IsWorking = SelectedBreakReason.IsWorking,
                    EndTime = idleEndTime
                };
                SplitedTimeSpans split2 = new SplitedTimeSpans()
                {
                    StartTime = idleEndTime,
                    EndTime = actualIdleEndTime
                };

                SplitedTimeSpans.Add(split1);
                SplitedTimeSpans.Add(split2);
            }
            else if (idleEndTimeWoMs < actualIdleEndTimeWoMs && idleStartTimeWoMs > actualIdleStartTimeWoMs)
            {
                _loggingManager.Info($"IdleEndTime < ActualIdleEndTime && IdleStartTime > ActualIdleStartTime => true");
                SplitedTimeSpans split1 = new SplitedTimeSpans()
                {
                    StartTime = actualIdleStartTime,
                    EndTime = idleStartTime
                };
                SplitedTimeSpans split2 = new SplitedTimeSpans()
                {
                    StartTime = idleStartTime,
                    EndTime = idleEndTime,
                    Description = WorkDescription,
                    BreakReasonId = SelectedBreakReason.Id,
                    BreakReasonName = SelectedBreakReason.BreakReason,
                    IsWorking = SelectedBreakReason.IsWorking
                };
                SplitedTimeSpans split3 = new SplitedTimeSpans()
                {
                    StartTime = idleEndTime,
                    EndTime = actualIdleEndTime
                };

                SplitedTimeSpans.Add(split1);
                SplitedTimeSpans.Add(split2);
                SplitedTimeSpans.Add(split3);
            }
            else if (idleEndTimeWoMs == actualIdleEndTimeWoMs && idleStartTimeWoMs == actualIdleStartTimeWoMs)
            {
                _loggingManager.Info("Not found any changes in Idle split timings");
                SplitedTimeSpans.Add(new SplitedTimeSpans()
                {
                    StartTime = idleStartTime,
                    EndTime = idleEndTime,
                    Description = WorkDescription,
                    BreakReasonId = SelectedBreakReason.Id,
                    BreakReasonName = SelectedBreakReason.BreakReason,
                    IsWorking = SelectedBreakReason.IsWorking
                });
            }
            else
            {
                CompleteWorkingValidationMessage = "Something went wrong in splitting";
            }

            SetSplitedActivities();
        }

        public void SetFromAndToTimesComboItems(TimeSpan actualIdleStartTime, TimeSpan actualIdleEndTime)
        {
            _taskWrapper.ExecuteFunctionInUiThread("SetFromTimesComboItems", () =>
            {
                IdleSplitsTimeSpansComboList ??= new ObservableCollection<ComboTimeSpansModel>();
                IdleSplitsTimeSpansComboList.Clear();
                List<ComboTimeSpansModel> timeSpans = GenerateTimeSpans(actualIdleStartTime, actualIdleEndTime);
                IdleSplitsTimeSpansComboList = new ObservableCollection<ComboTimeSpansModel>(timeSpans);
            });
        }

        public static List<ComboTimeSpansModel> GenerateTimeSpans(TimeSpan start, TimeSpan end)
        {
            List<ComboTimeSpansModel> timeSpans = new List<ComboTimeSpansModel>();
            if (start > end)
            {
                timeSpans.Add(new ComboTimeSpansModel()
                {
                    Timespan = start,
                    TimespanDisplayValue = start.ToString(@"hh\:mm", CultureInfo.InvariantCulture)
                });
                return timeSpans;
            }

            TimeSpan interval = (end - start).Duration();
            TimeSpan tempTimeSpan;
            if (interval.TotalHours > 1)
            {
                int minutes = start.Minutes;

                int nextMultiple = ((minutes / 5) + 1) * 5;

                tempTimeSpan = new TimeSpan(start.Hours, nextMultiple, 0);
                while (tempTimeSpan <= end)
                {
                    timeSpans.Add(new ComboTimeSpansModel()
                    {
                        Timespan = tempTimeSpan,
                        TimespanDisplayValue = tempTimeSpan.ToString(@"hh\:mm", CultureInfo.InvariantCulture)
                    });
                    tempTimeSpan = tempTimeSpan.Add(TimeSpan.FromMinutes(5));
                }
            }
            else
            {
                tempTimeSpan = start;
                while (tempTimeSpan <= end)
                {
                    timeSpans.Add(new ComboTimeSpansModel()
                    {
                        Timespan = tempTimeSpan,
                        TimespanDisplayValue = tempTimeSpan.ToString(@"hh\:mm", CultureInfo.InvariantCulture)
                    });
                    tempTimeSpan = tempTimeSpan.Add(TimeSpan.FromMinutes(1));
                }
            }
            return timeSpans;
        }

        public void ApplySearchForBreakOptions(string searchText)
        {
            try
            {
                _loggingManager.Info("Enter into ApplySearchForBreakOptions - IdleTimeConfirmationViewModel");
                searchText = searchText?.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(searchText))
                {
                    SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(BreakReasonsCollection);
                }
                else
                {
                    var filteredResults = BreakReasonsCollection
                        .Where(breakReason =>
                            breakReason.BreakReason != null &&
                            breakReason.BreakReason.Trim().ToLower().StartsWith(searchText.ToLower()))
                        .ToList();

                    SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(filteredResults);
                }
                _loggingManager.Info($"Found {SearchedBreakReasonsCollection.Count} Idle reasons after ApplySearchForBreakOptions");
                _loggingManager.Info($"IsIdleSplitScreenEnabled => {IsIdleSplitScreenEnabled} , IsUserClickedYes => {IsUserClickedYes}");
                OnPropertyChanged(nameof(SearchedBreakReasonsCollection));
            }
            catch (Exception ex)
            {
                _loggingManager.Error(ex, "ApplySearchForBreakOptions", "IdleTimeConfirmationViewModel");
            }
        }

        //public bool ValidateTimeSpanFormat(string input)
        //{
        //    string pattern = @"^(?:[01]\d|2[0-3]):[0-5]\d$";

        //    return System.Text.RegularExpressions.Regex.IsMatch(input, pattern);
        //}
    }
}
```

## FILE: TimeChamp.Tracker.Core\ViewComponent\ViewModels\TrackingRepresentationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.ActivityComponent.Models;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.ConfigManager;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using TimeChamp.Tracker.Core.ConfigComponent.Models;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Common;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;

namespace TimeChamp.Tracker.Core.ViewComponent.ViewModels
{
    public class TrackingRepresentationViewModel : ViewModelBase, ITrackingRepresentationViewModel
    {
        private readonly IApplicationDateTimeService _applicationDateTimeService;
        private readonly ITaskWrapper _taskWrapper;
        private readonly IDayActivitySummaryService _dayActivitySummaryService;
        private readonly ILoggingManager _loggingManager;
        private readonly IConfigManager _configManager;


        public event EventHandler LoadMyActivitiesEventHandler;
        public event EventHandler LoadTimeSummaryEventHandler;
        public event EventHandler LoadEventsEventHandler;
        public event EventHandler LoadSettingsEventHandler;
        public event EventHandler LoadAppSummaryEventHandler;
        public event EventHandler SwitchToHomeViewEventHandler;
        public event EventHandler BreakOptionsEnableHandler;
        public event EventHandler BreakOptionsResetHandler;



        private bool _areResumeOptionsVisible;
        private bool _areBreakOptionsVisible;
        private bool _isOtherOptionTextBoxVisible;
        private bool _isSettingsVisible;
        private bool _areMoreOptionsVisible;
        private bool _isMyActivityVisible;
        private bool _isTimerVisible;
        private bool _isSummaryVisible;
        private bool _isAppSummaryDetailsVisible;
        private bool _resumeAfterAPeriodCommand15MinsActive;
        private bool _resumeAfterAPeriodCommand30MinsActive;
        private bool _resumeAfterAPeriodCommandActive;
        private bool _finishCommandActive;
        private bool _isBreakOutEnabled;
        private bool _isBreakInEnabled;
        private bool _isFinishEnabled;
        private bool _isStartEnabled;
        private bool _isRollBackPunchCardEnabled;
        private bool _isThereAnActiveShiftNow;
        private bool _isEventsVisible;
        private string _breakOptionValidationMessage;
        private ObservableCollection<BreakQuestion> _currentBreakQuestions = new();
        private bool _areQuestionsVisible = new();
        private bool _showDescriptionBox = new();
        private int _currentQuestionIndex;
        private QuestionOption _selectedOption;
        private string _userAnswer;

        public bool IsFirstQuestion => CurrentQuestionIndex == 0;
        public ObservableCollection<BreakReasonsModel> BreakReasonsCollection { get; set; }
        public ObservableCollection<BreakReasonsModel> SearchedBreakReasonsCollection { get; set; }
        public BreakReasonsModel BreakReasonModel { get; set; } = new BreakReasonsModel();
        public List<QuestionResponses> LocalBreakOptionResponseModel { get; set; } = new List<QuestionResponses>();


        public TrackingRepresentationViewModel(IInMemoryDb inMemoryDb,
                                               IApplicationDateTimeService applicationDateTimeService,
                                               ITaskWrapper taskWrapper,
                                               IDayActivitySummaryService dayActivitySummaryService,
                                               ILoggingManager loggingManager,
                                               IConfigManager configManager)
        {
            InMemoryDb = inMemoryDb;
            _applicationDateTimeService = applicationDateTimeService;
            _taskWrapper = taskWrapper;
            _dayActivitySummaryService = dayActivitySummaryService;
            _loggingManager = loggingManager;
            _configManager = configManager;

            StartCommand = new RelayCommand(StartCommandHandler);
            FinishCommand = new RelayCommand(FinishCommandHandler);
            BreakInCommand = new RelayCommand(BreakInCommandHandler);
            BreakOutCommand = new RelayCommand(BreakOutCommandHandler);
            PauseCommand = new RelayCommand(PauseHandler);
            ShowBreakOptionsCommand = new RelayCommand(ShowBreakOptionsCommandHandler);
            ResumeCommand = new RelayCommand(ResumeCommandHandler);
            TakeBreakCommand = new RelayCommand(TakeBreakCommandHandler);
            BreakReasonSelectionCommand = new RelayCommand(BreakReasonSelectCommandHandler);
            ResumeAfterAPeriodCommand = new StringRelayCommand(pauseDuration => ResumeTimeChampAPeriodCommandHandler(Convert.ToInt32(pauseDuration)), _ => true);
            IsTimerVisible = true;

            InMemoryDb.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(InMemoryDb.TrackerConfigFromServer))
                {
                    if (InMemoryDb.TrackerConfigFromServer.UserContext != null && IsUserCanViewTrackingDataValue != InMemoryDb.TrackerConfigFromServer.UserContext.IsUserCanViewTrackingData)
                    {
                        IsUserCanViewTrackingDataValue =
                            InMemoryDb.TrackerConfigFromServer.UserContext.IsUserCanViewTrackingData;
                        if (!IsUserCanViewTrackingDataValue)
                        {
                            SwitchToHomeViewEventHandler?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    LoadBreakReasons();
                    OnPropertyChanged(nameof(ViewLevel1ActivityData));
                    OnPropertyChanged(nameof(CanGoNext));
                }
                RefreshUiVisibilities();
            };
        }

        public ObservableCollection<BreakQuestion> CurrentBreakQuestions
        {
            get => _currentBreakQuestions;
            set
            {
                if (_currentBreakQuestions != value)
                {
                    _currentBreakQuestions = value;
                    OnPropertyChanged(nameof(CanGoNext));
                    OnPropertyChanged(nameof(CurrentQuestion));
                    OnPropertyChanged(nameof(IsFirstQuestion));
                    OnPropertyChanged(nameof(IsLastQuestion));
                    OnPropertyChanged(nameof(CurrentBreakQuestions));
                    OnPropertyChanged(nameof(CanSubmit));

                }

            }
        }


        public string UserAnswer
        {
            get => _userAnswer;
            set
            {
                _userAnswer = value;
                OnPropertyChanged(nameof(UserAnswer));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }

        public QuestionOption SelectedOption
        {
            get => _selectedOption;
            set
            {
                _selectedOption = value;
                OnPropertyChanged(nameof(SelectedOption));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }
        public bool CanGoNext
        {
            get
            {
                if (CurrentQuestion == null)
                    return false;

                if (!CurrentQuestion.Manadatory)
                    return true;
                if (CurrentQuestion.Options != null && CurrentQuestion.Options.Any())
                {
                    return CurrentQuestion.SelectedOption != null &&
                           !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption.Value);
                }

                return !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer);
            }
        }


        public bool AreQuestionsVisible
        {
            get => _areQuestionsVisible;
            set
            {
                if (_areQuestionsVisible != value)
                {
                    _areQuestionsVisible = value;
                    OnPropertyChanged(nameof(AreQuestionsVisible));

                }
            }
        }
        public bool ShowDescriptionBox
        {
            get => _showDescriptionBox;
            set
            {
                if (_showDescriptionBox != value)
                {
                    _showDescriptionBox = value;
                    OnPropertyChanged(nameof(ShowDescriptionBox));

                }
            }
        }


        public bool IsLastQuestion => CurrentBreakQuestions != null && CurrentQuestionIndex == CurrentBreakQuestions.Count - 1;

        private BreakQuestion _currentQuestion;
        public BreakQuestion CurrentQuestion
        {
            get => _currentQuestion;
            set
            {
                if (_currentQuestion != null)
                    _currentQuestion.PropertyChanged -= OnCurrentQuestionPropertyChanged;

                _currentQuestion = value;
                OnPropertyChanged(nameof(CurrentQuestion));

                if (_currentQuestion != null)
                    _currentQuestion.PropertyChanged += OnCurrentQuestionPropertyChanged;

                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(IsLastQuestion));
                OnPropertyChanged(nameof(CanSubmit));

            }
        }

        private void OnCurrentQuestionPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BreakQuestion.UserAnswer) ||
                e.PropertyName == nameof(BreakQuestion.SelectedOption))
            {
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(IsLastQuestion));
                OnPropertyChanged(nameof(CanSubmit));
            }
        }

        public int CurrentQuestionIndex
        {
            get => _currentQuestionIndex;
            set
            {
                _currentQuestionIndex = value;
                OnPropertyChanged(nameof(CurrentQuestionNumber));
                OnPropertyChanged(nameof(CurrentQuestionIndex));
                OnPropertyChanged(nameof(CurrentQuestion));
                OnPropertyChanged(nameof(IsFirstQuestion));
                OnPropertyChanged(nameof(IsLastQuestion));
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(CanSubmit));

                CurrentQuestion = CurrentBreakQuestions?.ElementAtOrDefault(_currentQuestionIndex);
            }
        }

        public int CurrentQuestionNumber
        {
            get => _currentQuestionIndex + 1;
            set
            {

                CurrentQuestionIndex = value - 1;
            }
        }
        public bool CanSubmit =>
    CurrentBreakQuestions == null || CurrentBreakQuestions.Count == 0 || CurrentQuestion == null ||
    (
        IsLastQuestion &&
        (
            !CurrentQuestion.Manadatory ||
            (CurrentQuestion.Manadatory && (
                !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer) ||
                (CurrentQuestion.SelectedOption != null && !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption.Value))
            ))
        )
    );


        public ICommand NextQuestionCommand => new RelayCommand(ExecuteNextQuestion, () => CanGoNext);
        public ICommand PreviousQuestionCommand => new RelayCommand(ExecutePreviousQuestion, () => CurrentQuestionIndex > 0);

        private void ExecuteNextQuestion()
        {
            if (CurrentQuestion.Manadatory && string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
            {
                BreakOptionValidationMessage = "This Question is Mandatory";
                return;
            }

            if (CurrentQuestion.QuestionType && !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
            {
                var validation = ValidateBreakDescription(CurrentQuestion.UserAnswer);
                if (!validation.IsValid)
                {
                    BreakOptionValidationMessage = validation.Message;
                    _loggingManager.Info($"Returning without pausing due to invalid break description: {validation.Message}");
                    return;
                }
            }

            BreakOptionValidationMessage = null;

            StoreCurrentAnswerToLocalModel();
            if (CurrentQuestionIndex < CurrentBreakQuestions.Count - 1)
                CurrentQuestionIndex++;
        }

        private void ExecutePreviousQuestion()
        {
            BreakOptionValidationMessage = null;
            StoreCurrentAnswerToLocalModel();
            if (CurrentQuestionIndex > 0)
                CurrentQuestionIndex--;
        }

        public void LoadBreakReasons()
        {
            try
            {
                _loggingManager.Info("Enter into LoadBreakReasons - TrackingRepresentationViewModel");
                BreakReasonsCollection = new ObservableCollection<BreakReasonsModel>();

                if (InMemoryDb.TrackerConfigFromServer != null
                    && InMemoryDb.TrackerConfigFromServer.BreakOptions != null
                    && InMemoryDb.TrackerConfigFromServer.BreakOptions.Count > 0)
                {
                    if (_configManager.RunningPlatformEnum == Core.Common.Enums.PlatformEnum.Mac || _configManager.RunningPlatformEnum == Core.Common.Enums.PlatformEnum.Windows)
                    {
                        BreakReasonsModel breakReasonsModel = new BreakReasonsModel();
                        breakReasonsModel.BreakReason = "Select Reason";
                        breakReasonsModel.Description = null;
                        BreakReasonsCollection.Add(breakReasonsModel);
                    }
                    foreach (var breakOption in InMemoryDb.TrackerConfigFromServer.BreakOptions)
                    {
                        if (!breakOption.IsHidden)
                        {
                            BreakReasonsCollection.Add(breakOption);
                        }
                        if (breakOption.BreakReason == "Others")
                        {
                            OthersBreakReasonId = breakOption.Id;
                        }
                    }
                }
                _loggingManager.Info($"Found {BreakReasonsCollection.Count} breakreasons in LoadBreakReasons()");
                SearchedBreakReasonsCollection = BreakReasonsCollection;
                OnPropertyChanged(nameof(SearchedBreakReasonsCollection));
            }
            catch(Exception ex)
            {
                _loggingManager.Error(ex, "LoadBreakReasons", "TrackingRepresentationViewModel");
            }
        }


        public void OnBreakOptionsSelectionChanged(BreakReasonsModel selectedReason)
        {
            if (selectedReason != null && !string.IsNullOrWhiteSpace(selectedReason.QuestionJson))
            {
                try
                {
                    var questions = JsonConvert.DeserializeObject<List<BreakQuestion>>(selectedReason.QuestionJson);
                    CurrentBreakQuestions = new ObservableCollection<BreakQuestion>(questions);
                }
                catch (Exception ex)
                {
                    CurrentBreakQuestions = new ObservableCollection<BreakQuestion>();
                    // Log ex.Message if needed
                }
            }
            else
            {
                CurrentBreakQuestions = new ObservableCollection<BreakQuestion>();
            }

            OnPropertyChanged(nameof(CurrentBreakQuestions));
            OnPropertyChanged(nameof(AreQuestionsVisible));
            OnPropertyChanged(nameof(ShowDescriptionBox));
        }

        private void StoreCurrentAnswerToLocalModel()
        {
            if (CurrentQuestion == null)
                return;

            Guid questionId = CurrentQuestion.Id;

            string responseValue = !string.IsNullOrWhiteSpace(CurrentQuestion.SelectedOption?.Value)
                ? CurrentQuestion.SelectedOption.Value
                : CurrentQuestion.UserAnswer;

            var existing = LocalBreakOptionResponseModel
                .FirstOrDefault(q => q.QuestionId == questionId);

            if (existing != null)
            {
                existing.QuestionResponse = responseValue;
            }
            else
            {
                LocalBreakOptionResponseModel.Add(new QuestionResponses
                {
                    QuestionId = questionId,
                    QuestionResponse = responseValue
                });
            }
        }


        public void ApplySearchForBreakOptions(string searchText)
        {
            try
            {
                _loggingManager.Info("Enter into ApplySearchForBreakOptions - TrackingRepresentationViewModel");
                searchText = searchText?.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(searchText))
                {
                    SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(BreakReasonsCollection);
                }
                else
                {
                    var filteredResults = BreakReasonsCollection
                        .Where(breakReason =>
                            breakReason.BreakReason != null &&
                            breakReason.BreakReason.Trim().ToLower().StartsWith(searchText.ToLower()))
                        .ToList();

                    SearchedBreakReasonsCollection = new ObservableCollection<BreakReasonsModel>(filteredResults);
                }
                if (SearchedBreakReasonsCollection.Count == 0)
                    BreakOptionValidationMessage = "No matching break options available";
                else
                {
                    BreakOptionValidationMessage = null;
                }
                _loggingManager.Info($"Found {SearchedBreakReasonsCollection.Count} breakreasons after ApplySearchForBreakOptions");
                OnPropertyChanged(nameof(SearchedBreakReasonsCollection));
            }
            catch (Exception ex)
            {
                _loggingManager.Error(ex, "ApplySearchForBreakOptions", "TrackingRepresentationViewModel");
            }
        }

        public void StartCommandHandler()
        {
            ClearResumeActivesVisibility();
            _dayActivitySummaryService.StartAsync(_applicationDateTimeService.GetCurrentUtcDateTime(), "User Pressed Started Button");
            InMemoryDb.IsFromPersonalMode = true;
            InMemoryDb.UncheckToggle = false;
        }

        public void TakeBreakCommandHandler()
        {
            Utilities.TryCatch("Take Break Handler", () =>
            {
                if (ResumeAfterAPeriodCommandActive)
                {
                    return;
                }

                ClearResumeActivesVisibility();

                ResumeAfterAPeriodCommandActive = true;
                IsBreakInEnabled = false;
                IsBreakOutEnabled = true;
                InMemoryDb.IsFromPersonalMode = InMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning;
                _loggingManager.Info("Set ResumeAfterAPeriodCommandActive as true inside TakeBreakCommandHandler");
                if (InMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning)
                {
                    BreakReasonsModel PersonalModeReason = InMemoryDb.TrackerConfigFromServer.BreakOptions.FirstOrDefault(x => x.BreakReason.ToLower() == "personal mode");
                    if (InMemoryDb.TrackerConfigFromServer.BreakOptions != null && PersonalModeReason != null)
                    {
                        ApplicationDateTimeEntity applicationApplicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();
                        _dayActivitySummaryService.PauseAsync(new PauseCommandEventArgs(applicationApplicationDateTimeEntity, null, PersonalModeReason), AppConstants.PersonalModeSwitchingEvent);
                    }
                }
                else
                {
                    _dayActivitySummaryService.PauseAsync();
                }
            });
        }

        private void ClearResumeActivesVisibility()
        {
            ResumeAfterAPeriodCommand30MinsActive = false;
            ResumeAfterAPeriodCommand15MinsActive = false;
            ResumeAfterAPeriodCommandActive = false;
            FinishCommandActive = false;
        }

        public IInMemoryDb InMemoryDb { get; }
        public RelayCommand StartCommand { get; }
        public RelayCommand FinishCommand { get; }
        public RelayCommand BreakInCommand { get; }
        public RelayCommand BreakOutCommand { get; }

        public RelayCommand PauseCommand { get; }
        public RelayCommand ShowBreakOptionsCommand { get; }
        public RelayCommand ResumeCommand { get; }
        public RelayCommand TakeBreakCommand { get; }
        public RelayCommand BreakReasonSelectionCommand { get; }
        public StringRelayCommand ResumeAfterAPeriodCommand { get; set; }
        public StringRelayCommand BreakReasonSelectedCommand { get; set; }
        public bool IsUserCanViewTrackingDataValue { get; set; }

        public BreakReasonsModel SelecetdBreakReason { get; set; }
        public Guid OthersBreakReasonId { get; set; }

        public string BreakOptionValidationMessage
        {
            get => _breakOptionValidationMessage;
            set
            {
                _breakOptionValidationMessage = value;
                OnPropertyChanged();
            }
        }
        public string UserTypedReason { get; set; }

        public bool ViewLevel1ActivityData => InMemoryDb.TrackerConfigFromServer.TrackerFeatures.ViewActivityData || InMemoryDb.TrackerConfigFromServer.TrackerFeatures.ViewActivityLevel2Data || InMemoryDb.TrackerConfigFromServer.TrackerFeatures.ViewDetailedActivity;
        public string Title
        {
            get
            {
                if (IsSettingsVisible)
                {
                    return "Time Champ - Hours";
                }
                if (IsMyActivityVisible)
                {
                    return "Time Champ - Activity";
                }
                if (AreMoreOptionsVisible)
                {
                    return "Time Champ - More Options";
                }
                if (IsSettingsVisible)
                {
                    return "Time Champ - Settings";
                }
                if (IsSummaryVisible)
                {
                    return "Time Champ - Time";
                }
                if (IsEventsVisible)
                {
                    return "Time Champ - Events";
                }
                if (IsAppSummaryDetailsVisible)
                {
                    return "Time Champ - Apps";
                }

                return "Time Champ";
            }
        }

        public bool IsSettingsVisible
        {
            get => _isSettingsVisible;
            set
            {
                _isSettingsVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsMyActivityVisible
        {
            get => _isMyActivityVisible;
            set
            {
                _isMyActivityVisible = value;
                OnPropertyChanged();
            }
        }
        public bool AreMoreOptionsVisible
        {
            get => _areMoreOptionsVisible;
            set
            {
                _areMoreOptionsVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsTimerVisible
        {
            get => _isTimerVisible;
            set
            {
                _isTimerVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsSummaryVisible
        {
            get => _isSummaryVisible;
            set
            {
                _isSummaryVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsAppSummaryDetailsVisible
        {
            get => _isAppSummaryDetailsVisible;
            set
            {
                _isAppSummaryDetailsVisible = value;
                OnPropertyChanged();
            }
        }
        public bool IsEventsVisible
        {
            get => _isEventsVisible;
            set
            {
                _isEventsVisible = value;
                OnPropertyChanged();
            }
        }

        public bool IsStartEnabled
        {
            get => _isStartEnabled;
            set
            {
                _isStartEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool IsFinishEnabled
        {
            get => _isFinishEnabled;
            set
            {
                _isFinishEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool IsBreakInEnabled
        {
            get => _isBreakInEnabled;
            set
            {
                _isBreakInEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool IsBreakOutEnabled
        {
            get => _isBreakOutEnabled;
            set
            {
                _isBreakOutEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool IsRollBackPunchCardEnabled
        {
            get => _isRollBackPunchCardEnabled;
            set
            {
                _isRollBackPunchCardEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool ResumeAfterAPeriodCommand15MinsActive
        {
            get => _resumeAfterAPeriodCommand15MinsActive;
            set
            {
                _resumeAfterAPeriodCommand15MinsActive = value;
                OnPropertyChanged();
            }
        }

        public bool ResumeAfterAPeriodCommand30MinsActive
        {
            get => _resumeAfterAPeriodCommand30MinsActive;
            set
            {
                _resumeAfterAPeriodCommand30MinsActive = value;
                OnPropertyChanged();
            }
        }

        public bool ResumeAfterAPeriodCommandActive
        {
            get => _resumeAfterAPeriodCommandActive;
            set
            {

                if (value)
                {
                    ClearResumeActivesVisibility();

                    _resumeAfterAPeriodCommandActive = true;
                    AreResumeOptionsVisible = true;
                }
                else
                {
                    _resumeAfterAPeriodCommandActive = false;
                }

                OnPropertyChanged();
            }
        }

        public bool FinishCommandActive
        {
            get => _finishCommandActive;
            set
            {
                _finishCommandActive = value;

                InMemoryDb.FinishCommandActive = _finishCommandActive;

                if (value)
                {
                    AreResumeOptionsVisible = true;
                }

                OnPropertyChanged();
            }
        }

        public bool AreResumeOptionsVisible
        {
            get => _areResumeOptionsVisible;
            set
            {
                _areResumeOptionsVisible = value;
                OnPropertyChanged();
            }
        }

        public bool AreBreakOptionsVisible
        {
            get => _areBreakOptionsVisible;
            set
            {
                _areBreakOptionsVisible = value;
                OnPropertyChanged();
            }
        }

        public bool IsOtherOptionSelected
        {
            get => _isOtherOptionTextBoxVisible;
            set
            {
                _isOtherOptionTextBoxVisible = value;
                OnPropertyChanged();
            }
        }
        public bool AbilityToPause => InMemoryDb.TrackingInProgress
                                      && InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToPause
                                      && !InMemoryDb.IsCurrentlyOnFixedBreak;
        public bool AbilityToResume => !InMemoryDb.TrackingInProgress
                                       && InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToPause
                                       && !InMemoryDb.IsCurrentlyOnFixedBreak;
        public bool EligibleForAutoResume => InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.EligibleForAutoResume
                                             && AreResumeOptionsVisible
                                             && !InMemoryDb.IsCurrentlyOnFixedBreak;
        public bool AbilityToFinish => InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToPause
                                       && InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToFinish
                                       && AreResumeOptionsVisible
                                       && !InMemoryDb.IsCurrentlyOnFixedBreak;
        public void RefreshView()
        {
            ApplicationDateTimeEntity startDateTimeEntity = InMemoryDb.TimeSummaryAppEntity.StartDateTimeEntity;
            ApplicationDateTimeEntity finishDateTimeEntity = InMemoryDb.TimeSummaryAppEntity.FinishDateTimeEntity;
            DateTime? breakInTimeEntity = InMemoryDb.TimeBreakDetailsAppEntity?.BreakInTime;

            IsStartEnabled = startDateTimeEntity == null;

            IsFinishEnabled = startDateTimeEntity != null
                              && finishDateTimeEntity == null
                              && !breakInTimeEntity.HasValue;

            IsBreakInEnabled = startDateTimeEntity != null
                               && !breakInTimeEntity.HasValue
                               && finishDateTimeEntity == null;

            IsBreakOutEnabled = startDateTimeEntity != null
                                && breakInTimeEntity.HasValue
                                && finishDateTimeEntity == null;

            IsRollBackPunchCardEnabled = finishDateTimeEntity != null;

            _isThereAnActiveShiftNow = InMemoryDb.IsThereAnActiveShiftNow();

            IsStartEnabled &= _isThereAnActiveShiftNow;
            IsFinishEnabled &= _isThereAnActiveShiftNow;
            IsBreakInEnabled &= _isThereAnActiveShiftNow;
            IsBreakOutEnabled &= _isThereAnActiveShiftNow;
            IsRollBackPunchCardEnabled &= _isThereAnActiveShiftNow;

            if (finishDateTimeEntity != null)
            {
                FinishCommandActive = true;
                IsFinishEnabled = false;
            }
            else if (startDateTimeEntity != null)
            {
                FinishCommandActive = false;
                IsFinishEnabled = true;
            }

            if (breakInTimeEntity != null && finishDateTimeEntity == null)
            {
                IsFinishEnabled = false;
            }

            if (_dayActivitySummaryService.GetTheCurrentStatus() == TrackerStatusEnum.Break)
            {
                AreResumeOptionsVisible = true;
            }

            if (!_isThereAnActiveShiftNow || _dayActivitySummaryService.GetTheCurrentStatus() == TrackerStatusEnum.Working)
            {
                AreResumeOptionsVisible = false;
            }
        }
        public void ShowBreakOptionsCommandHandler()
        {
            ClearResumeActivesVisibility();
            AreBreakOptionsVisible = true;
            BreakOptionsEnableHandler?.Invoke(this, EventArgs.Empty);
        }

        public void PauseHandler()
        {
            BreakOptionsResetHandler?.Invoke(this, EventArgs.Empty);
            if (InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectBreakReasons &&
                InMemoryDb.IsTrackingEnabled())
            {
                ShowBreakOptionsCommandHandler();
            }
            else
            {
                PauseCommandHandler();
                InMemoryDb.IsFromPersonalMode = false;

            }
        }
        public void PauseCommandHandler()
        {
            Utilities.TryCatch("Pause TimeChamp Handler", () =>
            {
                ClearResumeActivesVisibility();

                ApplicationDateTimeEntity applicationApplicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();
                TimeSpan pausePeriodTimeSpan = TimeSpan.FromMinutes(_configManager.DefaultPausePeriod);
                AreResumeOptionsVisible = true;
                IsBreakInEnabled = false;
                IsBreakOutEnabled = true;

                _dayActivitySummaryService.PauseAsync(new PauseCommandEventArgs(applicationApplicationDateTimeEntity, pausePeriodTimeSpan, SelecetdBreakReason), "User paused");
            });
        }
        public void BreakReasonSelectCommandHandler()
        {
            Utilities.TryCatch("Select a break reason command handler", () =>
            {
                ClearResumeActivesVisibility();

                if (SelecetdBreakReason == null || SelecetdBreakReason.Id == Guid.Empty)
                {
                    BreakOptionValidationMessage = "Please select the reason";
                    _loggingManager.Info("Returning without pausing due to no reason");
                    return;
                }
                if (CurrentBreakQuestions.Count > 0)
                {
                    SelecetdBreakReason.Description = null;
                }

                if (CurrentBreakQuestions.Count == 0 && string.IsNullOrWhiteSpace(SelecetdBreakReason.Description))
                {
                    BreakOptionValidationMessage = "Break description cannot be empty";
                    _loggingManager.Info("Returning without pausing due to no Break description");
                    return;
                }
                if (CurrentBreakQuestions.Count == 0 && !string.IsNullOrWhiteSpace(SelecetdBreakReason.Description))
                {
                    var validation = ValidateBreakDescription(SelecetdBreakReason.Description);
                    if (!validation.IsValid)
                    {
                        BreakOptionValidationMessage = validation.Message;
                        _loggingManager.Info($"Returning without pausing due to invalid break description: {validation.Message}");
                        return;
                    }
                }

                if (IsOtherOptionSelected && string.IsNullOrEmpty(UserTypedReason))
                {
                    BreakOptionValidationMessage = "Please enter the reason";
                    _loggingManager.Info("Returning without pausing due to no reason for otheroption selected");
                    return;
                }

                if (ResumeAfterAPeriodCommandActive)
                {
                    _loggingManager.Info("Returning without pausing as ResumeAfterAPeriodCommandActive is true");
                    return;
                }
                // Validate last question
                if (CurrentBreakQuestions.Count > 0 && CurrentQuestion != null)
                {
                    if (CurrentQuestion.Manadatory && string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                    {
                        BreakOptionValidationMessage = "This Question is Mandatory";
                        return;
                    }
                    if (CurrentQuestion.QuestionType && !string.IsNullOrWhiteSpace(CurrentQuestion.UserAnswer))
                    {
                        var validation = ValidateBreakDescription(CurrentQuestion.UserAnswer);
                        if (!validation.IsValid)
                        {
                            BreakOptionValidationMessage = validation.Message;
                            _loggingManager.Info($"Returning without pausing due to invalid break description in last question: {validation.Message}");
                            return;
                        }
                    }

                    StoreCurrentAnswerToLocalModel();
                }

                BreakOptionValidationMessage = string.Empty;
                ResumeAfterAPeriodCommandActive = true;
                IsBreakInEnabled = false;
                IsBreakOutEnabled = true;
                AreResumeOptionsVisible = true;
                IsOtherOptionSelected = false;

                _loggingManager.Info("Set ResumeAfterAPeriodCommandActive as true inside BreakReasonSelectCommandHandler");


                SelecetdBreakReason.QuestionResponseList = LocalBreakOptionResponseModel;
                InMemoryDb.IsFromPersonalMode = false;
                if (InMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToFinish)
                {
                    ApplicationDateTimeEntity applicationApplicationDateTimeEntity = _applicationDateTimeService.GetCurrentUtcDateTime();
                    _dayActivitySummaryService.PauseAsync(new PauseCommandEventArgs(applicationApplicationDateTimeEntity, null, SelecetdBreakReason), "User paused");
                }
                else
                {
                    PauseCommandHandler();
                }
                SwitchToHomeViewEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }

        public static ValidationResult ValidateBreakDescription(string input)
        {
            int letterOrDigitCount = input.Count(char.IsLetterOrDigit);
            input = input?.Trim() ?? "";
            if (input.Length < 2)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    Message = "Description must contain at least two letters or digits"
                };

            }

            if (letterOrDigitCount < 2)
            {
                if (letterOrDigitCount == 1)
                {
                    return new ValidationResult
                    {
                        IsValid = false,
                        Message = "special characters alone or with one letter/digit are not allowed"
                    };
                }

                return new ValidationResult
                {
                    IsValid = false,
                    Message = "special characters alone or with one letter/digit are not allowed"
                };
            }

            return new ValidationResult
            {
                IsValid = true,
                Message = string.Empty
            };
        }

        public void ResumeTimeChampAPeriodCommandHandler(int pausePeriod)
        {
            Utilities.TryCatch("Pause TimeChamp A Period Command Handler", () =>
            {
                switch (pausePeriod)
                {
                    case 15 when ResumeAfterAPeriodCommand15MinsActive:
                    case 30 when ResumeAfterAPeriodCommand30MinsActive:
                    case 0 when ResumeAfterAPeriodCommandActive:
                        return;
                }

                InMemoryDb.IsFromPersonalMode = InMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning;
                _dayActivitySummaryService.PauseAsync(
                    new PauseCommandEventArgs(_applicationDateTimeService.GetCurrentUtcDateTime(), TimeSpan.FromMinutes(pausePeriod), SelecetdBreakReason),
                    InMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning ? AppConstants.PersonalModeSwitchingEvent : "User Requested Resume After");

                ClearResumeActivesVisibility();

                switch (pausePeriod)
                {
                    case 15:
                        ResumeAfterAPeriodCommand15MinsActive = true;
                        break;
                    case 30:
                        ResumeAfterAPeriodCommand30MinsActive = true;
                        break;
                }

                IsBreakInEnabled = true;
                IsBreakOutEnabled = false;
            });
        }

        public void FinishCommandHandler()
        {
            Utilities.TryCatch("Finish TimeChamp Handler", () =>
            {
                if (FinishCommandActive && InMemoryDb.TimeSummaryAppEntity.FinishDateTimeEntity != null)
                {
                    _loggingManager.Warn("User is trying to finish when the user has already finished for the day.");

                    return;
                }

                ClearResumeActivesVisibility();

                FinishCommandActive = true;
                AreResumeOptionsVisible = true;
                AreBreakOptionsVisible = false;
                IsBreakInEnabled = false;
                IsBreakOutEnabled = false;
                InMemoryDb.IsFromPersonalMode = false;
                BreakOptionsResetHandler?.Invoke(this, EventArgs.Empty);
                _dayActivitySummaryService.FinishAsync();
            });
        }

        public void BreakInCommandHandler()
        {
            Utilities.TryCatch("Stop TimeChamp Handler", () =>
            {
                ClearResumeActivesVisibility();

                AreResumeOptionsVisible = true;
                ResumeAfterAPeriodCommandActive = true;

                IsBreakInEnabled = false;
                IsBreakOutEnabled = true;
                _loggingManager.Info("Set ResumeAfterAPeriodCommandActive as true inside BreakInCommandHandler");
                _dayActivitySummaryService.PauseAsync();
            });
        }

        public void BreakOutCommandHandler()
        {
            Utilities.TryCatch("Stop TimeChamp Handler", () =>
            {
                ClearResumeActivesVisibility();

                IsBreakInEnabled = true;
                IsBreakOutEnabled = false;

                ResumeAfterAPeriodCommandActive = false;
                _loggingManager.Info("Set ResumeAfterAPeriodCommandActive as false inside BreakOutCommandHandler");
                _dayActivitySummaryService.ResumeAsync(false, _applicationDateTimeService.GetCurrentUtcDateTime(), "User Pressed Break Out");

                AreResumeOptionsVisible = false;
            });
        }

        public void ResumeCommandHandler()
        {
            Utilities.TryCatch("Resume TimeChamp Handler", () =>
            {
                if (InMemoryDb.TimeSummaryAppEntity is { FinishDateTimeEntity: { } })
                {
                    InMemoryDb.TimeSummaryAppEntity.FinishDateTimeEntity = null;
                }

                if (InMemoryDb.TimeSummaryAppEntity == null)
                {
                    _dayActivitySummaryService.StartAsync(_applicationDateTimeService.GetCurrentUtcDateTime(), "User pressed play Button beginning of the session");
                }
                else
                {
                    _dayActivitySummaryService.ResumeAsync(false, _applicationDateTimeService.GetCurrentUtcDateTime(), InMemoryDb.TimeBreakDetailsAppEntity.IsPersonalModeRunning ? AppConstants.WorkingModeSwitchingEvent : "User Pressed Resume");
                }
                InMemoryDb.IsFromPersonalMode = true;
                InMemoryDb.UncheckToggle = false;
                IsBreakInEnabled = true;
                IsBreakOutEnabled = false;
                SelecetdBreakReason = null;
                AreResumeOptionsVisible = false;
                ClearResumeActivesVisibility();
            });
        }

        public void UndoFinishTime()
        {
            Utilities.TryCatch("Start TimeChamp Handler", () =>
            {
                ClearResumeActivesVisibility();

                _dayActivitySummaryService.UndoFinishAsync();
            });
        }

        public void LoadSummaryDetails()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading summary details..", () =>
            {
                RefreshVisibilities();
                IsSummaryVisible = true;

                LoadTimeSummaryEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }
        public void LoadAppSummaryDetails()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading app summary details..", () =>
            {
                RefreshVisibilities();
                IsAppSummaryDetailsVisible = true;

                LoadAppSummaryEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }

        public void LoadEventsDetails()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading summary details..", () =>
            {
                RefreshVisibilities();
                IsEventsVisible = true;

                LoadEventsEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }

        public void LoadActivityDetails()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading activity details..", () =>
            {
                RefreshVisibilities();
                IsMyActivityVisible = true;

                LoadMyActivitiesEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }

        public void LoadSettings()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading settings...", () =>
            {
                RefreshVisibilities();
                IsSettingsVisible = true;

                LoadSettingsEventHandler?.Invoke(this, EventArgs.Empty);
            });
        }

        public void LoadTimerDetails()
        {
            _taskWrapper.ExecuteFunctionInNewThread("Loading Timer details...", () =>
            {
                RefreshVisibilities();
                IsTimerVisible = true;
            });
        }

        public void LoadMoreOptions()
        {
            _taskWrapper.ExecuteFunctionInUiThread("Loading More options..", () =>
            {
                RefreshVisibilities();
                AreMoreOptionsVisible = true;
            });
        }
        private void RefreshUiVisibilities()
        {
            OnPropertyChanged(nameof(AbilityToPause));
            OnPropertyChanged(nameof(AbilityToResume));
            OnPropertyChanged(nameof(EligibleForAutoResume));
            OnPropertyChanged(nameof(AbilityToFinish));
        }
        private void RefreshVisibilities()
        {
            IsTimerVisible = false;
            IsMyActivityVisible = false;
            IsSummaryVisible = false;
            IsAppSummaryDetailsVisible = false;
            IsEventsVisible = false;
            AreMoreOptionsVisible = false;
            IsSettingsVisible = false;
            AreBreakOptionsVisible = false;
        }
    }
}
```

## FILE: TimeChamp.Tracker.Electron\IpcViewModels\IpcProxyHalfIdleTimeViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using ElectronNET.API;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;
using TimeChamp.Tracker.Core.ViewComponent.ViewModels;
using TimeChamp.Tracker.Electron.IpcViewModels.Interfaces;

namespace TimeChamp.Tracker.Electron.IpcViewModels
{
    public class IpcProxyHalfIdleTimeViewModel : IIpcProxyHalfIdleTimeViewModel
    {
        private readonly ILoggingManager _loggingManager;
        private readonly IHalfIdleTimeViewModel _halfIdleTimeViewModel;
        public IpcProxyHalfIdleTimeViewModel(
            ILoggingManager loggingManager,
            IHalfIdleTimeViewModel halfIdleTimeViewModel)
        {
            _loggingManager = loggingManager;
            _halfIdleTimeViewModel = halfIdleTimeViewModel;
        }

        public void Initialize(BrowserWindow browserWindow)
        {
            _loggingManager.Info("Initializing IpcProxyHalfIdleTimeViewModel");

            ProxyHalfIdleCancelled(browserWindow);

            ProxyFetchHalfIdletimeCountdown(browserWindow);
        }

        private void ProxyHalfIdleCancelled(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("half-idle-cancelled", requestEntity =>
            {
                _loggingManager.Info($"Received half-idle-cancelled with argument as {requestEntity} ");

                HalfIdleTimeViewModel halfIdleTimeViewModel = (HalfIdleTimeViewModel)_halfIdleTimeViewModel;

                try
                {
                    halfIdleTimeViewModel.HandleWindowClickedToProveAsWorking();
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the half-idle-cancelled IPC", exception);
                }

            });
        }

        private void ProxyFetchHalfIdletimeCountdown(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("fetch-half-idletime-countdown", requestEntity =>
            {
                _loggingManager.Info($"Received fetch-half-idletime-countdown with argument as {requestEntity} ");

                HalfIdleTimeViewModel halfIdleTimeViewModel = (HalfIdleTimeViewModel)_halfIdleTimeViewModel;

                try
                {
                    var halfIdletimeCountdown = ((int)TimeSpan.FromMilliseconds(Convert.ToDouble(halfIdleTimeViewModel.FullIdleTimeCountDown)).TotalSeconds).ToString();
                    ElectronNET.API.Electron.IpcMain.Send(browserWindow, "fetch-half-idletime-countdown-response",
                        halfIdletimeCountdown);
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the fetch-half-idletime-countdown IPC", exception);
                }

            });
        }
    }
}
```

## FILE: TimeChamp.Tracker.Electron\IpcViewModels\IpcProxyIdleTimeConfirmationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Linq;
using ElectronNET.API;
using Newtonsoft.Json;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.InMemoryDatabase;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.ViewComponent.Interfaces.ViewModels;
using TimeChamp.Tracker.Core.ViewComponent.ViewModels;
using TimeChamp.Tracker.Electron.IpcViewModels.Interfaces;
using TimeChamp.Tracker.Electron.IpcViewModels.IpcEntities;

namespace TimeChamp.Tracker.Electron.IpcViewModels
{
    public class IpcProxyIdleTimeConfirmationViewModel : IIpcProxyIdleTimeConfirmationViewModel
    {
        private readonly ILoggingManager _loggingManager;
        private readonly IIdleTimeConfirmationViewModel _idleTimeConfirmationViewModel;
        private readonly IInMemoryDb _inMemoryDb;

        public IpcProxyIdleTimeConfirmationViewModel(ILoggingManager loggingManager,
            IIdleTimeConfirmationViewModel idleTimeConfirmationViewModel,
            IInMemoryDb inMemoryDb)
        {
            _loggingManager = loggingManager;
            _idleTimeConfirmationViewModel = idleTimeConfirmationViewModel;
            _inMemoryDb = inMemoryDb;
        }
        public void Initialize(BrowserWindow browserWindow)
        {
            _loggingManager.Info("Initializing IpcProxyIdleTimeConfirmationViewModel");

            ProxyMarkAsIdletime(browserWindow);

            ProxyMarkAsWorking(browserWindow);

            ProxyMarkAsWorkingTime(browserWindow);

            ProxyFetchIdletimeAlertText(browserWindow);

            _idleTimeConfirmationViewModel.IdleConfirmationCompletedHandler += OnIdletimeConfirmationCompleted;

        }

        private void OnIdletimeConfirmationCompleted(object sender, EventArgs e)
        {
            var browserWindow = ElectronNET.API.Electron.WindowManager.BrowserWindows.First();

            ProxyIdletimeConfirmationCompleted(browserWindow);
        }

        public void ProxyMarkAsIdletime(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("mark-as-idletime", requestEntity =>
            {
                _loggingManager.Info($"Received mark-as-idletime with argument as {requestEntity} ");

                IdleTimeConfirmationViewModel idleTimeConfirmationViewModel = (IdleTimeConfirmationViewModel)_idleTimeConfirmationViewModel;

                try
                {
                    idleTimeConfirmationViewModel.NotWorkingCommandHandler();
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the mark-as-idletime IPC", exception);
                }

            });
        }

        public void ProxyMarkAsWorking(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("mark-as-working", requestEntity =>
            {
                _loggingManager.Info($"Received mark-as-working with argument as {requestEntity} ");

                IdleTimeConfirmationViewModel idleTimeConfirmationViewModel = (IdleTimeConfirmationViewModel)_idleTimeConfirmationViewModel;

                try
                {
                    idleTimeConfirmationViewModel.WorkingCommandHandler();
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the mark-as-working IPC", exception);
                }

            });
        }

        private void ProxyIdletimeConfirmationCompleted(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.Send(browserWindow, "idletime-confirmation-completed",
                        "Idletime confirmation completed");

            _loggingManager.Info("Response submitted to Angular.");
        }

        public void ProxyMarkAsWorkingTime(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("mark-as-complete-working-time", requestEntity =>
            {
                try
                {
                    _loggingManager.Info($"Received mark-as-complete-working-time with argument as {requestEntity} ");

                    IdleTimeConfirmationViewModel idleTimeConfirmationViewModel = (IdleTimeConfirmationViewModel)_idleTimeConfirmationViewModel;

                    idleTimeConfirmationViewModel.WorkDescription = requestEntity.ToString();
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the mark-as-complete-working-time IPC", exception);
                }

            });
        }

        private void ProxyFetchIdletimeAlertText(BrowserWindow browserWindow)
        {
            ElectronNET.API.Electron.IpcMain.On("fetch-idletime-alert-text", requestEntity =>
            {
                _loggingManager.Info($"Received fetch-idletime-alert-text with argument as {requestEntity} ");

                InMemoryDb inMemoryDb = (InMemoryDb)_inMemoryDb;

                try
                {
                    ElectronNET.API.Electron.IpcMain.Send(browserWindow, "fetch-idletime-alert-text-response",
                        inMemoryDb.IdleConstructionIdleLogEntity.IdleLogDescription);

                    TrackerOptionsHomeEntity trackerInteractiveModeSettings = new TrackerOptionsHomeEntity();
                    trackerInteractiveModeSettings.AbilityToFinish = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToFinish;
                    trackerInteractiveModeSettings.AbilityToPause = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToPause;
                    trackerInteractiveModeSettings.AbilityToSelectBreakReasons = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToSelectBreakReasons;
                    trackerInteractiveModeSettings.AbilityToViewEditTime = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToViewEditTime;
                    trackerInteractiveModeSettings.AbilityToViewMyDashBoard = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToViewMyDashBoard;
                    trackerInteractiveModeSettings.AbilityToViewPunchCard = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.AbilityToViewPunchCard;
                    trackerInteractiveModeSettings.EligibleForAutoResume = inMemoryDb.TrackerConfigFromServer.InteractiveModeSettings.EligibleForAutoResume;

                    ElectronNET.API.Electron.IpcMain.Send(browserWindow, "tracker-interactive-mode-settings-response",
                        JsonConvert.SerializeObject(trackerInteractiveModeSettings));
                }
                catch (Exception exception)
                {
                    _loggingManager.Error("Exception in handling the fetch-idletime-alert-text IPC", exception);
                }

            });
        }
    }
}
```

## FILE: TimeChamp.Tracker.Electron\IpcViewModels\Interfaces\IIpcProxyHalfIdleTimeViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Electron.IpcViewModels.Interfaces
{
    internal interface IIpcProxyHalfIdleTimeViewModel : IIpcProxyViewModel
    {
    }
}
```

## FILE: TimeChamp.Tracker.Electron\IpcViewModels\Interfaces\IIpcProxyIdleTimeConfirmationViewModel.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Electron.IpcViewModels.Interfaces
{
    internal interface IIpcProxyIdleTimeConfirmationViewModel : IIpcProxyViewModel
    {
    }
}
```

## FILE: TimeChamp.Tracker.Electron\MaintenanceComponent\Linux\ElectronStartUpManagerService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces;

namespace TimeChamp.Tracker.Electron.MaintenanceComponent.Linux
{
    public class ElectronStartUpManagerService : IStartUpManagerService
    {
        public void AddApplicationToCurrentUserStartup()
        {

        }

        public void CreateTaskScheduler(string prefix)
        {

        }
        
        public void DeleteTaskScheduler(string prefix)
        {

        }
    }
}
```

## FILE: TimeChamp.Tracker.Mac\MaintenanceComponent\StartUpManagerService.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using Foundation;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces;

namespace TimeChamp.Tracker.Mac.MaintenanceComponent
{
    public class StartUpManagerService : IStartUpManagerService
    {
        private readonly ITimeChampDerivedConstantsProvider _timeChampDerivedConstantsProvider;

        public StartUpManagerService(ITimeChampDerivedConstantsProvider timeChampDerivedConstantsProvider)
        {
            _timeChampDerivedConstantsProvider = timeChampDerivedConstantsProvider;
        }

        public void AddApplicationToCurrentUserStartup()
        {
            //InstallShortcutInStartUp();
        }

        public void CreateTaskScheduler(string prefix)
        {
            
        }     
        public void DeleteTaskScheduler(string prefix)
        {
            
        }

        private void InstallShortcutInStartUp()
        {
            Utilities.TryCatch("Installing shortcut in the startup", () =>
            {
                _timeChampDerivedConstantsProvider.LogEntries();

                //Checking if the app is in the login items or not
                var script = "tell application \"System Events\"\n get the name of every login item\n if login item \"Time Champ\" exists then\n return true\n else\n return false\n end if\n end tell";
                NSAppleScript appleScript = new NSAppleScript(script);
                NSAppleEventDescriptor result = appleScript.ExecuteAndReturnError(out _);
                var isLoginItem = result.BooleanValue;

                if (!isLoginItem)
                {
                    //AppleScript to add app to login items
                    script = "tell application \"System Events\"\n make new login item at end of login items with properties {name: \"Time Champ\", path:\"/Applications/Time Champ.app\", hidden:false}\n end tell";
                    var login = new NSAppleScript(script);
                    login.ExecuteAndReturnError(out _);
                }
            });
        }
    }
}
```

## FILE: SnovasysWindowsAudio\OpusDotNet\Application.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace SnovasysWindowsAudio.OpusDotNet
{
    /// <summary>
    /// Specifies the intended applications.
    /// </summary>
    public enum Application
    {
        /// <summary>
        /// Process signal for improved speech intelligibility.
        /// </summary>
        VoIP = 2048,
        /// <summary>
        /// Favor faithfulness to the original input.
        /// </summary>
        Audio = 2049,
        /// <summary>
        /// Configure the minimum possible coding delay by disabling certain modes of operation.
        /// </summary>
        RestrictedLowDelay = 2051
    }
}

```

## FILE: TimeChamp.Tracker.Core\TimeChamp.Tracker.Core.csproj
Role: Relevant Context (Scored Based on Keywords)
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Configurations>Debug;Release;LinuxRelease</Configurations>
    <NoWarn>NU1605</NoWarn>
	  <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
    <PreserveCompilationContext>false</PreserveCompilationContext>
  </PropertyGroup>

  <ItemGroup>
    <Compile Remove="ActivityComponent\Interfaces\IProcessApplicationTracking.cs" />
    <Compile Remove="ActivityComponent\ProcessApplicationTracking.cs" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="AWSSDK.S3" Version="4.0.5" />
    <PackageReference Include="Azure.Storage.Blobs" Version="12.21.0" />
    <PackageReference Include="DotNetZip" Version="1.16.0" />
    <PackageReference Include="Google.Apis.Drive.v3" Version="1.56.0.2601" />
    <PackageReference Include="log4net" Version="2.0.15" />
    <PackageReference Include="ManagedNativeWifi" Version="3.0.2" />
    <PackageReference Include="managedwifi" Version="1.1.0" />
    <PackageReference Include="Microsoft.AspNet.SignalR.Client" Version="2.4.2" />
	  <PackageReference Include="Microsoft.CSharp" Version="4.5.0" />
	  <PackageReference Include="MvvmLightLibs" Version="5.4.1.1" />
	  <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
	  <PackageReference Include="sqlite-net-sqlcipher" Version="1.8.116" />
	  <PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.2" />
	  <PackageReference Include="SQLitePCLRaw.core" Version="2.1.2" />
    <PackageReference Include="SQLitePCLRaw.provider.e_sqlite3" Version="2.1.2" />    
    <PackageReference Include="SQLitePCLRaw.lib.e_sqlite3" Version="2.1.2" />    
    <PackageReference Include="System.Device.Location.Portable" Version="1.0.0" />    
	  <PackageReference Include="System.DirectoryServices.AccountManagement" Version="6.0.0" />
	  <PackageReference Include="System.Reactive" Version="5.0.0" />
	  <PackageReference Include="System.Resources.ResourceManager" Version="4.3.0" />
	  <PackageReference Include="System.Runtime" Version="4.3.0" />
	  <PackageReference Include="Unity" Version="5.11.10" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\SnovasysVideoCapture\SnovasysVideoCapture.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Compile Update="Properties\Resources.Designer.cs">
      <DependentUpon>Resources.resx</DependentUpon>
      <DesignTime>True</DesignTime>
      <AutoGen>True</AutoGen>
    </Compile>
    <Compile Update="Properties\Resources.en-US.Designer.cs">
      <DependentUpon>Resources.en-US.resx</DependentUpon>
      <DesignTime>True</DesignTime>
      <AutoGen>True</AutoGen>
    </Compile>
  </ItemGroup>

  <ItemGroup>
    <EmbeddedResource Update="Properties\Resources.en-US.resx">
      <SubType>Designer</SubType>
      <LastGenOutput>Resources.en-US.Designer.cs</LastGenOutput>
      <Generator>PublicResXFileCodeGenerator</Generator>
    </EmbeddedResource>
    <EmbeddedResource Update="Properties\Resources.resx">
      <SubType>Designer</SubType>
      <LastGenOutput>Resources.Designer.cs</LastGenOutput>
      <Generator>PublicResXFileCodeGenerator</Generator>
    </EmbeddedResource>
  </ItemGroup>

</Project>

```

## FILE: TimeChamp.Tracker.Core\ConfigComponent\Models\ApplicationDateTimeEntity.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using Newtonsoft.Json;
using System;
using System.Text.RegularExpressions;
using TimeChamp.Tracker.Core.ConfigComponent.Interfaces;
using Unity;

namespace TimeChamp.Tracker.Core.ConfigComponent.Models
{
    [Serializable]
    public class ApplicationDateTimeEntity : IComparable<ApplicationDateTimeEntity>
    {
        [JsonProperty]
        private bool _isDate;

        [JsonProperty]
        private bool _isTheTimeSpecifiedFromServer;

        [JsonProperty]
        private DateTime? _serverDateTime;

        [JsonProperty]
        private DateTime _localDateTime;

        [JsonIgnore]
        public DateTime? ServerDateTime => _serverDateTime;

        [JsonIgnore]
        public DateTime LocalDateTime => _localDateTime;

        [JsonIgnore]
        public DateTime RunningDateTime => _isTheTimeSpecifiedFromServer & _serverDateTime.HasValue ? _serverDateTime.Value : _localDateTime;

        [JsonIgnore]
        public ApplicationDateTimeEntity ApplicationDateEntity
        {
            get
            {
                if (IsTheTimeSpecifiedFromServer && ServerDateTime.HasValue)
                {
                    return new ApplicationDateTimeEntity(ServerDateTime.Value.Date, LocalDateTime.Date, true);
                }

                return new ApplicationDateTimeEntity(null, LocalDateTime.Date, false);
            }
        }

        //TODO: Add offset to get the true date
        [JsonIgnore]
        public DateTime RunningDate => RunningDateTime.Date;

        [JsonIgnore]
        public bool IsTheTimeSpecifiedFromServer => _isTheTimeSpecifiedFromServer;

        [JsonIgnore]
        public int DayOfWeek
        {
            get
            {
                if (IsTheTimeSpecifiedFromServer && ServerDateTime != null)
                {
                    return (int)ServerDateTime.Value.DayOfWeek;
                }

                return (int)LocalDateTime.DayOfWeek;
            }
        }

        [JsonIgnore]
        public string DisplayDateTime => (IsTheTimeSpecifiedFromServer ? "S" : "L")
                                         + Regex.Replace(RunningDateTime.ToString("yyyyMMdd-hhmmssffff"), @"[^0-9a-zA-Z]+", "_");

        public ApplicationDateTimeEntity()
        {
        }

        public ApplicationDateTimeEntity(DateTime serverDateTime)
        {
            _serverDateTime = serverDateTime;
            _localDateTime = serverDateTime;
            _isTheTimeSpecifiedFromServer = true;
        }

        public ApplicationDateTimeEntity(DateTime? serverDateTime, DateTime localDateTime, bool isTheTimeSpecifiedFromServer)
        {
            _serverDateTime = serverDateTime;
            _localDateTime = localDateTime;
            _isTheTimeSpecifiedFromServer = isTheTimeSpecifiedFromServer;
        }

        public ApplicationDateTimeEntity AddMinutes(int minutesToBeAdded)
        {
            return AddTimeSpan(TimeSpan.FromMinutes(minutesToBeAdded));
        }

        public ApplicationDateTimeEntity AddTimeSpan(TimeSpan timeSpan)
        {
            ApplicationDateTimeEntity applicationDateTimeEntity = new()
            {
                _isDate = _isDate,
                _isTheTimeSpecifiedFromServer = _isTheTimeSpecifiedFromServer
            };

            if (_serverDateTime != null)
            {
                applicationDateTimeEntity._serverDateTime = _serverDateTime.Value.AddTicks(timeSpan.Ticks);
            }

            applicationDateTimeEntity._localDateTime = _localDateTime.AddTicks(timeSpan.Ticks);

            return applicationDateTimeEntity;
        }

        public TimeSpan GetTimeSpanUntil(ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            if (applicationDateTimeEntity == null)
            {
                IApplicationDateTimeService applicationDateTimeService = ApplicationUnityConfig.UnityContainer.Resolve<IApplicationDateTimeService>();
                applicationDateTimeEntity = applicationDateTimeService.GetCurrentUtcDateTime();
            }

            if (applicationDateTimeEntity._isTheTimeSpecifiedFromServer == _isTheTimeSpecifiedFromServer)
            {
                return applicationDateTimeEntity.RunningDateTime.Subtract(RunningDateTime);
            }

            return applicationDateTimeEntity.LocalDateTime.Subtract(LocalDateTime);
        }

        public bool IsGreaterThan(ApplicationDateTimeEntity dateTimeEntityInput)
        {
            if (dateTimeEntityInput == null)
            {
                return false;
            }

            if (_isTheTimeSpecifiedFromServer && dateTimeEntityInput.IsTheTimeSpecifiedFromServer)
            {
                return _serverDateTime > dateTimeEntityInput._serverDateTime;
            }

            return _localDateTime > dateTimeEntityInput._localDateTime;
        }

        public bool IsGreaterThanEqualTo(ApplicationDateTimeEntity dateTimeEntityInput)
        {
            if (dateTimeEntityInput == null)
            {
                return false;
            }

            if (_isTheTimeSpecifiedFromServer && dateTimeEntityInput.IsTheTimeSpecifiedFromServer)
            {
                return _serverDateTime >= dateTimeEntityInput._serverDateTime;
            }

            return _localDateTime >= dateTimeEntityInput._localDateTime;
        }

        public bool IsLessThan(ApplicationDateTimeEntity dateTimeEntityInput)
        {
            if (dateTimeEntityInput == null)
            {
                return false;
            }

            if (_isTheTimeSpecifiedFromServer && dateTimeEntityInput.IsTheTimeSpecifiedFromServer)
            {
                return _serverDateTime < dateTimeEntityInput._serverDateTime;
            }

            return _localDateTime < dateTimeEntityInput._localDateTime;
        }

        public bool IsLessThanEqualTo(ApplicationDateTimeEntity dateTimeEntityInput)
        {
            if (dateTimeEntityInput == null)
            {
                return false;
            }

            if (_isTheTimeSpecifiedFromServer && dateTimeEntityInput.IsTheTimeSpecifiedFromServer)
            {
                return _serverDateTime <= dateTimeEntityInput._serverDateTime;
            }

            return _localDateTime <= dateTimeEntityInput._localDateTime;
        }

        public TimeSpan Subtract(ApplicationDateTimeEntity dateTimeEntityInput)
        {
            if (dateTimeEntityInput == null)
            {
                return TimeSpan.Zero;
            }

            if (_isTheTimeSpecifiedFromServer
                && dateTimeEntityInput.IsTheTimeSpecifiedFromServer
                && dateTimeEntityInput._serverDateTime != null
                && _serverDateTime != null)
            {
                return _serverDateTime.Value.Subtract(dateTimeEntityInput._serverDateTime.Value);
            }

            return _localDateTime.Subtract(dateTimeEntityInput._localDateTime);
        }

        public ApplicationDateTimeEntity AddDays(int numberOfDays)
        {
            return AddTimeSpan(TimeSpan.FromDays(numberOfDays));
        }

        public string ToString(string format)
        {
            return _isTheTimeSpecifiedFromServer && _serverDateTime.HasValue
                ? "S - " + _serverDateTime.Value.ToString(format)
                : "L - " + _localDateTime.ToString(format);
        }

        public int CompareTo(ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            if (applicationDateTimeEntity.IsLessThan(this))
            {
                return 1;
            }

            if (applicationDateTimeEntity.IsGreaterThan(this))
            {
                return -1;
            }

            return 0;
        }

        public bool IsEqualTo(ApplicationDateTimeEntity applicationDateTimeEntity)
        {
            if (applicationDateTimeEntity == null)
            {
                return false;
            }

            if (_isTheTimeSpecifiedFromServer && applicationDateTimeEntity.IsTheTimeSpecifiedFromServer)
            {
                return _serverDateTime == applicationDateTimeEntity._serverDateTime;
            }

            return _localDateTime == applicationDateTimeEntity._localDateTime;
        }

        public ApplicationDateTimeEntity ToLocalTime()
        {
            if (IsTheTimeSpecifiedFromServer && ServerDateTime.HasValue)
            {
                return new ApplicationDateTimeEntity(ServerDateTime.Value.ToLocalTime(), LocalDateTime, true);
            }

            return new ApplicationDateTimeEntity(null, LocalDateTime.Date.ToLocalTime(), false);
        }

        public override string ToString()
        {
            return "[" + RunningDateTime.Ticks + "]" + RunningDateTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff");
        }
    }
}

```

## FILE: TimeChamp.Tracker.Core\InMemoryDatabase\FixedBreakTimings.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System.Text;
using TimeChamp.Tracker.Core.ConfigComponent.Models;

namespace TimeChamp.Tracker.Core.InMemoryDatabase
{
    public class FixedBreakTimings
    {
        public ApplicationDateTimeEntity BreakStartTimeInUtc { get; set; }
        public ApplicationDateTimeEntity BreakEndTimeInUtc { get; set; }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append("\n => BreakStartTimeInUtc: {\n" + BreakStartTimeInUtc);
            stringBuilder.Append("\n},\n => BreakEndTimeInUtc: {\n" + BreakEndTimeInUtc);

            return stringBuilder.ToString();
        }
    }
}

```

## FILE: TimeChamp.AlwaysOnService\LoggingManager.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Diagnostics;
using System.Text;
using log4net;

namespace TimeChamp.AOS.Service
{
    public static class LoggingManager
    {
        private static ILog Log = LogManager.GetLogger("LoggingManager");
        private static readonly int CurrentProcessId = Process.GetCurrentProcess().Id;

        static LoggingManager()
        {
            log4net.Config.XmlConfigurator.Configure();
        }
        
        public static void Error(Exception exception, string methodName = null, string fileName = null)
        {
            if (exception != null)
            {                
                StringBuilder stringException = new StringBuilder();
                ConvertExceptionToString(exception, stringException);
                Log.Error(DateTime.Now.ToLocalTime() +
                      " Error: " + methodName + " " + fileName + Environment.NewLine + stringException.ToString());
            }
        }

        private static void ConvertExceptionToString(Exception exception, StringBuilder exceptionString)
        {
            exceptionString.AppendLine(exception.Message);
            exceptionString.AppendLine(exception.StackTrace);
            if (exception.InnerException != null)
            {
                ConvertExceptionToString(exception.InnerException, exceptionString);
            }
        }
        
        public static void Info(string message)
        {
            Log.Info(DateTime.Now.ToLocalTime() + " Info - " + message);
        }
    }
}
```

## FILE: TimeChamp.Tracker.Core\ApplicationCommands\TimeChampCommandManager.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TimeChamp.Tracker.Core.ApplicationCommands.Interfaces;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;

namespace TimeChamp.Tracker.Core.ApplicationCommands
{
    public class TimeChampCommandManager : ITimeChampCommandManager
    {
        private readonly ILoggingManager _loggingManager;
        private readonly IKeyActionsLogger _keyActionsLogger;
        private readonly IInMemoryDb _inMemoryDb;
        private readonly BlockingCollection<ITimeChampCommand> _timeChampBlockingCollection;

        private CancellationTokenSource _cancellationTokenSource;

        private int _sessionCommandId = 1;
        private Stopwatch _stopwatch;
        private string _commandManagerTypeShortCode;

        public TimeChampCommandManager(
            ILoggingManager loggingManager,
            IKeyActionsLogger keyActionsLogger,
            IInMemoryDb inMemoryDb)
        {
            _loggingManager = loggingManager;
            _keyActionsLogger = keyActionsLogger;
            _inMemoryDb = inMemoryDb;

            _timeChampBlockingCollection = new BlockingCollection<ITimeChampCommand>(new ConcurrentQueue<ITimeChampCommand>());
        }

        public void Initialize(string commandManagerTypeShortCode, bool areAllSameRequests = false)
        {
            _loggingManager.Enter("TimeChampCommandManager Initialize");
            _stopwatch = new Stopwatch();

            _commandManagerTypeShortCode = commandManagerTypeShortCode;

            _cancellationTokenSource = new CancellationTokenSource();

            Task.Run(() =>
            {
                try
                {
                    HandleCommandManagers(areAllSameRequests)
                        .ContinueWith((t, _) =>
                        {
                            if (t.Exception != null)
                            {
                                _loggingManager.Error("Command Manager trigger seconds failed", t.Exception);
                            }
                        }, TaskContinuationOptions.OnlyOnFaulted)
                        .ContinueWith(_ => { _loggingManager.Info("Command Manager trigger seconds completed"); })
                        .ConfigureAwait(false);
                }
                catch (Exception exception)
                {
                    _loggingManager.Error(exception);
                }
            }).ContinueWith(_ => { });
            _loggingManager.Exit("TimeChampCommandManager Initialize");
        }

        private async Task HandleCommandManagers(bool areAllSameRequests)
        {
            _loggingManager.Enter("TimeChampCommandManager HandleCommandManagers");
            foreach (ITimeChampCommand timeChampCommand in
                     _timeChampBlockingCollection.GetConsumingEnumerable(_cancellationTokenSource.Token))
            {
                try
                {
                    if (_cancellationTokenSource is { Token: { IsCancellationRequested: false } })
                    {
                        timeChampCommand.CancellationToken = _cancellationTokenSource?.Token;

                        _keyActionsLogger.Log(
                            $"[{_commandManagerTypeShortCode}][KEYACTION-START-EXECUTION][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}]{timeChampCommand.Description}");
                        _loggingManager.Info(
                            $"[{_commandManagerTypeShortCode}][LOG-EXECUTION][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}]{timeChampCommand.Description}");

                        _stopwatch.Start();

                        Utilities.EnsureNotRunningInUiThread();

                        await timeChampCommand.Execute().ConfigureAwait(false);

                        _stopwatch.Stop();

                        _keyActionsLogger.Log(
                            $"[{_commandManagerTypeShortCode}][KEYACTION-COMPLETE-EXECUTION][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}][{_stopwatch.ElapsedMilliseconds}ms]{timeChampCommand.Description}");
                        _loggingManager.Info(
                            $"[{_commandManagerTypeShortCode}][LOG-COMPLETE-EXECUTION][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}][{_stopwatch.ElapsedMilliseconds}ms]{timeChampCommand.Description}");

                        if (areAllSameRequests)
                        {
                            while (_timeChampBlockingCollection.TryTake(out _))
                            {
                            }
                        }
                    }
                    else
                    {
                        _loggingManager.Info("Cancellation requested within the command manager.");
                    }
                }
                catch (Exception exception)
                {
                    _loggingManager.Error(
                        $"Error executing command {timeChampCommand.CommandId} and with description {timeChampCommand.Description}",
                        exception);
                }
            }
            _loggingManager.Exit("TimeChampCommandManager HandleCommandManagers");
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public void QueueCommandForExecution(ITimeChampCommand timeChampCommand)
        {
            _loggingManager.Enter("TimeChampCommandManager QueueCommandForExecution");
            timeChampCommand.CommandId = _sessionCommandId++;
            timeChampCommand.UserId = _inMemoryDb.UserContextAppEntity.UserId;

            if (_timeChampBlockingCollection != null)
            {
                _keyActionsLogger.Log($"[{_commandManagerTypeShortCode}][KEYACTION-ADDED][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}]{timeChampCommand}");
                _loggingManager.Info($"[{_commandManagerTypeShortCode}][LOG-ADDED][{timeChampCommand.ShortCode}][{timeChampCommand.CommandId}]{timeChampCommand}");
                _loggingManager.Info(timeChampCommand.Description);
                _timeChampBlockingCollection.Add(timeChampCommand);
            }
            else
            {
                _loggingManager.Error("Error adding the command as collection is null.");
            }
            _loggingManager.Exit("TimeChampCommandManager QueueCommandForExecution");
        }
    }
}

```

## FILE: TimeChamp.Tracker.Core\ApplicationCommands\Interfaces\ITimeChampCommand.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using TimeChamp.Tracker.Core.ConfigComponent.Models;

namespace TimeChamp.Tracker.Core.ApplicationCommands.Interfaces
{
    public interface ITimeChampCommand
    {
        int CommandId { get; set; }
        public Guid? UserId { get; set; }
        string ShortCode { get; set; }
        string Description { get; set; }
        bool SuppressLogging { get; set; }
        string EventReason { get; set; }
        object Payload { get; set; }
        object Result { get; set; }
        ApplicationDateTimeEntity TriggeredApplicationDateTimeEntity { get; set; }
        CancellationToken? CancellationToken { get; set; }
        Task Execute();
    }
}
```

## FILE: TimeChamp.Tracker.Core\ApplicationCommands\Interfaces\ITimeChampCommandManager.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Core.ApplicationCommands.Interfaces
{
    public interface ITimeChampCommandManager
    {
        void Initialize(string commandManagerTypeShortCode, bool areAllSameRequests = false);
        void QueueCommandForExecution(ITimeChampCommand timeChampCommand);
    }
}
```

## FILE: TimeChamp.Tracker.Mac.Common\App.xaml.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
namespace TimeChamp.Tracker.Mac.Forms
{
    public partial class App
    {
        public App()
        {
            InitializeComponent();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
```

## FILE: TimeChamp.Tracker.Windows\App.xaml.cs
Role: Relevant Context (Scored Based on Keywords)
```csharp
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using TimeChamp.Tracker.Core.ActivityComponent.Interfaces;
using TimeChamp.Tracker.Core.ApplicationCommands.Interfaces;
using TimeChamp.Tracker.Core.ApplicationComponent;
using TimeChamp.Tracker.Core.Common;
using TimeChamp.Tracker.Core.Common.ConfigManager;
using TimeChamp.Tracker.Core.Common.Constants;
using TimeChamp.Tracker.Core.Common.Interfaces;
using TimeChamp.Tracker.Core.InMemoryDatabase.Interfaces;
using TimeChamp.Tracker.Core.MaintenanceComponent.Interfaces;
using TimeChamp.Tracker.Windows.Common;
using TimeChamp.Tracker.Windows.ConfigComponent;
using Unity;
using WindowsSilentModeHelper = TimeChamp.Tracker.Windows.MaintenanceComponent.WindowsSilentModeHelper;

namespace TimeChamp.Tracker.Windows
{
    public partial class App
    {
        private readonly IUnityContainer _unityContainer;
        private readonly ILoggingManager _loggingManager;
        private IDayActivitySummaryService _dayActivitySummaryService;

        public App()
        {
            _loggingManager = new WindowsLoggingManager();
            IConfigManager windowsConfigManager = new WindowsConfigManager();

            _loggingManager.Initialize(windowsConfigManager);
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("************** STARTED ******************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");
            _loggingManager.Info("*****************************************");

            try
            {
                bool isTheApplicationRunningInSilentMode = windowsConfigManager.ProductModuleName.ToLower().Contains(AppConstants.SilentInstallerFileName);

                _unityContainer = WindowsUnityConfig.Instance.SetUpUnity(isTheApplicationRunningInSilentMode);


                Utilities.TryCatch("App Constructor", () =>
                {
                    _unityContainer.Resolve<ITimeChampCommandManager>(AppConstants.CommandManagerTypes.MainQueue);
                    _dayActivitySummaryService = _unityContainer.Resolve<IDayActivitySummaryService>();

                    _loggingManager.Info("Base initializations done.");

                    try
                    {
                        InitializeComponent();
                    }
                    catch (Exception exception)
                    {
                        _loggingManager.Error("Failure initializing the base component", exception);
                    }
                });
            }
            catch (Exception exception)
            {
                _loggingManager.Error(exception);
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            Utilities.TryCatch("OnStartup", () =>
            {
                _loggingManager.Info("NO Arguments" + Process.GetCurrentProcess().MainModule?.FileName);

                Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;
                DispatcherUnhandledException += App_DispatcherUnhandledException;
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
                Current.SessionEnding += Current_SessionEnding;
                Current.Activated += (s, args) =>
                {
                    // Loop through open windows and subscribe to their Closed event
                    foreach (Window window in Current.Windows)
                    {
                        if (window is not null)
                        {
                            window.Closed -= Window_Closed;
                            window.Closed += Window_Closed;
                        }
                    }
                };
                base.OnStartup(e);
            });
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Utilities.TryCatch("Window_Closed", () =>
            {
                if (sender is Window window)
                {
                    //Console.WriteLine($"Window Closed: {window.GetType().FullName}, Title: {window.Title}");
                    window.DataContext = null;
                }
            });
        }
        private void OnApplicationStartup(object sender, StartupEventArgs e)
        {
            var taskWrapper = _unityContainer.Resolve<ITaskWrapper>();

            taskWrapper.ExecuteAsyncFunctionInNewThread("Application Startup Event - Application Controller Thread", async () =>
            {
                await _unityContainer.Resolve<IApplicationController>().Initialize().ConfigureAwait(false);
            });
        }

        protected override void OnExit(ExitEventArgs exitEventArgs)
        {
            Utilities.TryCatch("OnExit", async () =>
            {
                await _dayActivitySummaryService.CrashSync("Exit").ConfigureAwait(false);
            });
        }

        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            _loggingManager.Error("TaskScheduler_UnobservedTaskException - On Exit of Application...", e.Exception);

            Utilities.TryCatch("TaskScheduler_UnobservedTaskException", async () =>
            {
                await _dayActivitySummaryService.CrashSync("TaskScheduler_UnobservedTaskException").ConfigureAwait(false);
            });
        }

        private void Current_SessionEnding(object sender, SessionEndingCancelEventArgs sessionEndingCancelEventArgs)
        {
            Utilities.TryCatch("Current_SessionEnding", async () =>
            {
                _loggingManager.Info("Current_SessionEnding - On Exit of Application...");

                IInMemoryDb inMemoryDb = _unityContainer.Resolve<IInMemoryDb>();

                switch (sessionEndingCancelEventArgs.ReasonSessionEnding)
                {
                    case ReasonSessionEnding.Logoff:
                        _loggingManager.Info("User " + inMemoryDb.UserContextAppEntity.FirstName + " Logged off the computer");
                        await _dayActivitySummaryService.CrashSync("System Logged off").ConfigureAwait(false);
                        break;

                    case ReasonSessionEnding.Shutdown:
                        _loggingManager.Info("User " + inMemoryDb.UserContextAppEntity.FirstName + " Shut down the machine");
                        await _dayActivitySummaryService.CrashSync("System Shutdown").ConfigureAwait(false);
                        break;
                }
            });
        }

        void Current_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs dispatcherUnhandledExceptionEventArgs)
        {
            _loggingManager.Error("Current_DispatcherUnhandledException - On Exit of Application...", dispatcherUnhandledExceptionEventArgs.Exception);

            Utilities.TryCatch("Current_DispatcherUnhandledException", async () =>
            {
                await _dayActivitySummaryService.CrashSync("Dispatcher Unhandled Exception").ConfigureAwait(false);
                dispatcherUnhandledExceptionEventArgs.Handled = true;
            });
        }

        void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs dispatcherUnhandledExceptionEventArgs)
        {
            _loggingManager.Error("App_DispatcherUnhandledException - On Exit of Application...", dispatcherUnhandledExceptionEventArgs.Exception);

            Utilities.TryCatch("App_DispatcherUnhandledException", async () =>
            {
                await _dayActivitySummaryService.CrashSync("App Unhandled Exception").ConfigureAwait(false);
                dispatcherUnhandledExceptionEventArgs.Handled = true;
            });
        }

        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs unhandledExceptionEventArgs)
        {
            // we cannot handle this, but not to worry, I have not encountered this exception yet.  
            // However, you can show/log the exception message and show a message that if the application is terminating or not. 

            _loggingManager.Error("CurrentDomain_UnhandledException - On Exit of Application..." + unhandledExceptionEventArgs);

            Utilities.TryCatch("CurrentDomain_UnhandledException", async () =>
            {
                await _dayActivitySummaryService.CrashSync("Domain Unhandled Exception").ConfigureAwait(false);
            });
        }

        private void OnApplicationSessionEnding(object sender, SessionEndingCancelEventArgs e)
        {
            Utilities.TryCatch("OnApplicationSessionEnding", async () =>
            {
                _loggingManager.Info($"Session Ending Due to {e.ReasonSessionEnding}");
                await _dayActivitySummaryService.CrashSync("Application Session Finished").ConfigureAwait(false);
            });
        }
    }
}
```


# USER REQUEST
The following task was reported by the user:
---
> The user has reported a bug: the tracker window cannot be minimized during break periods. Fix this.
---

# INSTRUCTIONS FOR AI ENGINE
1. **Analyze Focal Contention**: Check if `BringViewToForeground()` or similar methods are being called inside a loop or timer during breaks. This is the most common cause of 'un-minimizable' windows in WPF.
2. **Validate Configuration Interaction**: Check how `BlockScreensOnIdle` or `BlockScreensOnBreak` settings interact with the `WindowState`. If these are TRUE, the code might be explicitly forcing `WindowState = Normal` every few milliseconds.
3. **Identify State Suppression**: Look for `OnStateChanged` overrides that prevent `Minimized` state when the app is in the 'Break' status.
4. **Proposed Fix**: Ensure that the user can minimize the window for multitasking unless the 'Hard Lock' configuration is strictly enabled. If it is a hard lock, ensure the UI explains WHY it won't minimize.
5. **Architecture**: Maintain MVVM. Interaction between `Service` (Logic) and `View` (Window state) should be mediated by the `ViewModel` or a dedicated `WindowService`.

# GENERAL GUIDELINES
- Use descriptive variable and method names.
- Ensure all new code is properly error-handled and logged.
- Do not remove existing functionality unless explicitly asked.
- Prioritize type safety and performance.


# ADDED CONTEXT
- Explicit error handling requirement added.
- Unit test requirement added.
```

## FILE: ProjectPromptAI.Core\Class1.cs
Role: Secondary Context
```csharp
namespace ProjectPromptAI.Core;

public class Class1
{

}

```

## FILE: ProjectPromptAI.Core\Application\Services\IOrchestratorService.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Core.Application.Services;

public interface IOrchestratorService
{
    Task<ProjectContext> ScanProjectAsync(string path);
    Task<(string Prompt, PromptScore Score)> GenerateOptimizedPromptAsync(ProjectContext context, string userRequest);
}

```

## FILE: ProjectPromptAI.Core\Domain\Entities\FileNode.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Core\Domain\Entities\ProjectContext.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Core\Domain\Entities\PromptScore.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Core\Domain\Enums\ArchitectureType.cs
Role: Secondary Context
```csharp
namespace ProjectPromptAI.Core.Domain.Enums;

public enum ArchitectureType
{
    Unknown,
    CleanArchitecture,
    OnionArchitecture,
    HexagonalArchitecture,
    Microservices,
    Monolithic,
    MVC,
    MVVM,
    Layered,
    FunctionBased
}

```

## FILE: ProjectPromptAI.Core\Domain\Enums\ProjectLanguage.cs
Role: Secondary Context
```csharp
namespace ProjectPromptAI.Core.Domain.Enums;

public enum ProjectLanguage
{
    Unknown,
    CSharp,
    TypeScript,
    JavaScript,
    Python,
    Java,
    Go,
    Rust,
    Cpp,
    Swift,
    Kotlin,
    HtmlCss,
    Mixed
}

```

## FILE: ProjectPromptAI.Core\Domain\Interfaces\IAIProvider.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IAIProvider
{
    Task<string> AnalyzeProjectStructureAsync(string fileStructureSummary, string mainFilesContent);
    Task<string> ImprovePromptAsync(string currentPrompt, PromptScore currentScore);
}

```

## FILE: ProjectPromptAI.Core\Domain\Interfaces\IProjectAnalyzer.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IProjectAnalyzer
{
    Task<ProjectContext> AnalyzeAsync(string rootPath, CancellationToken ct = default);
    Task<List<FileNode>> SearchRelevantFilesAsync(string userRequest, ProjectContext context, CancellationToken ct = default);
}

```

## FILE: ProjectPromptAI.Core\Domain\Interfaces\IPromptGenerator.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IPromptGenerator
{
    Task<string> GeneratePromptAsync(ProjectContext context, string userRequest, CancellationToken ct = default);
}

```

## FILE: ProjectPromptAI.Core\Domain\Interfaces\IQAService.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;

namespace ProjectPromptAI.Core.Domain.Interfaces;

public interface IQAService
{
    Task<PromptScore> EvaluatePromptAsync(string prompt, ProjectContext originalContext, CancellationToken ct = default);
}

```

## FILE: ProjectPromptAI.Desktop\App.axaml.cs
Role: Secondary Context
```csharp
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
        services.AddSingleton<IAIProvider, MockAIProvider>();
        
        // Application Services
        services.AddSingleton<IOrchestratorService, OrchestratorService>();

        // ViewModels
        services.AddTransient<MainViewModel>();

        // Views (optional, but good for form)
        services.AddTransient<MainWindow>();
    }
}
```

## FILE: ProjectPromptAI.Desktop\Program.cs
Role: Secondary Context
```csharp
using Avalonia;
using System;

namespace ProjectPromptAI.Desktop;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}

```

## FILE: ProjectPromptAI.Desktop\ViewModels\MainViewModel.cs
Role: Secondary Context
```csharp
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
    [NotifyPropertyChangedFor(nameof(ScoreColorBrush))]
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

    public IBrush ScoreColorBrush => CurrentScore?.IsPassing == true ? Brushes.Green : Brushes.Red;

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

```

## FILE: ProjectPromptAI.Desktop\Views\MainWindow.axaml.cs
Role: Secondary Context
```csharp
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ProjectPromptAI.Desktop.ViewModels;
using System;
using System.Linq;

namespace ProjectPromptAI.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is MainViewModel vm)
        {
            // Unsubscribe to avoid leaks if ViewModel changes (rare in main window but good practice)
            vm.RequestFolderSelection -= OnRequestFolderSelection;
            vm.RequestFolderSelection += OnRequestFolderSelection;
            
            vm.RequestCopy -= OnRequestCopy;
            vm.RequestCopy += OnRequestCopy;
        }
    }

    private async void OnRequestFolderSelection()
    {
        if (DataContext is not MainViewModel vm) return;

        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Project Folder",
            AllowMultiple = false
        });

        if (folders.Count == 1)
        {
            // Use TryGetLocalPath() if available, or just Path.LocalPath
            // Avalonia StorageProvider returns IStorageFolder
            // We need string path for our logic
            var path = folders[0].Path.LocalPath; 
            vm.SetProjectPath(path);
        }
    }

    private async void OnRequestCopy(string text)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard != null)
        {
            await clipboard.SetTextAsync(text);
        }
    }
}

```

## FILE: ProjectPromptAI.Infrastructure\Class1.cs
Role: Secondary Context
```csharp
namespace ProjectPromptAI.Infrastructure;

public class Class1
{

}

```

## FILE: ProjectPromptAI.Infrastructure\AI\MockAIProvider.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.AI;

public class MockAIProvider : IAIProvider
{
    public Task<string> AnalyzeProjectStructureAsync(string fileStructureSummary, string mainFilesContent)
    {
        return Task.FromResult("This appears to be a standard MVVM project with clear separation of ViewModels and Views. Code style uses standard C# conventions.");
    }

    public Task<string> ImprovePromptAsync(string currentPrompt, PromptScore currentScore)
    {
        return Task.FromResult(currentPrompt + "\n\n# ADDED CONTEXT\n- Explicit error handling requirement added.\n- Unit test requirement added.");
    }
}

```

## FILE: ProjectPromptAI.Infrastructure\Analyzer\ProjectAnalyzer.cs
Role: Secondary Context
```csharp
using System.Text;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Enums;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.Analyzer;

public class ProjectAnalyzer : IProjectAnalyzer
{
    private static readonly HashSet<string> IgnoredDirectories = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", ".idea", ".vscode", "bin", "obj", "node_modules", "dist", "build", "packages", "artifacts", "test-results"
    };

    private static readonly HashSet<string> IgnoredExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".dll", ".exe", ".pdb", ".so", ".dylib", ".zip", ".tar", ".gz", ".7z", ".png", ".jpg", ".jpeg", ".gif", ".ico", ".svg", ".mp4", ".mp3", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
    };

    public async Task<ProjectContext> AnalyzeAsync(string rootPath, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
            throw new DirectoryNotFoundException($"Directory not found: {rootPath}");

        var context = new ProjectContext
        {
            RootPath = rootPath,
            ProjectName = new DirectoryInfo(rootPath).Name,
            LastScannedData = DateTime.Now
        };

        context.RootNode = await ScanDirectoryAsync(new DirectoryInfo(rootPath), context, ct);
        
        // Post-scan analysis
        DetectProjectMetadata(context);

        return context;
    }

    private async Task<FileNode> ScanDirectoryAsync(DirectoryInfo dir, ProjectContext context, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var node = new FileNode
        {
            FileName = dir.Name,
            RelativePath = Path.GetRelativePath(context.RootPath, dir.FullName),
            IsDirectory = true
        };

        try
        {
            foreach (var file in dir.EnumerateFiles())
            {
                if (IgnoredExtensions.Contains(file.Extension)) continue;

                var fileNode = await ProcessFileAsync(file, context, ct);
                node.Children.Add(fileNode);
                context.AllFiles.Add(fileNode);
                context.TotalTokenCount += fileNode.TokenCount;
            }

            foreach (var subDir in dir.EnumerateDirectories())
            {
                if (IgnoredDirectories.Contains(subDir.Name)) continue;

                var subDirNode = await ScanDirectoryAsync(subDir, context, ct);
                node.Children.Add(subDirNode);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Log or handle access denied
        }
        catch (Exception ex)
        {
            // Log general error
            Console.WriteLine($"Error scanning directory {dir.FullName}: {ex.Message}");
        }

        return node;
    }

    private async Task<FileNode> ProcessFileAsync(FileInfo file, ProjectContext context, CancellationToken ct)
    {
        var node = new FileNode
        {
            FileName = file.Name,
            Extension = file.Extension.ToLowerInvariant(),
            RelativePath = Path.GetRelativePath(context.RootPath, file.FullName),
            IsDirectory = false,
            SizeBytes = file.Length
        };

        // Only read content for code files or small text files
        if (node.IsCodeFile || node.SizeBytes < 500 * 1024) // Limit content reading to 500KB
        {
            try
            {
                node.Content = await File.ReadAllTextAsync(file.FullName, ct);
                node.TokenCount = EstimateTokens(node.Content);
            }
            catch (Exception)
            {
                node.Content = "[Error reading file]";
            }
        }
        else
        {
            node.Content = "[File too large or binary]";
        }

        return node;
    }

    private int EstimateTokens(string content)
    {
        // Simple heuristic: ~4 characters per token
        if (string.IsNullOrEmpty(content)) return 0;
        return content.Length / 4;
    }

    private void DetectProjectMetadata(ProjectContext context)
    {
        // Simple heuristics for language detection
        var extensions = context.AllFiles.Select(f => f.Extension).GroupBy(e => e).OrderByDescending(g => g.Count());
        var topExtension = extensions.FirstOrDefault()?.Key;

        context.PrimaryLanguage = topExtension switch
        {
            ".cs" => ProjectLanguage.CSharp,
            ".ts" => ProjectLanguage.TypeScript,
            ".js" => ProjectLanguage.JavaScript,
            ".py" => ProjectLanguage.Python,
            ".java" => ProjectLanguage.Java,
            ".go" => ProjectLanguage.Go,
            ".rs" => ProjectLanguage.Rust,
            _ => ProjectLanguage.Unknown
        };

        // Architecture detection (heuristic)
        if (context.AllFiles.Any(f => f.RelativePath.Contains("Controllers") && f.RelativePath.Contains("Views")))
        {
            context.DetectedArchitecture = ArchitectureType.MVC;
        }
        else if (context.AllFiles.Any(f => f.RelativePath.Contains("ViewModels")))
        {
            context.DetectedArchitecture = ArchitectureType.MVVM;
        }
        else if (context.AllFiles.Any(f => f.RelativePath.Contains("Domain") && f.RelativePath.Contains("Application") && f.RelativePath.Contains("Infrastructure")))
        {
            context.DetectedArchitecture = ArchitectureType.CleanArchitecture;
        }
    }

    public async Task<List<FileNode>> SearchRelevantFilesAsync(string userRequest, ProjectContext context, CancellationToken ct = default)
    {
        var scoredFiles = new List<(FileNode File, int Score)>();
        var keywords = ExtractKeywords(userRequest);
        
        // Parallel or simple loop 
        foreach (var file in context.AllFiles)
        {
            ct.ThrowIfCancellationRequested();
            int score = CalculateRelevanceScore(file, keywords);
            if (score > 0)
            {
               scoredFiles.Add((file, score)); 
            }
        }
        
        // Sort by score descending
        var topFiles = scoredFiles
            .OrderByDescending(x => x.Score)
            .Take(50) // Return top 50 candidates
            .Select(x => x.File)
            .ToList();

        return topFiles;
    }

    private HashSet<string> ExtractKeywords(string userRequest)
    {
        var words = userRequest.Split(new[] { ' ', '.', ',', ':', ';', '!', '?', '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);
        var keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        foreach (var word in words)
        {
            if (word.Length > 2 && !IsStopWord(word))
            {
                keywords.Add(word);
                // Intelligent technical mapping
                var lowerWord = word.ToLower();
                
                // UI & State mappings
                if (lowerWord is "minimize" or "maximize" or "restore" or "window" or "topmost" or "foreground" or "focus" or "active") 
                { 
                    keywords.Add("Window"); keywords.Add("View"); keywords.Add("State"); keywords.Add("Visibility"); keywords.Add("Focussed"); 
                }
                
                // Core Feature mappings
                if (lowerWord is "break" or "idle" or "pause" or "stop" or "away") 
                { 
                    keywords.Add("Break"); keywords.Add("Idle"); keywords.Add("Session"); keywords.Add("Tracking"); keywords.Add("Status");
                }
                
                // Logic mappings
                if (lowerWord is "bug" or "fix" or "issue" or "error" or "broken" or "fail")
                {
                    keywords.Add("Service"); keywords.Add("Manager"); keywords.Add("Handler"); keywords.Add("Controller");
                }

                // Tech stack specific
                if (lowerWord is "binding" or "command" or "property" or "event" or "statechanged")
                {
                    keywords.Add("ViewModel"); keywords.Add("View"); keywords.Add("Handler");
                }
            }
        }
        return keywords;
    }

    private bool IsStopWord(string word)
    {
        var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) 
        { 
            "the", "and", "for", "that", "this", "with", "from", "have", "cannot", "what", "where", "when", "how", "should", "want", "into", "user", "reported"
        };
        return stopWords.Contains(word);
    }

    private int CalculateRelevanceScore(FileNode file, HashSet<string> keywords)
    {
        int score = 0;
        var fileName = file.FileName;
        var path = file.RelativePath;

        foreach (var keyword in keywords)
        {
            // Exact filename match (Very High)
            if (string.Equals(fileName, keyword + file.Extension, StringComparison.OrdinalIgnoreCase)) score += 50;
            
            // Keyword in filename (High)
            if (fileName.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 20;
            
            // Keyword in path (Medium)
            if (path.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 10;

            // Interface matching (Medium)
            if (fileName.StartsWith("I" + keyword, StringComparison.OrdinalIgnoreCase)) score += 15;
            
            // ViewModel/Service preference for logic questions
            if (fileName.EndsWith("ViewModel.cs", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith("Service.cs", StringComparison.OrdinalIgnoreCase))
            {
                if (path.Contains(keyword, StringComparison.OrdinalIgnoreCase)) score += 5;
            }
        }

        // Penalty for common/noise files if no match
        if (score > 0 && (path.Contains("Test") || path.Contains("Mock"))) score -= 5;
        
        return score;
    }
}

```

## FILE: ProjectPromptAI.Infrastructure\PromptEngine\StandardPromptGenerator.cs
Role: Secondary Context
```csharp
using System.Text;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.PromptEngine;

public class StandardPromptGenerator : IPromptGenerator
{
    private const int MaxTokenLimit = 100000; // Conservative limit for context

    public Task<string> GeneratePromptAsync(ProjectContext context, string userRequest, CancellationToken ct = default)
    {
        var sb = new StringBuilder();

        // 1. Role & Objective
        sb.AppendLine("# ROLE");
        sb.AppendLine("You are an expert Senior Software Architect and Lead Developer.");
        sb.AppendLine("Your goal is to complete the user's task with the highest level of quality, following the project's existing patterns and architecture.");
        sb.AppendLine();

        // 2. Project Context - High Level
        sb.AppendLine("# PROJECT CONTEXT");
        sb.AppendLine($"Project Name: {context.ProjectName ?? "Unnamed Project"}");
        sb.AppendLine($"Primary Language: {context.PrimaryLanguage}");
        sb.AppendLine($"Architecture: {context.DetectedArchitecture}");
        if (context.DetectedFrameworks.Any())
        {
            sb.AppendLine($"Frameworks: {string.Join(", ", context.DetectedFrameworks)}");
        }
        sb.AppendLine();

        // 3. Project Structure
        sb.AppendLine("## FILE STRUCTURE");
        sb.AppendLine("The following is a high-level overview of the project structure:");
        // Use a breadth-first traversal or limited depth to show structure without overwhelming
        AppendFileStructure(sb, context.RootNode, 0, 2); 
        sb.AppendLine();

        // 4. Analysis & Summary
        sb.AppendLine("# ANALYSIS & POTENTIAL LOCATIONS");
        sb.AppendLine("Based on the codebase structure and your request, here are the likely areas of interest:");
        if (context.RelevantFiles != null && context.RelevantFiles.Any())
        {
            foreach (var file in context.RelevantFiles.Take(5))
            {
                var role = file.FileName.Contains("ViewModel") ? "Logic/State Management" : 
                           file.FileName.Contains("View") ? "UI/Visibility Logic" : "Supporting Logic";
                sb.AppendLine($"- **{file.RelativePath}**: Likely handles {role}.");
            }
        }
        else
        {
            sb.AppendLine("- No specific files identified with high confidence. Proceed with general discovery.");
        }
        sb.AppendLine();

        // 5. Relevant File Contents
        sb.AppendLine("# RELEVANT FILES");
        sb.AppendLine("I have included the content of the high-confidence files below to provide context.");
        sb.AppendLine();

        int currentTokens = 0;
        var processedFiles = new HashSet<string>();

        // 4a. Prioritize High Relevance Files
        if (context.RelevantFiles != null && context.RelevantFiles.Any())
        {
             foreach (var file in context.RelevantFiles)
             {
                 if (processedFiles.Contains(file.RelativePath)) continue;
                 
                 sb.AppendLine($"## FILE: {file.RelativePath}");
                 sb.AppendLine($"Role: Relevant Context (Scored Based on Keywords)");
                 sb.AppendLine("```" + GetMarkdownLanguage(file.Extension));
                 sb.AppendLine(string.IsNullOrWhiteSpace(file.Content) ? "// [Content truncated or not available]" : file.Content);
                 sb.AppendLine("```");
                 sb.AppendLine();
                 
                 currentTokens += file.TokenCount;
                 processedFiles.Add(file.RelativePath);

                 if (currentTokens > MaxTokenLimit) break;
             }
        }

        // 4b. Secondary Context (Optional)
        if (currentTokens < MaxTokenLimit * 0.7) // Only if we have plenty of space
        {
             foreach (var file in context.AllFiles.Where(f => f.IsCodeFile))
             {
                 if (processedFiles.Count > 30) break; // Don't overwhelm with too many files
                 if (processedFiles.Contains(file.RelativePath)) continue;
                 if (string.IsNullOrWhiteSpace(file.Content) || file.Content.StartsWith("[Error")) continue;

                 if (currentTokens + file.TokenCount > MaxTokenLimit) break;

                 sb.AppendLine($"## FILE: {file.RelativePath}");
                 sb.AppendLine($"Role: Secondary Context");
                 sb.AppendLine("```" + GetMarkdownLanguage(file.Extension));
                 sb.AppendLine(file.Content);
                 sb.AppendLine("```");
                 sb.AppendLine();

                 currentTokens += file.TokenCount;
                 processedFiles.Add(file.RelativePath);
             }
        }
        sb.AppendLine();

        // 6. User Request
        sb.AppendLine("# USER REQUEST");
        sb.AppendLine("The following task was reported by the user:");
        sb.AppendLine("---");
        sb.AppendLine($"> {userRequest}");
        sb.AppendLine("---");
        sb.AppendLine();

        // 7. Guidelines & Instructions
        sb.AppendLine("# INSTRUCTIONS FOR AI ENGINE");
        sb.AppendLine("1. **Analyze Focal Contention**: Check if `BringViewToForeground()` or similar methods are being called inside a loop or timer during breaks. This is the most common cause of 'un-minimizable' windows in WPF.");
        sb.AppendLine("2. **Validate Configuration Interaction**: Check how `BlockScreensOnIdle` or `BlockScreensOnBreak` settings interact with the `WindowState`. If these are TRUE, the code might be explicitly forcing `WindowState = Normal` every few milliseconds.");
        sb.AppendLine("3. **Identify State Suppression**: Look for `OnStateChanged` overrides that prevent `Minimized` state when the app is in the 'Break' status.");
        sb.AppendLine("4. **Proposed Fix**: Ensure that the user can minimize the window for multitasking unless the 'Hard Lock' configuration is strictly enabled. If it is a hard lock, ensure the UI explains WHY it won't minimize.");
        sb.AppendLine("5. **Architecture**: Maintain MVVM. Interaction between `Service` (Logic) and `View` (Window state) should be mediated by the `ViewModel` or a dedicated `WindowService`.");
        sb.AppendLine();
        
        sb.AppendLine("# GENERAL GUIDELINES");
        sb.AppendLine("- Use descriptive variable and method names.");
        sb.AppendLine("- Ensure all new code is properly error-handled and logged.");
        sb.AppendLine("- Do not remove existing functionality unless explicitly asked.");
        sb.AppendLine("- Prioritize type safety and performance.");

        return Task.FromResult(sb.ToString());
    }

    private void AppendFileStructure(StringBuilder sb, FileNode node, int depth, int maxDepth)
    {
        if (depth > maxDepth) return;

        var indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}- {node.FileName}{(node.IsDirectory ? "/" : "")}");

        if (node.IsDirectory && node.Children != null)
        {
            foreach (var child in node.Children.OrderBy(c => c.IsDirectory ? 0 : 1).Take(15)) // Show slightly more children
            {
                AppendFileStructure(sb, child, depth + 1, maxDepth);
            }
            if (node.Children.Count > 15)
            {
                sb.AppendLine($"{indent}  - ...");
            }
        }
    }

    private string GetMarkdownLanguage(string extension)
    {
        return extension switch
        {
            ".cs" => "csharp",
            ".ts" => "typescript",
            ".js" => "javascript",
            ".py" => "python",
            ".html" => "html",
            ".css" => "css",
            ".json" => "json",
            ".xml" => "xml",
            ".yml" => "yaml",
            _ => ""
        };
    }
}

```

## FILE: ProjectPromptAI.Infrastructure\Services\BasicQAService.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Infrastructure\Services\OrchestratorService.cs
Role: Secondary Context
```csharp
using ProjectPromptAI.Core.Application.Services;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.Services;

public class OrchestratorService : IOrchestratorService
{
    private readonly IProjectAnalyzer _projectAnalyzer;
    private readonly IPromptGenerator _promptGenerator;
    private readonly IQAService _qaService;
    private readonly IAIProvider _aiProvider;

    public OrchestratorService(
        IProjectAnalyzer projectAnalyzer,
        IPromptGenerator promptGenerator,
        IQAService qaService, 
        IAIProvider aiProvider)
    {
        _projectAnalyzer = projectAnalyzer;
        _promptGenerator = promptGenerator;
        _qaService = qaService;
        _aiProvider = aiProvider;
    }

    public async Task<ProjectContext> ScanProjectAsync(string path)
    {
        return await _projectAnalyzer.AnalyzeAsync(path);
    }

    public async Task<(string Prompt, PromptScore Score)> GenerateOptimizedPromptAsync(ProjectContext context, string userRequest)
    {
        // 0. Intelligent Context Refinement
        // Get relevant files (these are currently unsorted from analyzer, we should probably improve analyzer to sort them)
        // For now, let's trust the analyzer improved logic (which I will update next) or handle it here.
        var relevantFiles = await _projectAnalyzer.SearchRelevantFilesAsync(userRequest, context);
        
        // Take top 20 files to avoid massive reads
        var topRelevantFiles = relevantFiles.Take(25).ToList();
        
        long totalReadBytes = 0;
        const long MaxTotalReadBytes = 5 * 1024 * 1024; // 5MB Limit total

        // Ensure content is loaded for these files
        foreach (var file in topRelevantFiles)
        {
            if (totalReadBytes >= MaxTotalReadBytes) 
            {
                file.Content = "// [Skipped: Global context size limit reached]";
                continue;
            }

            if (string.IsNullOrEmpty(file.Content) || file.Content.StartsWith("[Error"))
            {
                try 
                {
                    var fullPath = Path.Combine(context.RootPath, file.RelativePath);
                    if (File.Exists(fullPath))
                    {
                        var info = new FileInfo(fullPath);
                        if (info.Length < 1024 * 1024) // 1MB Limit per file
                        {
                            file.Content = await File.ReadAllTextAsync(fullPath);
                            totalReadBytes += info.Length;
                        }
                        else 
                        {
                            file.Content = "// [Skipped: File too large to read content directly]";
                        }
                    }
                }
                catch (Exception ex) 
                { 
                     file.Content = $"// [Error reading file: {ex.Message}]";
                }
            }
        }

        // 0.5 Recursive Discovery (Intelligence Phase)
        // Scan the content of top relevant files to find "hidden" dependencies (e.g. services used in a ViewModel)
        var secondOrderFiles = new List<FileNode>();
        var knownClassNames = context.AllFiles.Select(f => Path.GetFileNameWithoutExtension(f.FileName)).ToHashSet();

        foreach (var file in topRelevantFiles)
        {
            if (string.IsNullOrEmpty(file.Content)) continue;

            // Simple heuristic: If the code mentions another file's name, it's likely a dependency
            foreach (var className in knownClassNames)
            {
                if (className.Length < 5 || className == file.FileName) continue; // Skip noise and self
                
                if (file.Content.Contains(className))
                {
                    var dep = context.AllFiles.FirstOrDefault(f => Path.GetFileNameWithoutExtension(f.FileName) == className);
                    if (dep != null && !topRelevantFiles.Any(r => r.RelativePath == dep.RelativePath))
                    {
                        secondOrderFiles.Add(dep);
                    }
                }
            }
        }

        // Add discovered second-order dependencies (limit to 10 to avoid bloat)
        foreach (var dep in secondOrderFiles.Take(10))
        {
            if (totalReadBytes >= MaxTotalReadBytes) break;
            
            if (string.IsNullOrEmpty(dep.Content))
            {
                try 
                {
                    var fullPath = Path.Combine(context.RootPath, dep.RelativePath);
                    if (File.Exists(fullPath))
                    {
                        var info = new FileInfo(fullPath);
                        dep.Content = await File.ReadAllTextAsync(fullPath);
                        totalReadBytes += info.Length;
                    }
                }
                catch { /* Ignore */ }
            }
            topRelevantFiles.Add(dep);
        }

        // 1. Initial Prompt Generation with Deep Context
        context.RelevantFiles = topRelevantFiles.DistinctBy(f => f.RelativePath).ToList();
        var prompt = await _promptGenerator.GeneratePromptAsync(context, userRequest);

        // 2. Initial Evaluation
        var score = await _qaService.EvaluatePromptAsync(prompt, context);

        // 3. Iterative Improvement Loop
        if (!score.IsPassing || score.OverallScore < 80)
        {
            // Intelligent Fallback: If we missed context, add "Anchor" files
            var anchors = context.AllFiles.Where(f => 
                f.FileName.Equals("App.xaml.cs", StringComparison.OrdinalIgnoreCase) || 
                f.FileName.Equals("MainWindow.xaml.cs", StringComparison.OrdinalIgnoreCase) ||
                f.FileName.Contains("MainView")
            ).ToList();

            if (anchors.Any())
            {
                foreach(var anchor in anchors)
                {
                    if (!context.RelevantFiles.Any(r => r.RelativePath == anchor.RelativePath))
                    {
                        // Load anchor content if missing
                        if (string.IsNullOrEmpty(anchor.Content))
                        {
                             var fullPath = Path.Combine(context.RootPath, anchor.RelativePath);
                             if (File.Exists(fullPath)) anchor.Content = await File.ReadAllTextAsync(fullPath);
                        }
                        context.RelevantFiles.Add(anchor);
                    }
                }
                
                // Regenerate once with anchors
                prompt = await _promptGenerator.GeneratePromptAsync(context, userRequest);
                score = await _qaService.EvaluatePromptAsync(prompt, context);
            }

            if (!score.IsPassing)
            {
                var improved = await _aiProvider.ImprovePromptAsync(prompt, score);
                prompt = improved;
                score = await _qaService.EvaluatePromptAsync(prompt, context);
            }
        }

        return (prompt, score);
    }
}

```

## FILE: ProjectPromptAI.Proof\Program.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Tests\OrchestratorServiceTests.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Tests\ProjectAnalyzerTests.cs
Role: Secondary Context
```csharp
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

```

## FILE: ProjectPromptAI.Tests\UnitTest1.cs
Role: Secondary Context
```csharp
namespace ProjectPromptAI.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {

    }
}

```


# USER REQUEST
The following task was reported by the user:
---
> Refactor the authentication logic for better performance.
---

# INSTRUCTIONS FOR AI ENGINE
1. **Analyze Focal Contention**: Check if `BringViewToForeground()` or similar methods are being called inside a loop or timer during breaks. This is the most common cause of 'un-minimizable' windows in WPF.
2. **Validate Configuration Interaction**: Check how `BlockScreensOnIdle` or `BlockScreensOnBreak` settings interact with the `WindowState`. If these are TRUE, the code might be explicitly forcing `WindowState = Normal` every few milliseconds.
3. **Identify State Suppression**: Look for `OnStateChanged` overrides that prevent `Minimized` state when the app is in the 'Break' status.
4. **Proposed Fix**: Ensure that the user can minimize the window for multitasking unless the 'Hard Lock' configuration is strictly enabled. If it is a hard lock, ensure the UI explains WHY it won't minimize.
5. **Architecture**: Maintain MVVM. Interaction between `Service` (Logic) and `View` (Window state) should be mediated by the `ViewModel` or a dedicated `WindowService`.

# GENERAL GUIDELINES
- Use descriptive variable and method names.
- Ensure all new code is properly error-handled and logged.
- Do not remove existing functionality unless explicitly asked.
- Prioritize type safety and performance.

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

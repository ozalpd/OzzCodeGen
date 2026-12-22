# OzzCodeGen – Gemini / Antigravity Workspace Rules

OzzCodeGen is a long-running (since 2012) pluggable code generation and localization suite used to generate C# models, validators, query parameters, SQLite/T-SQL DDL scripts, SQLite repositories, WPF MVVM Views/ViewModels/Commands/Services, `.resx` resource files, and technical docs for downstream solutions (such as `PerdeTasarla` and `OzzTradeDigest`).

Respect downstream workflows: generated C# classes rely heavily on `partial` types, `partial void` extensibility hooks (`OnInitialized`, `OnInitilazed`, `Cloning`, `OnLoaded`, `OnCreated`, `OnUpdated`, `OnAppendingWhere`, `OnReset`, `OnHasAnySearchCriteria`, `FillMockData`), and `FileGenerationMode` (`DoNotGenerate`, `SkipManuallyEdited`, `GenerateIfNotExists`, `GenerateAndOverwrite` in `src/OzzCodeGen/enums.cs`) so hand-edited code in downstream repos is not clobbered.

## Reference Docs
- Architecture, engine catalog, naming conventions, and troubleshooting: `.github/copilot-instructions.md`
- Adding or substantially modifying a code engine: `.github/instructions/code-engine-development-guide.md`

## Solution Layout & Versions
All five projects reside under `src/`:

| Project | Path | Role | Target Framework | Version |
|---|---|---|---|---|
| `OzzCodeGen` | `src/OzzCodeGen` | Core domain model (`DataModel`, `CodeGenProject`), `IModelProvider`, `CodeEngines` | `net10.0-windows10.0.19041.0` | `2.3.11` |
| `OzzCodeGen.Wpf` | `src/OzzCodeGen.Wpf` | Main WPF UI for editing `.OzzGen` projects and running engines | `net10.0-windows10.0.19041.0` | `2.3.11` |
| `OzzLocalization` | `src/OzzLocalization` | XML vocabulary reader/writer (`vocabulary.??.xml`) | `net10.0-windows` | `2.1.6` |
| `OzzLocalization.Wpf` | `src/OzzLocalization.Wpf` | WPF UI for managing localization vocabularies | `net10.0-windows` | `2.1.6` |
| `OzzUtils` | `src/OzzUtils` | Shared utilities (`SavableObject`, text/casing/pluralization helpers, WPF converters) | `net10.0-windows` | `2.0.0` |

## Build & Verification
- Restore & build: `dotnet restore OzzCodeGen.sln` and `dotnet build OzzCodeGen.sln -c Debug`.
- **No automated test project exists.** Verify changes via `dotnet build` and manual checks in `OzzCodeGen.Wpf` / `OzzLocalization.Wpf` (create/open project, save/reopen round-trip, refresh model, render outputs).

## Critical Engineering Rules & Gotchas
1. **T4 templates (`.tt` / `*.part.cs` / `.cs`):**
   - Templates in `src/OzzCodeGen/OzzCodeGen.csproj` use `TextTemplatingFilePreprocessor` (Visual Studio design-time custom tool). **`dotnet build` does NOT regenerate `.cs` files from `.tt` files**; it compiles the checked-in `.cs` companions.
   - Keep shared template logic in `*.part.cs` or base template classes where practical. If you edit a `.tt` file, explicitly warn the user to run **Run Custom Tool** in Visual Studio on that `.tt` file (and check `DependentUpon` in `src/OzzCodeGen/OzzCodeGen.csproj` when adding templates).
2. **XML serialization & backward compatibility:**
   - `.OzzGen` project files and engine `*.settings` files are XML-serialized (`SavableObject` / `XmlSerializer`). Do not break deserialization of existing files; new optional properties must have safe defaults.
   - Add `[XmlInclude(typeof(<EntitySetting>))]` on concrete `BaseCodeEngine` subclasses.
   - Mark all runtime-only, UI, cached, or computed properties (`UserControl`, cached engines, filtered `Entities`, `Target*Directory`) with **both** `[XmlIgnore]` and `[JsonIgnore]`.
   - Persist relative folders (`TargetFolder`, `InfrastructureFolder`, etc.), never absolute paths; resolve against `CodeGenProject.TargetSolutionDir`.
   - Reset `prop.IsLoadingFromFile = false` inside engine `OpenFile()` methods when property setters guard against deserialization side effects.
3. **Engine registration:**
   - Register new engines in `src/OzzCodeGen/CodeEngines/EngineTypes.cs` (`EngineId`, `GetInstance()`, `OpenFile()`) **and** `src/OzzCodeGen.Wpf/MainWindow.xaml.cs` (`GetCodeEngines()`) so they appear in `SelectEngine`.
   - Initialize `SelectedTemplate` when `CanRender` depends on it.
4. **Base class hierarchy & cross-engine reuse:**
   - Reuse `BaseCodeEngine` (`SqliteStorageCodeEngine`, `TSqlStorageCodeEngine`), `BaseAppInfraCodeEngine` (`InfrastructureFolder`, `ModelClassCodeEngine`, `QueryParamNamespaceName`), `BaseModelClassCodeEngine`, `BaseCsDbRepositoryEngine<T>`, `BaseMvvmCodeEngine`, `BaseCSharpEntitySetting<T>`, and `BaseCSharpPropertySetting` instead of duplicating lookup or setting logic.
   - Keep `InfrastructureFolder` platform-agnostic so generated MVVM/repository bases and contracts can be reused (e.g., WPF, future MAUI).
   - For SQL Server storage settings, keep column DDL defaults (`ColumnDefault`) separate from insert-procedure defaults (`InsertDefault`), and unique-index selection (`UniqueIndex`) separate from insert-or-update matching (`InsertOrUpdateMatch`). See `.github/copilot-instructions.md` for current fallback behavior.
5. **Naming & code conventions:**
   - Prefix reusable abstractions with `Base` (`BaseMvvmCodeEngine`); name templates language-first (`CSharpModelClassTemplate`, `WpfViewModelTemplate`); keep folder/namespace names short (`CsSqliteRepository`, `WpfMvvm`).
   - Use `RaisePropertyChanged(nameof(PropertyName))` instead of string literals.
   - Use `Folder` for relative folder names and `Directory` for resolved full paths; use `FolderPathToNamespace()` (`OzzUtils`) for folder-to-namespace mapping.
   - Use explicit numeric property helpers (`IsDecimal`, `IsFractionalNumeric`, `IsIntegerNumeric`, `IsDouble`, `IsFloat`) and shared enums in `src/OzzCodeGen/enums.cs` (`FileGenerationMode`, `ViewFieldMode`, `FormColumnLayout`, `TargetDotNetPlatform`).
6. **Versioning & legacy boundaries:**
   - Keep `OzzCodeGen` and `OzzCodeGen.Wpf` versions aligned; bump `OzzLocalization` / `OzzLocalization.Wpf` with small monotonic patch increments only when changed.
   - Do not modify `Obsolete-CodeEngines/` or re-enable removed engines (`EF_DatabaseFirst_DataLayer`, `ObjectiveC_Code_Generator`, `Android_Code_Generator`).

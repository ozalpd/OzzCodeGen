# OzzCodeGen & OzzLocalization

OzzCodeGen is a pluggable code generator library with a WPF UI, OzzCodeGen.Wpf. OzzLocalization is a companion library (with its own UI OzzLocalization.Wpf) used to create and manage translated strings that OzzCodeGen can consume during code generation.

## Current Versions
- `OzzCodeGen`: `2.3.11`
- `OzzCodeGen.Wpf`: `2.3.11`
- `OzzLocalization`: `2.1.6`
- `OzzLocalization.Wpf`: `2.1.6`
- `OzzUtils`: `2.0.0`

## Changelog

See [`CHANGELOG.md`](CHANGELOG.md) for the full release history (including `2.3.4` and earlier).

## Latest Highlights (2.3.11)
- Added `GetDisplayOrder` and `GetOrderedValues<T>` in `EnumExtensionTemplate` for `DisplayAttribute.Order`-based sorting.
- Made `AppendWhere` an instance method in `CSharpSqliteRepositoryTemplate` and added a `partial void OnAppendingWhere(...)` hook for custom `WHERE` logic.
- Added `HasErrors` property to the `IIsDirty` interface in `WpfBaseVmTemplate.tt`.
- Added `partial void OnReset()` hook to `CSharpQueryParamsVmTemplate` generation.
- Handled nullable enums in SQLite parameter writes in `CSharpSqliteRepositoryEngine` and hid additional internal type-indicator columns in `StorageEngineUI`.
- Modernized and refactored reusable WPF XAML form, dialog button, and `ListBox` validation styles in `XamlStylesTemplate`.

## Earlier 2.3.x Highlights (2.3.5 – 2.3.10)
- **2.3.10:** Added Detail View and Detail command generation (`ShowInCollection`/`ShowInDetail`), and introduced `SkipManuallyEdited` to `FileGenerationMode` across WPF MVVM templates.
- **2.3.9:** Added `ViewFieldMode` (`CreateViewMode`/`EditViewMode`) replacing `IncludeInView`/`IncludeInViewModel`, `FormColumnLayout` (`InputColumnLayout`, 1–4 columns), `DatePicker` for `DateTime`, and culture-aware numeric validation handlers.
- **2.3.8:** Added `CSharpQueryParamsVmTemplate`, `GenModeLoadCommand`, and `PageCommand` (`Load`/`PrevPage`/`NextPage`); changed `QueryParameters.TotalCount` to `long` with localized `PageInfo`/`RecordsInfo`; centralized engine references and extracted `AppendWhere` in SQLite repositories.
- **2.3.7:** Added Collection ViewModel (`ListVM`) generation with `GenerateGetPaged`, `AppSettingsFolder`, and `DesignTimeFolder`; introduced `GetFolderToNamespace` / `FolderPathToNamespace()` helpers and lazy-loading repository property references in SQLite autoloads.
- **2.3.6:** Added `EnumExtensionTemplate` (`EnumExtension` + `EnumValueItem<T>`) with `ExtensionsFolder`/`ExtensionsNamespaceName` in `CSharpModelClassCodeEngine`.
- **2.3.5:** Introduced `FileGenerationMode`, `XamlStylesTemplate`, `CSharpViewTemplate`, `XamlViewTemplate`, and `LocalizationAssemblyName` in `BaseMvvmCodeEngine`.

## UI Icons
- Icon set: **Bootstrap Icons v1.13.1**
- Source: https://icons.getbootstrap.com
- Repository: https://github.com/twbs/icons
- License: **MIT**
- Geometry resources are stored in `src/OzzCodeGen/Resources/BootstrapIcons.xaml`.

## Prerequisites
- **.NET 10 SDK** – Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Visual Studio 2026** (or later) with WPF and C# workloads, or **Visual Studio Code** with C# extensions
- **Git** (optional, for cloning the repository)

## Components

```
src/
├── OzzUtils (Shared Utilities)
│       ↓
├── OzzLocalization ←→ OzzLocalization.Wpf
│       ↓
└── OzzCodeGen ←→ OzzCodeGen.Wpf
    ├── CodeEngines (Pluggable generators)
    └── Providers (Empty)
```

All five projects live under `src/`:

- **OzzUtils** (`src/OzzUtils`): Shared utilities library (extensions, helpers) consumed by code generation and localization projects.
- **OzzCodeGen** (`src/OzzCodeGen`): Core library with domain model (`DataModel`, `EntityDefinition`, `BaseProperty`), provider abstractions (`IModelProvider`), and multiple code engines under `src/OzzCodeGen/CodeEngines`.
- **OzzCodeGen.Wpf** (`src/OzzCodeGen.Wpf`): WPF application for creating/opening a `CodeGenProject`, selecting a Model Provider, adding Code Engines, and generating artifacts.
- **OzzLocalization** (`src/OzzLocalization`): Library that manages XML vocabularies (see `src/OzzLocalization/Vocabularies.cs`, `src/OzzLocalization/Vocabulary.cs`). Provides `vocabulary.??.xml` files consumed by resource-related engines.
- **OzzLocalization.Wpf** (`src/OzzLocalization.Wpf`): WPF application for editing and organizing vocabularies used by OzzCodeGen.

## Solutions
- **OzzCodeGen.sln**: Complete tooling solution containing code generation and vocabulary management (all projects listed above under `src/`).

## Build
Use .NET 10 SDK. `OzzCodeGen` and `OzzCodeGen.Wpf` target `net10.0-windows10.0.19041.0`; `OzzLocalization`, `OzzLocalization.Wpf`, and `OzzUtils` target `net10.0-windows`.

```bat
 dotnet restore OzzCodeGen.sln
 dotnet build OzzCodeGen.sln -c Debug
```

## Run
- **CodeGen UI**: Start `OzzCodeGen.Wpf`. Create/open a project (`*.OzzGen`), choose a Model Provider, add engines, then generate outputs.
- **Localization UI**: Start `OzzLocalization.Wpf`. Edit `vocabulary.??.xml` files (default `notr`) and save; engines in OzzCodeGen can use these strings.

## Development Setup

### IDE Setup
- **Visual Studio**: Open `OzzCodeGen.sln`, then set a WPF project as Startup (right-click project → **Set as Startup Project**).
- **VS Code**: Open the workspace folder; use the C# extension for IntelliSense and debugging.

### Local Development Workflow
1. Clone the repository: `git clone https://github.com/ozalpd/OzzCodeGen.git`
2. Open `OzzCodeGen.sln` in your IDE
3. Restore and build: `dotnet restore && dotnet build`
4. Set `OzzCodeGen.Wpf` or `OzzLocalization.Wpf` as Startup Project
5. Press **F5** to run or **Ctrl+F5** to run without debugging

### Adding a Custom Engine
1. Create a new folder under `src/OzzCodeGen/CodeEngines/<YourEngineName>/`.
2. Create an engine class deriving from the appropriate base (`BaseAppInfraCodeEngine`, `BaseModelClassCodeEngine`, `BaseCsDbRepositoryEngine<T>`, `BaseMvvmCodeEngine`, or `BaseCodeEngine`) with:
   - `[XmlInclude(typeof(<YourEntitySetting>))]` for polymorphic XML serialization
   - `EngineId` property (unique identifier)
   - `ProjectTypeName` property
   - `DefaultFileName` for saving engine state
   - `CreateEntitySetting()` and `OpenFile()` for persistence and settings creation
   - `RefreshFromProject()` to sync with `CodeGenProject`
   - `GetTemplateList()` for explicit template selection
   - `UiControl` property exposing a WPF `UserControl` for UI
3. Prefer engine-specific entity and property settings instead of generic `EntitySetting` and `PropertySetting` types.
4. Add UI folder: `src/OzzCodeGen/CodeEngines/<YourEngineName>/UI/` with your control.
5. Register the engine in `src/OzzCodeGen/CodeEngines/EngineTypes.cs` (`GetInstance()` and `OpenFile()`) and `src/OzzCodeGen.Wpf/MainWindow.xaml.cs` (`GetCodeEngines()`) so it appears in the Add Engine (`SelectEngine`) dialog.
6. For templates, use the `.tt` (T4 template) + `*.part.cs` pattern and wire `DependentUpon` in `src/OzzCodeGen/OzzCodeGen.csproj`. In-progress template scaffolds are acceptable while the engine contract is still being shaped.

### Adding a Custom Model Provider
1. Implement `IModelProvider` interface (see `src/OzzCodeGen/Providers/IModelProvider.cs`)
2. Implement `SelectSource()` for source selection UI
3. Implement `RefreshDataModel()` to return/update a `DataModel`
4. Wire provider selection in `src/OzzCodeGen.Wpf/MainWindow.xaml.cs` or provider dialog

### Template Development
- Templates are `.tt` (T4) files using `TextTemplatingFilePreprocessor` with accompanying `*.part.cs` files and checked-in `.cs` companions.
- Example: `src/OzzCodeGen/CodeEngines/Localization/Templates/LocalizationResx.tt` + `src/OzzCodeGen/CodeEngines/Localization/Templates/LocalizationResx.part.cs`
- **Important:** `dotnet build` compiles the checked-in `.cs` companions and does **not** automatically re-run T4 preprocessing. After editing any `.tt` file, regenerate its `.cs` companion in Visual Studio: right-click the `.tt` file → **Run Custom Tool**.

## Quick Start
1. Build the solution (see Build section).
2. Launch `OzzLocalization.Wpf` and create `vocabulary.notr.xml` under a folder next to your project file.
3. Launch `OzzCodeGen.Wpf` and create a new project:
	- Pick a Model Provider (e.g., Empty).
	- Add engines via the plus button, e.g., `Localization_Resource_Generator`.
	- Save the project (`.OzzGen`) to establish `TargetSolutionDir`.
4. In the `Localization_Resource_Generator` UI:
	- Set `TargetFolder` (default `$"{Project.TargetFolder}\\{Project.Name}.i18n"`).
	- Set `VocabularyFolder` to the folder containing `vocabulary.??.xml` (relative to the project file).
	- Choose `SingleResx` for a combined resource or per-entity resources.
	- Click Render to generate `.resx` files under `TargetSolutionDir/TargetFolder`.

## Localization Flow Example (ResxEngine)
- Engine ID: `Localization_Resource_Generator` (see `src/OzzCodeGen/CodeEngines/EngineTypes.cs`).
- Vocabulary discovery: ResxEngine loads vocabularies from `VocabularyDir` resolved from `CodeGenProject.SavedFileName` + `VocabularyFolder` (see `ResxEngine.VocabularyDir`).
- Outputs:
  - Default target folder is `$"{Project.TargetFolder}\\{Project.Name}.i18n"` (see `ResxEngine.GetDefaultTargetFolder`).
  - Default combined resource base name is `SingleResxFilename = "LocalizedStrings"`.
  - Generates one `.resx` per culture code for each entity or a single combined file when `SingleResx` is enabled (see `ResxEngine.RenderSelectedTemplate`).
- Optional: Set `SaveWithVocabularies` to duplicate `vocabulary.??.xml` into the target directory on save (see `ResxEngine.SaveToFile`).

### Output Naming Examples
- **SingleResx enabled:** `LocalizedStrings.notr.resx`, `LocalizedStrings.tr.resx` (default file base is `SingleResxFilename` → `LocalizedStrings`).
- **Per-entity resources:** `CustomerString.notr.resx`, `OrderString.tr.resx` (default base from `GetDefaultTargetFile` → `${entity.Name}String`).

## Target Platform

`CodeGenProject.TargetPlatform` controls the target .NET platform for generated code via the `TargetDotNetPlatform` enum (defined in `src/OzzCodeGen/enums.cs`):

| Value | Description |
|---|---|
| `DotNetFramework` | Classic .NET Framework output (default for backward compatibility). |
| `ModernDotNet` | Modern .NET (.NET 6+) output — enables nullable reference type annotations (`?` suffix) and other modern conventions. |

Engines check `Project.TargetPlatform` to adapt generated code. For example, `BaseCSharpEntitySetting<T>.GetTypeName(bool isNullable)` and `MetadataPropertySetting.GetTypeName()` adapt nullable annotations when targeting `ModernDotNet`. The WPF UI exposes this via a **Target Platform** ComboBox in the toolbar.

## Code Engines

| Engine ID | Description | Status |
|---|---|---|
| `CS_Model_Class_Generator` | Generates C# model classes, optional DTOs, `ModelValidator`, `QueryParameters`, and `EnumExtension` using `CSharpModelClassCodeEngine` templates. | ✅ Active |
| `CS_Sqlite_Repository_Generator` | Generates C# SQLite repository classes (`BaseCsDbRepositoryEngine`) with `GetPagedAsync`, `CanDeleteAsync`, `AnyByForeignKey`, `AppendWhere`/`OnAppendingWhere`, `SqliteExtensions` helpers, and `DecimalToIntegerScale` support. | ✅ Active |
| `Wpf_Mvvm_View_ViewModel_Generator` | Generates WPF MVVM Create/Edit/Detail/Collection (`ListVM`) Views, ViewModels, Commands (including paging), Dialog Service, Lookup Services, and reusable XAML styles with `FileGenerationMode`, `ViewFieldMode`, `FormColumnLayout`, and platform-agnostic `InfrastructureFolder`. | ✅ Active |
| `Metadata_Class_Generator` | Generates metadata/validation attribute classes (legacy compatibility path). | ✅ Active |
| `AspNetMvc_Controller_View_Generator` | Generates ASP.NET MVC controllers and Razor views. | ✅ Active |
| `T-Sql_Scripts_Generator` | Generates T-SQL DDL scripts. | ✅ Active |
| `Sqlite_Scripts_Generator` | Generates SQLite DDL scripts. | ✅ Active |
| `Localization_Resource_Generator` | Generates `.resx` resource files from XML vocabularies. | ✅ Active |
| `EF_Technical_Document` | Generates technical documentation from the data model. | ✅ Active |
| `EF_DatabaseFirst_DataLayer` | EF Database-First data layer generation. | ❌ Removed |
| `ObjectiveC_Code_Generator` | Objective-C code generation. | ❌ Removed |
| `Android_Code_Generator` | Android/Java code generation. | ❌ Removed |

### SQL Server storage column settings

- `ColumnDefault` supplies the default expression for a generated column definition. A null or empty value produces no default; it does not currently fall back to `InsertDefault`. The T-SQL generator excludes expressions containing `@` or `select`, and the literal `null`, from DDL defaults.
- `InsertDefault` controls the value used by the generated insert procedure. When set, the corresponding `_Insert` parameter is omitted; leave it empty to accept a parameter, independently of `ColumnDefault`.
- `UniqueIndex` selects columns for the generated composite unique index. `InsertOrUpdateMatch` selects columns for the generated `_InsertOrUpdate` matching condition for a store-generated numeric primary key when inheritance is disabled. Until individually set, each follows the legacy `Unique` setting.

## Migration Note: `CS_Model_Class_Generator` vs `Metadata_Class_Generator`

- Use `CS_Model_Class_Generator` for **new projects**. It is the primary and actively evolved C# model-class generation path.
- Keep `Metadata_Class_Generator` for **existing/legacy projects** that already depend on metadata engine IDs/settings and serialized project compatibility.
- Both engines remain loadable, but migration should be incremental:
  1. Create new outputs with `CS_Model_Class_Generator`.
  2. Keep `Metadata_Class_Generator` enabled for old outputs/settings until manual validation is complete.
  3. Remove legacy engine usage only after save/load and generated output parity checks pass.

## Key Patterns
- Engine IDs and registration: see `src/OzzCodeGen/CodeEngines/EngineTypes.cs` and `GetCodeEngines()` in `src/OzzCodeGen.Wpf/MainWindow.xaml.cs`.
- Model-class primary stack:
  - `src/OzzCodeGen/CodeEngines/CsModelClass/CSharpModelClassCodeEngine.cs`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/BaseModelClassCodeEngine.cs`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/BaseCSharpModelClassTemplate.cs`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/CSharpModelClassTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/CSharpValidatorTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/QueryParametersTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/EnumExtensionTemplate.tt`
- SQLite repository stack:
  - `src/OzzCodeGen/CodeEngines/CsDbRepository/BaseCsDbRepositoryEngine.cs`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/CSharpSqliteRepositoryEngine.cs`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/BaseCSharpSqliteRepositoryTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/BaseCSharpSqliteRepositoryTemplate.part.cs`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteBaseRepositoryTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteBaseRepositoryTemplate.part.cs`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteExtensionsTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteMetadataRepositoryTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteRepositoryTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/CSharpSqliteRepositoryTemplate.part.cs`
- WPF MVVM stack (shared base in `Mvvm/`, WPF-specific in `WpfMvvm/`):
  - `src/OzzCodeGen/CodeEngines/Mvvm/BaseMvvmCodeEngine.cs` (platform-agnostic base)
  - `src/OzzCodeGen/CodeEngines/Mvvm/BaseMvvmEntitySetting.cs`
  - `src/OzzCodeGen/CodeEngines/Mvvm/BaseMvvmPropertySetting.cs`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/WpfMvvmCodeEngine.cs`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/XamlViewTemplate.tt` & `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/CSharpViewTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/XamlStylesTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/WpfViewModelTemplate.tt` & `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/CSharpQueryParamsVmTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/WpfBaseVmTemplate.tt` (base ViewModels & `IIsDirty`)
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/WpfCommandTemplate.tt` & `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/WpfBaseCommandTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/WpfDialogServcTemplate.tt`
  - `src/OzzCodeGen/CodeEngines/WpfMvvm/Templates/CSharpLookupServiceTemplate.tt`
- Metadata compatibility stack:
  - `src/OzzCodeGen/CodeEngines/Metadata/MetadataCodeEngine.cs`
- Project orchestration: see `src/OzzCodeGen/CodeGenProject.cs`.
- Shared enums: see `src/OzzCodeGen/enums.cs` (`TargetDotNetPlatform`, `FileGenerationMode`, `ViewFieldMode`, `FormColumnLayout`).
- Data model serialization and helpers: see `src/OzzCodeGen/DataModel.cs`.
- Model provider implementation (Empty): see `src/OzzCodeGen/Providers/EmptyModel.cs`.
- Vocabulary loading/saving: see `src/OzzLocalization/Vocabularies.cs` and `src/OzzLocalization/Vocabulary.cs`.

## Troubleshooting

### Build Issues
- **Restore fails**: Ensure .NET 10 SDK is installed (`dotnet --version`).
- **NuGet errors**: Clear cache: `dotnet nuget locals all --clear` and retry.

### Runtime Issues
- **Project fails to load**: Check `.OzzGen` file is valid XML. Verify model provider paths are accessible.
- **Model provider refresh fails**: For Empty, ensure `Defaults/` folder exists.
- **Engine output not appearing**: Check `TargetFolder` is accessible. Verify engine template is selected. Review Output window logs.

For deeper developer & AI documentation, see [`.github/copilot-instructions.md`](.github/copilot-instructions.md), [`.github/instructions/code-engine-development-guide.md`](.github/instructions/code-engine-development-guide.md), and [`GEMINI.md`](GEMINI.md).

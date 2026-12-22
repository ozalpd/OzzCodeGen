# OzzCodeGen – AI Coding Instructions

Use this guide to be productive quickly in this repo. Focus on the concrete patterns implemented here (WPF apps + pluggable code-generation engines + XML-serialized models), not generic advice.

## Big Picture
- **Solution:** The repo contains a single solution [OzzCodeGen.sln](OzzCodeGen.sln) with both code generation tooling and vocabulary management. All five projects live under `src/`.
- **Apps:** WPF fronts in [OzzCodeGen.Wpf](src/OzzCodeGen.Wpf) and [OzzLocalization.Wpf](src/OzzLocalization.Wpf). The former loads/edits a `CodeGenProject`, selects `CodeEngines`, and generates artifacts; the latter manages vocabularies.
- **Relationship:** OzzCodeGen is the code generator library with its UI in [OzzCodeGen.Wpf](src/OzzCodeGen.Wpf). [OzzLocalization](src/OzzLocalization) (and [OzzLocalization.Wpf](src/OzzLocalization.Wpf)) is used to create translated strings that OzzCodeGen consumes via its localization/resource engines.
- **Core library:** [OzzCodeGen](src/OzzCodeGen) contains the domain model (`DataModel`, `EntityDefinition`, `BaseProperty`), provider abstractions (`IModelProvider`), and multiple code engines under [CodeEngines](src/OzzCodeGen/CodeEngines).
- **Providers:** An interactive Empty provider lives in [src/OzzCodeGen/Providers](src/OzzCodeGen/Providers). Providers produce a `DataModel` from a source. The EF Database-First provider (`OzzCodeGen.Ef`) has been removed from the solution.
- **Localization:** [OzzLocalization](src/OzzLocalization) handles XML vocabularies (see [Vocabularies.cs](src/OzzLocalization/Vocabularies.cs), [Vocabulary.cs](src/OzzLocalization/Vocabulary.cs)).
- **OzzUtils:** Shared utilities library under [OzzUtils](src/OzzUtils) (e.g., common extensions, helpers such as `FolderPathToNamespace()`, `ToCamelCase()`, `Pluralize()`, and `SavableObject`) consumed by both code generation and localization projects.

## Architectural Patterns
- **Project orchestration:** `CodeGenProject` is the central state holder; engines attach to it and react to changes.
  - See [CodeGenProject.cs](src/OzzCodeGen/CodeGenProject.cs) for the `_codeEngines` list, `GetCodeEngine()`, and `SaveBoundFiles()`.
  - `TargetFolder` is relative to the saved project file; resolved via `TargetSolutionDir` in [CodeGenProject.cs](src/OzzCodeGen/CodeGenProject.cs).
- **Target platform & shared enums:** Shared enums live in [enums.cs](src/OzzCodeGen/enums.cs) (`FileGenerationMode`, `DefinitionType`, `FormColumnLayout`, `TargetDotNetPlatform`, `ViewFieldMode`). `CodeGenProject.TargetPlatform` uses `TargetDotNetPlatform`:
  - `DotNetFramework` – classic .NET Framework output (default for backward compatibility).
  - `ModernDotNet` – modern .NET (.NET 6+) output, enabling nullable reference type annotations and other modern conventions.
  - Engines check `Project.TargetPlatform` to adapt generated code (e.g., `BaseCSharpEntitySetting<T>.GetTypeName(bool isNullable)` and `MetadataPropertySetting.GetTypeName()`).
  - The WPF UI exposes this via a `ComboBox` bound to `{StaticResource TargetPlatformValues}` in [MainWindow.xaml](src/OzzCodeGen.Wpf/MainWindow.xaml).
- **Data model:** `DataModel` is an `ObservableCollection<EntityDefinition>` with move/reorder helpers and XML (de)serialization (see [DataModel.cs](src/OzzCodeGen/DataModel.cs)).
- **Pluggable engines:** Engine IDs are centralized in [EngineTypes.cs](src/OzzCodeGen/CodeEngines/EngineTypes.cs); the WPF UI binds to these IDs and injects engine-specific UIs.
  - Active IDs: `CS_Model_Class_Generator`, `CS_Sqlite_Repository_Generator`, `Wpf_Mvvm_View_ViewModel_Generator`, `Metadata_Class_Generator`, `AspNetMvc_Controller_View_Generator`, `T-Sql_Scripts_Generator`, `Sqlite_Scripts_Generator`, `Localization_Resource_Generator`, `EF_Technical_Document`.
  - `CsModelClass` (`CSharpModelClassCodeEngine`) is the primary C# model-class path; it generates entity classes (`CSharpModelClassTemplate.tt` with `Cloning` and `OnInitilazed` partial hooks), optional DTOs, `ModelValidator` (`CSharpValidatorTemplate.tt`), `EnumExtension` + `EnumValueItem<T>` (`EnumExtensionTemplate.tt`, controlled by `GenerateEnumExtension`, `ExtensionsFolder`/`TargetExtensionsDirectory`, `ExtensionsNamespaceName`, including `DisplayAttribute.Order` sorting via `GetDisplayOrder`/`GetOrderedValues<T>`), and `QueryParameters` (`QueryParametersTemplate.tt`, with `long TotalCount`, localized `PageInfo`/`RecordsInfo`, separate `IsActive` handling, and per-entity derived classes controlled by `GenerateQueryParam`).
  - `WpfMvvmCodeEngine` (extending `BaseMvvmCodeEngine`) generates WPF Create, Edit, **Detail** (read-only), and **Collection (`{Name}ListVM`)** Views (`XamlViewTemplate.tt`, `CSharpViewTemplate.tt`) and ViewModels (`WpfViewModelTemplate.tt`, `WpfBaseVmTemplate.tt` including `IIsDirty.HasErrors`, `CSharpQueryParamsVmTemplate.tt` with `partial void OnReset()`), Commands (`WpfBaseCommandTemplate.tt`, `WpfCommandTemplate.tt` for Create/Edit/Delete/Detail + `PageCommand` Load/PrevPage/NextPage), Dialog Service (`WpfDialogServcTemplate.tt` -> `IWindowDialogService`/`WindowDialogService`), Lookup Services (`CSharpLookupServiceTemplate.tt` for Interface, DesignTime mock with `FillMockData` hook, and RunTime), and reusable styles (`XamlStylesTemplate.tt` in `XamlResourcesFolder`).
  - `WpfMvvmCodeEngine` uses `FileGenerationMode` (`DoNotGenerate`, `SkipManuallyEdited`, `GenerateIfNotExists`, `GenerateAndOverwrite`) per artifact (`GenModeCreateView`, `GenModeEditView`, `GenModeDetailView`, `GenModeCreateVM`, `GenModeEditVM`, `GenModeCollectionVM`, `GenModeCreateCommand`, `GenModeEditCommand`, `GenModeDeleteCommand`, `GenModeDetailCommand`, `GenModeLoadCommand`, `GenModeLookupService`), `ViewFieldMode` (`Exclude`, `Editable`, `ReadOnly`) via `CreateViewMode`/`EditViewMode` (with `IsReadOnlyInCreate`/`IsReadOnlyInEdit` computed and `[XmlIgnore]`/`[JsonIgnore]`), `ShowInCollection`/`ShowInDetail`, and `FormColumnLayout` (`InputColumnLayout`/`DetailColumnLayout`, 1–4 columns).
  - `InfrastructureFolder` is intentionally platform-agnostic so generated MVVM/repository base classes and contracts can be reused by future engines (for example, MAUI) with minimal duplication.
  - Query-parameter search generation distinguishes simple search fields from min/max (date/numeric) range fields, and generated classes rely on extensible `HasAnySearchCriteria()` virtual/override methods with `partial void OnHasAnySearchCriteria()` hooks for custom search detection logic.
  - `CsSqliteRepository` (`CSharpSqliteRepositoryEngine`, deriving from `BaseCsDbRepositoryEngine<SqliteRepositoryPropertySetting>`) generates C# SQLite repository classes (CRUD + lookup + interface signatures) with `GetPagedAsync`, `CanDeleteAsync` (referential integrity check), `AnyByForeignKey`, configurable `CreatedAt`/`UpdatedAt` timestamp columns, `SingleColumnUpdate`, `AutoLoad`, and `DecimalToIntegerScale` property support, generated `UpdateAsync`, `Update{ColumnName}Async`, `DeleteAsync`, `Load*Async`, `GetByPKey`, `GetByUnique`, and per-foreign-key `GetByForeignKey` methods, nullable-key-aware `GetBy*Async` patterns, preload support using lazy-loading repository property names for autoloaded navigation properties, change detection/selective column updates, instance `AppendWhere` shared by SELECT and COUNT queries with `partial void OnAppendingWhere(...)`, `OnInitialized`/`OnLoaded`/`OnCreated`/`OnUpdated` partial hooks, nullable enum handling in parameter writes, DDL/seed/order settings, unique-index awareness, repository-name resolution for `Dto` and `ICollection<>` wrappers, reusable `SqliteExtensions` helpers (`GetDecimalFromInteger`, `GetDecimalFromText`, typed parameter overloads), and generated `DecimalToIntegerScale` structs for entities with decimal columns.
  - For repository autoload generation, only load complex/navigation properties, skip self-references and `ICollection<>` wrappers, and preserve null/empty guards in generated `GetAllAsync` and `GetByPKeyAsync` flows.
  - Storage engine/index generation supports composite indexes through `StorageColumnSetting.CompositeIndexColumns`, `StorageColumnSetting.IsInteger`/`IsText`, and `StorageEntitySetting.GetForeignTables()` (which replaced the `ForeignTables` property); keep parsing/matching logic centralized and preserve original model column casing when generating SQL.
  - SQL Server storage settings separate `UniqueIndex` (composite unique index columns) from `InsertOrUpdateMatch` (stored-procedure matching columns for store-generated numeric primary keys without inheritance); each falls back to `Unique` until explicitly set. `ColumnDefault` supplies the T-SQL column DDL default, while `InsertDefault` controls insert-procedure parameter omission and values. The current `ColumnDefault` getter does not fall back to `InsertDefault` when null; account for this when maintaining compatibility with older settings.
  - Prefer engine-specific entity/property settings instead of generic `EntitySetting` and `PropertySetting` types.
  - Removed engines (return `null` in `GetInstance()`, throw `NotImplementedException` on `OpenFile()`): `EF_DatabaseFirst_DataLayer`, `ObjectiveC_Code_Generator`, `Android_Code_Generator`.
  - The WPF app injects `Project.CurrentCodeEngine.UiControl` into the layout (see `SetTargetProjectUI()` in [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs)).
- **Base class centralization:**
  - `BaseCodeEngine` centralizes lazy cross-engine access to `SqliteStorageCodeEngine` and `TSqlStorageCodeEngine`.
  - `BaseAppInfraCodeEngine` centralizes `InfrastructureFolder`, `InfrastructureNamespaceName`, `BaseClassNamespaceName`, `TargetInfrastructureDirectory`, `HasDifferentFolderForContracts`, `HasDifferentNamespaceForContracts`, `ModelClassCodeEngine`, and `QueryParamNamespaceName`. Use it for app-layer engines that generate shared infrastructure; avoid it for engines that do not (e.g., `CSharpModelClassCodeEngine`, `ResxEngine`, SQL script engines).
  - `BaseCSharpEntitySetting<T>` centralizes nullable type resolution (`GetTypeName`), `ModelClassEntitySetting`, `GenerateQueryParam`, `HasSearchableProperties`, `SearchableProperties`, `SearchableNonRangeProperties`, `SearchableRangeProperties`, and `SearchableSimpleProperties`.
  - `BaseCsDbRepositoryEngine<T>` (`src/OzzCodeGen/CodeEngines/CsDbRepository/`) centralizes repository base class/metadata repository naming and filtered `Entities` behavior; `CSharpSqliteRepositoryEngine` builds on these abstractions. Repository contracts (interfaces) can be generated into a separate folder and namespace from the implementations; keep folder/namespace resolution centralized and consistent across engine settings, templates, and UI.
  - `BaseMvvmCodeEngine`, `BaseMvvmEntitySetting<T>`, `BaseMvvmPropertySetting`, and `IMvvmEntitySetting` (`src/OzzCodeGen/CodeEngines/Mvvm/`) hold platform-agnostic MVVM settings (`ViewFolder`, `ViewModelFolder`, `CommandFolder`, `LookupFolder`, `PutLookupInInfra`, `DesignTimeFolder`, `AppSettingsFolder`, `XamlResourcesFolder`, `ServicesFolder`, `RepoContractNamespaceName`, `RepositoryNamespaceName`, `LocalizationAssemblyName`, `LocalizationNamespaceName`, `UseLocalizedResx`). `WpfMvvmCodeEngine` (`src/OzzCodeGen/CodeEngines/WpfMvvm/`) extends them with WPF-specific templates and UI.
- **Model providers:** Implement `IModelProvider` ([IModelProvider.cs](src/OzzCodeGen/Providers/IModelProvider.cs)), returning/refreshing a `DataModel`.
  - Empty provider discovers `.OzzGen` templates under `Defaults/` and opens an interactive dialog (see [EmptyModel.cs](src/OzzCodeGen/Providers/EmptyModel.cs)).
- **Templates & T4:** Engine templates are `.tt`-backed with `*.part.cs` companions; [OzzCodeGen.csproj](src/OzzCodeGen/OzzCodeGen.csproj) wires `DependentUpon` to keep generated `.cs` files grouped under their `.tt` files.
  - C# model-class templates live under `src/OzzCodeGen/CodeEngines/CsModelClass/Templates/` and share behavior via `BaseCSharpModelClassTemplate` + engine/settings base classes.
  - Keep `QueryParameters` generation support aligned between model-class templates (`QueryParametersTemplate.tt` + `.part.cs`), engine settings, and the model-class WPF UI toggles/namespace-folder configuration; support both base and derived per-entity outputs and use `IsSearchParameter` to control inclusion in generated filtering logic.
  - SQLite repository templates under `src/OzzCodeGen/CodeEngines/CsSqliteRepository/Templates/` build on shared `CsDbRepository` base helpers; prefer shared helper logic in `BaseCSharpSqliteRepositoryTemplate.tt` + `BaseCSharpSqliteRepositoryTemplate.part.cs`, including reusable parameter-writing helpers, `SqliteExtensions`-based nullable/scaled decimal parameter handling, custom/safe value-expression support, type-check helpers, foreign-key navigation helpers, modularized method-generation helpers, timestamp-column handling, consistent partial-hook generation (`OnInitialized`/`OnLoaded`/`OnCreated`/`OnUpdated`/`OnAppendingWhere`), and focused per-template rendering logic.
  - Storage templates under `src/OzzCodeGen/CodeEngines/Storage/Templates/` should keep index generation logic modular and consistent across T-SQL and SQLite outputs, including composite-index support and correct case-insensitive ` Desc` suffix handling for descending index columns.

## Developer Workflows
- **Build:** Uses .NET 10 SDK.
  - Restore and build from any terminal:
    - `dotnet restore OzzCodeGen.sln`
    - `dotnet build OzzCodeGen.sln -c Debug`
  - WPF startup projects: set [OzzCodeGen.Wpf](src/OzzCodeGen.Wpf) or [OzzLocalization.Wpf](src/OzzLocalization.Wpf) as Startup.
- **Run (CodeGen):** Launch `OzzCodeGen.Wpf`. Create/open a project (`*.OzzGen`), pick the Empty Model Provider, then add one or more Engines. Use the Refresh button (`btnRefresh_Click`) to sync the model (see [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs)).
- **Run (Localization):** Launch `OzzLocalization.Wpf` and edit `vocabulary.??.xml` files (default `notr`). See [Vocabularies.cs](src/OzzLocalization/Vocabularies.cs) for naming and `OpenVocabularies()`.
- **Generated outputs:** Engines persist their own settings/files next to the project and write artifacts under `CodeGenProject.TargetFolder` (default `..\Generated Codes`, resolved via `TargetSolutionDir` in [CodeGenProject.cs](src/OzzCodeGen/CodeGenProject.cs)).

### T4 Templates
- `.tt` files use `TextTemplatingFilePreprocessor` in [OzzCodeGen.csproj](src/OzzCodeGen/OzzCodeGen.csproj), which is a **Visual Studio design-time custom tool** (**not** automatically executed by `dotnet build`).
- `dotnet build` compiles the checked-in generated `.cs` companions alongside `*.part.cs`. Whenever a `.tt` file is edited, regenerate its `.cs` companion in Visual Studio (right-click `.tt` file → **Run Custom Tool**).
- Keep reusable logic in `*.part.cs` and base template classes where practical so changes don't unnecessarily require T4 regeneration.
- `MainWindow.DefaultTitle` in [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs) displays the executing assembly version (`Assembly.GetExecutingAssembly().GetName().Version`).

### Quick Start (Localization → ResxEngine)
- Build the solution, then create `vocabulary.notr.xml` in a folder alongside your `.OzzGen` project file (use [OzzLocalization.Wpf](src/OzzLocalization.Wpf)).
- In [OzzCodeGen.Wpf](src/OzzCodeGen.Wpf): create a project, add `Localization_Resource_Generator`, and save the project to establish `TargetSolutionDir`.
- In the engine UI: set `TargetFolder` (default `$"{Project.TargetFolder}\\{Project.Name}.i18n"`) and `VocabularyFolder` relative to the project file.
- `SingleResx` combined output uses `SingleResxFilename` with default value `LocalizedStrings`.
- Choose `SingleResx` for combined resources or per-entity; render to generate `.resx` under `TargetSolutionDir/TargetFolder` (see `src/OzzCodeGen/CodeEngines/Localization/ResxEngine.cs`).

## Engine Lifecycle
- **Instantiation:** `EngineTypes.GetInstance()` creates an engine from its ID; engines store settings in XML files next to the project.
- **Refresh:** When the data model changes, `RefreshFromProject()` is called on each active engine to sync state from the `CodeGenProject`.
- **Template rendering:** Engines expose template selection and rendering via their UI control (`UiControl`). Templates execute with access to the current `DataModel` and engine settings.
- **Output generation:** Rendered output is written to `CodeGenProject.TargetFolder`. Engines control file naming, encoding, and organization.
- **Settings persistence:** Engine state (UI selections, paths, flags) is saved via `SaveToFile()` when the project is saved (see `SaveBoundFiles()` in [CodeGenProject.cs](src/OzzCodeGen/CodeGenProject.cs)).

## XML Serialization Patterns
- **Serialization attributes:** Domain classes (`DataModel`, `EntityDefinition`, `BaseProperty`, `Vocabulary`) use `[XmlRoot]`, `[XmlElement]`, `[XmlAttribute]` for controlled serialization, and concrete engines use `[XmlInclude(typeof(<EntitySetting>))]` for polymorphic `EntitySettings`.
- **Custom logic:** Classes may implement `XmlSerializationHelper` methods or override serialization for nested structures (e.g., `EntityDefinition.Properties` as a collection).
- **Versioning:** Serialized XML is version-agnostic; new optional properties default to their type's default value if missing on deserialization.
- **Round-trip:** Ensure read/write cycles preserve data. Test by saving, closing, and reopening a project to verify no loss.

## Conventions & Integration Points
- **Engine ID-first design:** UI and persistence use engine IDs; adding an engine requires updating `EngineTypes.GetInstance()`, `EngineTypes.OpenFile()` ([EngineTypes.cs](src/OzzCodeGen/CodeEngines/EngineTypes.cs)), and `GetCodeEngines()` ([MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs)) so it appears in the Add Engine dialog.
- **Engine UI contract:** Engines expose a WPF `UserControl` via `UiControl` and an optional settings dialog via `GetSettingsDlgUI()`; the host injects the control (see `SetTargetProjectUI()` in [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs)).
- **Provider UX:** `EmptyModel` uses a WinForms dialog; sets `CodeGenProject.ModelProvider` and feeds `DataModel` back to the project.
- **Serialization:** Project, data model, and vocabularies use XML serializers. Saving a project triggers engine-bound file saves (see `SaveBoundFiles()` in [CodeGenProject.cs](src/OzzCodeGen/CodeGenProject.cs)).
- **Defaults discovery:** The empty provider scans `Defaults/` recursively for `.OzzGen` files; the WPF app prompts for the folder if missing (see `GetDefaultsFolder()` in [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs) and [EmptyModel.cs](src/OzzCodeGen/Providers/EmptyModel.cs)).

## Naming Conventions
- **Base class naming:** Prefix base classes with 'Base' (e.g., `BaseModelClassPropertySetting`, `BaseModelClassCodeEngine`) to group related base classes together in Solution Explorer for improved readability.
- **Language-first template naming:** Template classes use a language-first convention so the target language is immediately obvious and the pattern scales to future languages:
  - `Base{Language}{Purpose}Template` – e.g., `BaseCSharpModelClassTemplate`
  - `{Language}{Purpose}Template` – e.g., `CSharpModelClassTemplate`, `TypeScriptModelClassTemplate`
  - `{Language}{Purpose}ValidatorTemplate` – e.g., `CSharpValidatorTemplate`, `RustValidatorTemplate`
- **Folder and namespace naming:** Prefer folder and namespace names that are as short as possible while still understandable; for example, prefer `CsSqliteRepository` over `CSharpSqliteRepository`. Use `FolderPathToNamespace()` (`OzzUtils`) when converting relative folders to namespaces.
- **Property change notifications:** Use `RaisePropertyChanged(nameof(PropertyName))` rather than string literals in new/updated code.
- **Property names:** Use clear category-style names for helper flags and generated-setting properties, such as `IsSearchParameter`, `IsFractionalNumeric`, and `IsIntegerNumeric`, instead of ambiguous names like `IsDecimalNumeric`.
- **Naming conventions for numeric type helper properties:** Use `IsDecimal` for the C# `decimal` type specifically, `IsFractionalNumeric` for `float`/`double`/`decimal`, `IsIntegerNumeric` for integer types, `IsDouble` for `double`, and `IsFloat` for `float`.
- **Base engine naming:** Use short base engine names for infrastructure-related generation that can apply to C#/TypeScript style languages but should not imply SQL engine applicability. Prefer `BaseAppInfraCodeEngine` for this role.
- **XAML resource naming:** Use generic XAML resource-related names instead of localization/.resx resources; prefer shorter names for clarity.
- **Path and Directory usage:** Use 'Directory' mostly for full target directory paths and 'Path' for full file paths; keep property name as `XamlResourcesFolder`.

## File Generation Mode
- Use `FileGenerationMode` (defined in [enums.cs](src/OzzCodeGen/enums.cs)) across code engines for consistent file generation/overwrite behavior:
  - `DoNotGenerate = 0`
  - `SkipManuallyEdited = 1`
  - `GenerateIfNotExists = 2`
  - `GenerateAndOverwrite = 3`

## Extending This Repo
- **Add a model provider:** Implement `IModelProvider`, wire UI selection, and set `CodeGenProject.ModelProvider`. Provide `SelectSource()` for source picking and `RefreshDataModel()` for schema sync.
- **Add a code engine:** Create a `BaseCodeEngine` subclass with `EngineId`, `ProjectTypeName`, `CreateEntitySetting()`, `DefaultFileName`, `OpenFile()`, `RefreshFromProject()`, `GetTemplateList()`, and a `UiControl` user control under `src/OzzCodeGen/CodeEngines/<Engine>/UI`. Register in [EngineTypes.cs](src/OzzCodeGen/CodeEngines/EngineTypes.cs) and `GetCodeEngines()` in [MainWindow.xaml.cs](src/OzzCodeGen.Wpf/MainWindow.xaml.cs). If the engine needs shared app-layer infrastructure output behavior, derive from `BaseAppInfraCodeEngine` instead of directly from `BaseCodeEngine`.

### Code Engine Essentials
- When adding or substantially modifying a code engine, follow `.github/instructions/code-engine-development-guide.md`.
- Add the engine ID and wire `EngineTypes.GetInstance()`, `EngineTypes.OpenFile()`, and `MainWindow.GetCodeEngines()` so creation, UI selection, and project load all work.
- Prefer engine-specific entity/property settings instead of generic shared setting classes, and add `[XmlInclude(typeof(<YourEntitySetting>))]` on the engine class.
- Keep runtime-only state (`UserControl`, cached selections, computed directories, engine cross-references) marked with `[XmlIgnore]` and `[JsonIgnore]` so project settings round-trip cleanly.
- Expose engine-specific WPF UI through `UiControl`/`GetUiControl()` and rely on the host to inject it into `MainWindow`.
- Implement `GetTemplateList()` explicitly (and initialize `SelectedTemplate` when `CanRender` depends on it) so template selection is clear even when the engine currently has only one effective output path.
- Keep output paths relative to `CodeGenProject.TargetSolutionDir` by using `TargetFolder`/`TargetDirectory` patterns instead of absolute persisted paths.
- For app-language engines that generate shared base/contracts infrastructure, prefer `BaseAppInfraCodeEngine` so `InfrastructureFolder`/`TargetInfrastructureDirectory` behavior stays centralized and consistent.
- For repository engines, build on `CsDbRepository` base classes (`BaseCsDbRepositoryEngine<T>`, `BaseCsDbRepositoryEntitySetting<T>`, `BaseCsDbRepositoryPropertySetting`) and keep contract (interface) generation configurable with separate folder/namespace settings.
- If the engine uses T4 templates, include the `.tt` and generated companions in `src/OzzCodeGen/OzzCodeGen.csproj` with the same `DependentUpon` pattern used by existing engines, and regenerate `.cs` companions via **Run Custom Tool** in Visual Studio after editing `.tt` files.
- For SQLite repository generation, build on `BaseCSharpSqliteRepositoryTemplate` + `CsDbRepository` helpers, centralize parameter/mapping helpers via `SqliteExtensions` (including nullable enum and scaled decimal handling), keep `AppendWhere` + `OnAppendingWhere` shared between SELECT and COUNT queries, and support `CanDeleteAsync`, `AnyByForeignKey`, and autoload navigation guards consistently.
- For storage DDL generation, keep index generation helpers centralized and ensure both MSSQL and SQLite templates support composite-index fields consistently.

## Testing Strategy
- **Manual verification:** Since automated tests are not present, verify changes via the WPF UIs.
- **Key workflows to test:**
  - Create a new project with the Empty Model Provider.
  - Add/remove engines and verify settings persist across save/load.
  - Modify data model and trigger engine refresh; confirm outputs update.
  - Test end-to-end: vocabulary creation → ResxEngine render → `.resx` generation.
  - Edge cases: empty models, large schemas, special characters in names, relative path resolution.
- **Regression checks:** After changes, run both WPF apps and exercise the main use cases in **Quick Start (Localization → ResxEngine)**.

## Troubleshooting
- **Project fails to load:** Check XML format in `.OzzGen` file. Ensure all referenced model provider paths are valid. See `CodeGenProject.OpenFile()`.
- **Model provider refresh fails:** For Empty, ensure `Defaults/` folder exists. Check Output window for detailed errors.
- **Engine output not appearing:** Verify `TargetFolder` resolves to an accessible directory (relative to `TargetSolutionDir`). Check engine's `RefreshFromProject()` and template selection. Review engine-specific logs in Output window.
- **Template generation error:** Inspect `.tt` file for syntax issues. Verify all referenced properties exist on the model. Manually regenerate via **Run Custom Tool** in Visual Studio (`dotnet build` does not run T4 preprocessing).
- **Serialization roundtrip fails:** Compare saved XML with schema expectations. Check for uninitialized collections or nested objects with null defaults.

## Notes
- Tests are not present; rely on manual verification via WPF apps.
- Project files use SDK-style `.csproj` format targeting .NET 10. `OzzCodeGen` and `OzzCodeGen.Wpf` target `net10.0-windows10.0.19041.0`; `OzzLocalization`, `OzzLocalization.Wpf`, and `OzzUtils` target `net10.0-windows`. Assembly metadata (`Version`, `Copyright`, `Company`, `Product`, `Description`) is declared directly in each `.csproj`.
- Current version alignment:
  - `OzzCodeGen` and `OzzCodeGen.Wpf`: `2.3.11`
  - `OzzLocalization` and `OzzLocalization.Wpf`: `2.1.6`
  - `OzzUtils`: `2.0.0`
- Versioning policy:
  - `OzzLocalization` and `OzzLocalization.Wpf` are expected to change infrequently and should normally advance with small monotonic patch increments (for example `2.1.6` -> `2.1.7` -> `2.1.8`) unless there is a real feature-driven or breaking-change reason to change minor or major versions.
- `AspNetMvc` templates have been updated for Bootstrap 5 compatibility, but not all templates have been fully checked yet.
- Existing template code should remain compatible with Font Awesome 4.7.0 until a later modernization pass.
- `OzzCodeGen.Wpf` UI icons use Bootstrap path resources declared in `src/OzzCodeGen/Resources/BootstrapIcons.xaml` (in the `OzzCodeGen` library project). Icon pack: **Bootstrap Icons v1.13.1** (source: https://icons.getbootstrap.com, license: MIT).

## Code Engine Development Guide
For detailed checklists and guidelines on developing code engines, refer to `.github/instructions/code-engine-development-guide.md`. Keep essential stable rules in this document for quick reference.

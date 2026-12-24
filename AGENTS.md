# Agent Guidelines for Imapster

## Project Overview
Imapster is a .NET 10 MAUI email management application that synchronizes with IMAP servers, provides AI-powered email categorization, and enables email organization through a user-friendly desktop interface.

## Build, Lint, and Test Commands

### Build Commands
```bash
dotnet build                          # Build the solution
dotnet build -c Release               # Build in Release mode
dotnet run                            # Run the application
```

### Test Commands
- No unit tests are configured for this project
- Manual testing and QA validation are the primary testing approach
- Run with: `dotnet run` and test features manually

### Linting
- Rely on .NET compiler warnings; project configured with `<NoWarn>1701;1702;MVVMTK0045</NoWarn>`
- Ensure code compiles without warnings
- Use Visual Studio or Rider for IDE-level linting

## Code Style and Conventions

### .NET and Language Version
- Target .NET 10 exclusively
- Use C# 12+ features (primary constructors, records, collection expressions)
- Enable nullable reference types (`<Nullable>enable</Nullable>`)
- Use `LangVersion>preview</LangVersion>` for MVVM Toolkit features

### Imports and Namespace Organization
- Use explicit `using` statements in files (no reliance solely on GlobalUsings.cs)
- Group imports: external packages first, then project namespaces
- Follow alphabetical order within groups
- Example:
  ```csharp
  using CommunityToolkit.Maui.Extensions;
  using Imapster.Repositories;
  using Imapster.Services;
  using Microsoft.Extensions.Logging;
  ```

### Naming Conventions
- **Classes/Interfaces**: PascalCase (e.g., `MainViewModel`, `IEmailRepository`)
- **Methods/Properties**: PascalCase (e.g., `LoadEmailsAsync`, `SelectedFolder`)
- **Local variables/parameters**: camelCase (e.g., `email`, `accountId`)
- **Private fields**: camelCase (e.g., `_logger`, `_folderRepository`)
- **Constants**: PascalCase (e.g., `DbPath`)
- **Async methods**: Suffix with `Async` (e.g., `ConnectAsync`, `SyncEmailsAsync`)
- **Interfaces**: Prefix with `I` (e.g., `IImapSyncService`, `IEmailRepository`)

### Code Organization
- Keep methods focused and concise (< 50 lines preferred)
- Place property declarations before method declarations
- Group related functionality together
- Use explicit namespace declarations (`namespace Imapster.ViewModels;`)

### Comments and Documentation
- Add comments only for complex logic or non-obvious behavior
- Avoid redundant comments that restate the code
- Use `///` XML documentation for public APIs
- Prefer self-documenting code through naming

### Error Handling
- Wrap service calls in try-catch blocks
- Log exceptions using `ILogger<T>` from Microsoft.Extensions.Logging
- Display user-friendly error messages via `DisplayAlertAsync()`
- Example:
  ```csharp
  try
  {
      await _imapSyncService.ConnectAsync(SelectedAccount);
  }
  catch (Exception ex)
  {
      _logger.LogError(ex, "Failed to connect to IMAP server");
      await DisplayAlertAsync("Error", "Connection failed", "OK");
  }
  ```

### Async/Await Usage
- All I/O operations (IMAP, network, database) must be asynchronous
- Use `async Task` for fire-and-forget operations
- Use `async Task<T>` for operations that return a value
- Avoid `.Result` or `.Wait()` to prevent deadlocks
- Use `ConfigureAwait(false)` for non-UI operations
- Use `MainThread.InvokeOnMainThreadAsync()` for UI updates

### .NET 10 MAUI API Updates
- **Animation Methods**: Use async versions (e.g., `FadeToAsync`) instead of obsolete synchronous methods like `FadeTo`
- **Application.Current.MainPage**: Obsolete. Use `Application.Current?.Windows[0].Page` instead
- **DisplayAlert()**: Use the async version `DisplayAlertAsync()` for non-blocking dialog operations
- **Always await** `DisplayAlertAsync()` calls to ensure proper async handling

## Architecture and Patterns

### MVVM Pattern
- **Views**: XAML files in `Views/` folder with minimal code-behind
- **ViewModels**: Classes in `ViewModels/` folder using CommunityToolkit.MVVM
- **Models**: Data classes (ViewModels used as models in this project)
- **Services**: Business logic in `Services/` folder
- **Repositories**: Data access in `Repositories/` folder with interfaces

### ViewModel Implementation
- Use `public partial class ViewModelName : ObservableObject`
- ✅ **CORRECT**: Use `[ObservableProperty]` on `public partial` auto-implemented properties only:
  ```csharp
  [ObservableProperty]
  public partial bool IsBusy { get; set; }
  ```
  The source generator creates a private backing field `_isBusy` automatically.
- ❌ **WRONG** (triggers MVVMTK0042): Never use `[ObservableProperty]` on private fields:
  ```csharp
  // DON'T DO THIS - triggers MVVMTK0042
  [ObservableProperty]
  private bool _isBusy;  // ❌
  ```
- ⚠️ **MVVMTK0042 Prevention**: The `[ObservableProperty]` attribute MUST only be applied to `public partial` auto-implemented properties (`{ get; set; }`). Never apply it to:
  - Private fields (e.g., `private bool _isBusy`)
  - Existing properties with manual backing fields
  - Non-partial classes
  - Properties without `{ get; set; }` accessors
- Use `[RelayCommand]` for command implementations
- Example:
  ```csharp
  public partial class EmailViewModel : ObservableObject
  {
      [ObservableProperty]
      public partial bool IsBusy { get; set; }

      [RelayCommand]
      private async Task LoadAsync() { }
  }
  ```

### Dependency Injection
- Register all services, repositories, and ViewModels in `MauiProgram.cs`
- Use constructor injection in ViewModels and Services
- Example pattern:
  ```csharp
  builder.Services
      .AddTransient<MainPage>()
      .AddTransient<MainViewModel>()
      .AddSingleton<IImapSyncService, ImapSyncService>()
      .AddSingleton<IEmailRepository, EmailRepository>();
  ```

### XAML Guidelines
- Use declarative XAML for all UI definitions
- Minimize code-behind; prefer data binding with `{Binding}`
- Use XAML converters from `Converters/` folder for value transformations
- Define reusable styles in `Resources/Styles/Styles.xaml`
- Define color constants in `Resources/Styles/Colors.xaml`
- Use `{StaticResource}` for static converters
- Use `Mode=OneTime` for properties that don't change after initial binding
- Use `Mode=TwoWay` for user input controls

### Data Binding and Commands
- Bind to commands via `Command="{Binding CommandName}"`
- Pass parameters using `CommandParameter="{Binding .}"`
- Use `ObservableCollection<T>` for collections that need UI updates

### Localization
- All user-visible text must be externalized to resource files
- Resource files in `Resources/Languages/AppResources.resx`
- In XAML, use `{lang:Text ResourceKey}` extension
- Resource keys follow PascalCase naming convention
- Supported languages: English and Dutch

## Project Structure
```
src/Imapster/
├── ContentViews/      # Reusable custom UI components (e.g., DataGridView)
├── Converters/        # XAML value converters for data binding
├── Popups/            # Popup dialogs and modals
├── Repositories/      # Data access layer with interfaces
├── Resources/
│   ├── Languages/     # Localization resource files (AppResources.resx)
│   └── Styles/        # XAML style definitions (Colors.xaml, Styles.xaml)
├── Services/          # Business logic and external service integrations
├── ViewModels/        # MVVM ViewModel classes
└── Views/             # MAUI Content Pages (UI layer)
```

### Control Usage
- **CollectionView**: For displaying collections (preferred over ListView)
- **Border**: For framed content (preferred over Frame)
- **Custom Controls**: Place in `ContentViews/` folder
- Use `HorizontalStackLayout` and `VerticalStackLayout` instead of StackLayout when possible
- Use `Grid` for complex layouts with multiple rows/columns

## Testing
- No unit tests are required for this .NET MAUI project
- Manual testing and QA validation are the primary testing approach

## Git and Version Control
- Repository: https://github.com/crwsolutions/imapster
- Main branch: `main`
- Commit messages should be clear and descriptive
- Follow conventional commits when applicable

## Common Patterns

### MainViewModel Pattern
- Manages account selection and connection state
- Coordinates folder and email list display
- Handles search and filtering operations
- Contains commands for user interactions (Connect, Disconnect, Refresh, etc.)
- Tracks IsBusy state for UI feedback

### Service Implementation
- Implement `IServiceName` interface with `ServiceName` class
- All I/O operations must be async using `async/await`
- Use `ILogger<T>` for logging
- Handle exceptions gracefully with user-friendly messages

### Repository Implementation
- Implement `IRepositoryName` interface
- Use Dapper for database queries
- All database operations must be async
- Use transactions for bulk operations

### Popups

Follow the **net-maui-popups** skill for all popup and snackbar implementation patterns.

## MCP Servers and Runtime Inspection

### Maui DevFlow MCP
- The `maui-devflow` MCP server (configured in `.alta/mcp.json`) provides live MAUI tools: app info, navigation, gestures, scrolling, waiting, screenshots and more.
- Discover tools with `alta mcp tool search --server maui-devflow --query <words>` and activate a single tool on demand with `alta mcp activate maui-devflow/<tool>`.
- Prefer these tools for runtime and visual validation (layout, rendering, gestures, screenshots) instead of asking the user to run the app and describe what they see.

### Running the app in the background
- Never run the app with a blocking foreground command such as `dotnet run`; that hangs the session.
- Build first (`dotnet build`), then start the app in the background without waiting for output, e.g. on Windows:
  ```powershell
  Start-Process "src\Imapster.HtmlViewer.Demo\bin\Debug\net11.0-windows10.0.19041.0\win-x64\Imapster.HtmlViewer.Demo.exe"
  ```
- Inspect the running window with the maui-devflow tools, and stop the process when done (`Stop-Process -Name Imapster.HtmlViewer.Demo`).

### HTML viewer bug reports
- When reporting an HTML rendering bug, drop the reproduction markup into `src/Imapster.HtmlViewer.Demo/showcase.html`; the demo app loads that file at startup (it walks up from the output folder to find it, falling back to a built-in sample).
- Then inspect the rendering yourself: build the demo, start it in the background, and take screenshots / interact with the maui-devflow tools. Do not ask the user to run the app.

## Additional Notes
- This application is primarily a desktop email management tool
- Platform-specific code should use conditional compilation or platform handlers
- Always test across supported platforms before committing
- Keep performance in mind when loading and displaying large email lists
- Use `ConfigureAwait(false)` for background operations to improve performance
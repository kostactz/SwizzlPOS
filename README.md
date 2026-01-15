**Swizzl POS**

**Swizzl POS** is a Windows desktop point-of-sale / customer-loyalty UI used by store staff to manage customer accounts, process transactions, redeem points, and print receipts. This repository contains the WPF front-end application that integrates with a remote Customer Loyalty REST API.

**Key Features**
- Customer search & creation
- Transaction creation (sell goods, apply loyalty points)
- Print support for thermal printers (multiple services)
- REST API integration with session/token handling
- Localization (English + Greek resources present)

**Quick Facts**
- UI: WPF (MahApps.Metro + MaterialDesign integration)
- Target framework: .NET Framework 4.7.2 ([Swizzl POS.csproj](Swizzl%20POS/Swizzl%20POS.csproj#L1))
- Solution: [Swizzl POS.sln](Swizzl%20POS.sln#L1)

**Note:** This is a legacy project originally developed in 2018 and is no longer maintained.

![Screenshot](tmp_docs/Screenshot_1.jpg)


Getting Started
---------------

Prerequisites
- Windows 10 / 8 / 7 (WPF desktop application)
- Visual Studio 2017/2019/2022 (recommended) or MSBuild tooling
- .NET Framework 4.7.2 (project bootstrapper is set in the csproj)
- NuGet (packages restored automatically by Visual Studio)

Build & Run (Windows)
1. Open the solution file in Visual Studio: `Swizzl POS.sln`.
2. Restore NuGet packages (Visual Studio will typically do this automatically). Command-line option:

```powershell
nuget restore "Swizzl POS.sln"
msbuild "Swizzl POS.sln" /p:Configuration=Release
```

3. Set `Swizzl POS` as the startup project and run (F5) or execute the built EXE from `bin\Debug` or `bin\Release`.

Notes about non-Windows platforms
- This is a WPF application and requires Windows to run. Running on Linux/macOS is not supported out-of-the-box. Options:
	- Run inside a Windows VM or container.
	- Port UI to a cross-platform UI framework (e.g., Avalonia) — non-trivial.

Architecture & Important Implementation Notes
-------------------------------------------
- The UI is implemented with WPF pages under `Views/`. `MainWindow` launches `Views.MainView`.
- Domain models live under `Models/` (e.g., `Customer`, `Transaction`, `Good`).
- API integration is implemented in `Utils/API/APIClient.cs`. It constructs HTTP requests against the configured API URL/endpoint (see `Settings`/`RuntimeSettings`) and handles session tokens, basic error-wrapping, and JSON (Newtonsoft.Json).
- Printing support is implemented in `Utils/Print/Thermal/` with platform-specific printer helpers.
- Localized resources live in `Properties/` (`Strings.resx`, `Strings.el-GR.resx`) and `Resources/`.

Architecture (MVVM)
------------------
- The application follows an MVVM pattern: Views are XAML pages under `Views/`, and each view wires a corresponding ViewModel (many ViewModel classes are implemented in the same `*.xaml.cs` files). Example: `Views/MainView.xaml.cs` creates a `MainViewModel` and sets `DataContext` (`Swizzl POS/Views/MainView.xaml.cs`).
- ViewModels implement `INotifyPropertyChanged` and expose observable collections and properties for binding. Examples: `SearchCustomerViewModel`, `SettingsViewModel`, `LastTransactionsViewModel` (`Swizzl POS/Views/*.xaml.cs`).
- Some logic lives in code-behind for view-specific actions (dialogs, navigation). The project is not a strict separation-by-folder MVVM (ViewModels live alongside Views), but data-binding and command-style patterns are used throughout.

API Access & Configuration
--------------------------
- API requests are performed by `Utils/API/APIClient.cs`. The client builds request URLs from `Settings.ApiUrl`, `Settings.ApiEndpoint`, and the model's `URI`.
- Session tokens: `RuntimeSettings.APISessionToken` is added to request headers (`HTTP_HEADER_NAME_TOKEN`) when present. On HTTP 401/403 the client calls `RuntimeSettings.ReloadToken()` to attempt re-login and retries the request.
	- `RuntimeSettings.ReloadToken()` re-posts credentials stored in `RuntimeSettings.Username`/`Password` using the `Login` model to obtain a session token (`Swizzl POS/Utils/RuntimeSettings.cs`).
- Settings persistence: `Utils/Settings` loads and saves configuration from the application settings (`Properties.Settings.Default`) — including `API_URL`, `API_KEY`, and `API_ENDPOINT` which are editable from the `Settings` UI (`Swizzl POS/Utils/Settings.cs`, `Swizzl POS/Views/SettingsView.xaml.cs`).
- POST payloads: `APIClient` serializes model objects with `Newtonsoft.Json` and, when required, wraps them in a `resource` wrapper before sending. The client also parses API-specific wrappers when reading responses.

Security Considerations
-----------------------
- API key storage: `Settings.ApiKey` is persisted via `Properties.Settings.Default` (user settings). Treat this as sensitive — do not store production secrets in source-controlled user settings.
- Credentials in memory: `RuntimeSettings` stores `Username` and `Password` in static properties used to reload tokens. Passwords are kept in memory (plaintext) while the application runs — this is convenient but a security risk.
- Session tokens: `APISessionToken` is stored in-memory and injected into HTTP headers for authenticated API calls. Tokens are not encrypted on disk by default.
- TLS & certificates: `APIClient` explicitly configures `ServicePointManager.SecurityProtocol` to allow modern TLS versions and historically also Ssl3. There is a commented hook to accept all certificates — do not enable this in production as it disables certificate validation (`Swizzl POS/Utils/API/APIClient.cs`).
- App signing: the project references an assembly originator key file (`liningrid.pfx`) in the csproj for signing; private keys must be kept secure and not committed for public use (`Swizzl POS/Swizzl POS.csproj`).



Configuration
-------------
- Application-level settings are in `App.config` and runtime helpers under `Utils/` (e.g., `RuntimeSettings`, `Settings`).
- The API client references `Settings.ApiUrl`, `Settings.ApiEndpoint`, and `Settings.ApiKey` when building requests. To point the app at a test API, set those values via `App.config` or the runtime settings UI (if present).

Security & Certificates
-----------------------
- The project must include a signing key (`liningrid.pfx`), as referenced by the csproj.
- `APIClient` configures TLS protocols and has a (commented) hook for accepting all certificates. Do not enable insecure certificate validation in production.

Dependencies (selected)
- MahApps.Metro, MaterialDesignThemes, Newtonsoft.Json, RestSharp (older versions are referenced via `packages.config` and the csproj). See `packages.config` and the `packages/` folder for exact versions.

Troubleshooting
---------------
- Build errors about missing NuGet packages: restore packages or use Visual Studio to automatically restore.
- Runtime errors for API calls: check `Settings.ApiUrl` / `Settings.ApiEndpoint` and ensure the API server is reachable. The repository contains API specification under [API/API_SPEC.md](API/API_SPEC.md).

Development Tips
----------------
- For UI changes, edit XAML under `Views/` and implement code-behind under `Views/*.xaml.cs`.
- For API contract changes, update model classes under `Models/` and corresponding serialization logic in `Utils/API`.
- Printing logic is centralized under `Utils/Print/Thermal/` — add new printer service classes there if needed.

Contribution
------------
- Fork, create a feature branch, and open a pull request. Provide a short description of the change and which areas (UI/API/Print) are affected.

License & Contact
-----------------
- License: MIT License — see [LICENSE](LICENSE) for full text.
- Copyright (c) 2026
- For questions about the API contract, see `API/API_SPEC.md` and `Utils/API/APIClient.cs`.

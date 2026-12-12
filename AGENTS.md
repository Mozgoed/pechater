# Repository Guidelines

## Project Structure & Module Organization

This is a C# Windows Forms application (`.NET Framework 4.0`) with the following structure:

```
pechater/
├── pechater.sln           # Visual Studio solution
├── pechater.csproj        # Project file (MSBuild)
├── Program.cs             # Entry point
├── Form1.cs               # Main form logic
├── Form1.Designer.cs      # Designer-generated UI code
├── Form1.resx             # Form resources
├── icon.ico / icon.png    # Application icons
├── Properties/
│   ├── AssemblyInfo.cs    # Assembly metadata
│   ├── Resources.resx     # Application resources
│   ├── Resources.Designer.cs
│   ├── Settings.settings  # User settings
│   └── Settings.Designer.cs
├── bin/                   # Build output (Debug/Release)
└── obj/                   # Build intermediates
```

## Build, Test, and Development Commands

| Command | Description |
|---------|-------------|
| `msbuild pechater.sln` | Build the solution (Debug by default) |
| `msbuild pechater.sln /p:Configuration=Release` | Build Release configuration |
| `devenv pechater.sln` | Open in Visual Studio |
| `pechater.exe` | Run from `bin/Debug/` or `bin/Release/` |

No automated test framework is configured.

## Coding Style & Naming Conventions

- **Language**: C# 7.0+ (compatible with .NET Framework 4.0)
- **Indentation**: 4 spaces (Visual Studio default)
- **Naming**:
  - Classes/Methods/Properties: `PascalCase`
  - Fields/Variables: `camelCase`
  - Constants: `UPPER_SNAKE_CASE`
  - Namespaces: lowercase (`pechater`)
- **Formatting**: Follow Visual Studio default C# formatting (`.editorconfig` not present)
- **Designer files**: Do not edit `*.Designer.cs` manually; use the Windows Forms Designer

## Testing Guidelines

No unit test project or testing framework is currently configured. If adding tests:
- Create a separate test project (e.g., `pechater.Tests`)
- Use MSTest, NUnit, or xUnit compatible with .NET Framework 4.0
- Place tests under a `Tests/` directory

## Commit & Pull Request Guidelines

- **Commit messages**: Use imperative mood ("Add feature", "Fix bug")
- **Scope**: Keep commits focused on a single logical change
- **Branching**: Work on feature branches off `main`/`master`
- **PR requirements**: 
  - Clear description of changes
  - Reference related issues
  - Screenshots for UI changes
  - Build must pass (`msbuild` succeeds)

## Security & Configuration Tips

- **Secrets**: Never commit connection strings, API keys, or credentials
- **Settings**: Use `Properties/Settings.settings` for user-scoped configuration
- **Resources**: Embedded via `.resx` files; avoid hardcoded file paths
- **Target Framework**: Locked to .NET Framework 4.0 — avoid newer APIs without polyfills

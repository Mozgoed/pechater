# Repository Guidelines

## Project Structure & Module Organization

This is a C# Windows Forms application (`.NET Framework 4.8`) with the following structure:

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

CI uses Microsoft.NETFramework.ReferenceAssemblies.net48. For local builds install the .NET Framework 4.8 Developer Pack.

## Coding Style & Naming Conventions

- **Language**: C# 7.0+ (compatible with .NET Framework 4.8)
- **Indentation**: 4 spaces (Visual Studio default)
- **Naming**:
  - Classes/Methods/Properties: `PascalCase`
  - Fields/Variables: `camelCase`
  - Constants: `UPPER_SNAKE_CASE`
  - Namespaces: lowercase (`pechater`)
- **Formatting**: Follow Visual Studio default C# formatting (`.editorconfig` not present)
- **Designer files**: Do not edit `*.Designer.cs` manually; use the Windows Forms Designer

## Testing Guidelines

The solution includes the noninteractive console test project `pechater.Tests`.
After building, run `pechater.Tests\bin\Debug\pechater.Tests.exe` or its Release equivalent.
A nonzero exit code indicates failure.

## Commit & Pull Request Guidelines

- **Commit messages**: Use imperative mood ("Add feature", "Fix bug")
- **Scope**: Keep commits focused on a single logical change
- **Branching**: Start feature branches from `develop` and merge back into it. Check Debug and Release before promoting `develop` to `main`. Every push to `main` publishes a release after tests pass.
- **PR requirements**: 
  - Clear description of changes
  - Reference related issues
  - Screenshots for UI changes
  - Build must pass (`msbuild` succeeds)

## Security & Configuration Tips

- **Secrets**: Never commit connection strings, API keys, or credentials
- **Settings**: Use `Properties/Settings.settings` for user-scoped configuration
- **Resources**: Embedded via `.resx` files; avoid hardcoded file paths
- **Target Framework**: .NET Framework 4.8, AnyCPU. Keep the application distributable as a single executable.

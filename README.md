# Data

This repository contains project files extracted from `Data.zip`, including:

- **Demo/GenericLibrary** — A generic C# class library with security helper utilities
- **Demo/GenericSolution** — A solution using Entity Framework 5.0.0

## Structure

```
Data/
├── Demo/
│   ├── GenericLibrary/      # Reusable C# library
│   └── GenericSolution/     # Main solution with NuGet packages
└── .gitignore
```

## Excluded from version control

The `.gitignore` excludes:

- `bin/` and `obj/` build output directories
- `packages/` (NuGet packages)
- `$RECYCLE.BIN/` (Windows recycle bin data)
- IDE/editor files (`.vs/`, `.idea/`, `.user`, `.suo`)
- Compiled binaries (`.dll`, `.exe`, `.pdb`)

## Tech Stack

- C# / .NET Framework
- Entity Framework 5.0.0
- Visual Studio 2012+ (`.sln` files reference v11)

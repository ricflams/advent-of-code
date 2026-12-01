# CLAUDE.md

Richard's Advent of Code solutions in C# (.NET 10), plus a few in Rust under `rust/`.

## No AI inside VS Code

Richard writes this code with no AI help in the editor: no Copilot, no chat panels, no inline or ghost-text completions, no AI-ranked suggestions. Plain IntelliSense member completion is fine.

This is enforced by the repo itself, not by a VS Code profile:

- `.vscode/settings.json` switches the AI features off. Workspace settings override user settings, so it holds in any profile. Keep the AI block in that file intact.
- AI extensions are disabled for this folder in VS Code (Extensions view → right-click → **Disable (Workspace)**): IntelliCode for C# Dev Kit, Claude Code, Amp. That state lives in VS Code, not in the repo, so it has to be repeated on another machine. Check new extensions for AI features and disable them the same way.

## What Claude is used for here

Claude Code (in a terminal, outside VS Code) is fine for tooling, never for puzzles:

- Yes: system and toolchain problems, the VS Code setup, build and project configuration (for example moving the projects from .NET 8 to 10), test and debug setup.
- No: puzzle solutions and the code that serves them. Don't write, fix, complete or hint at solution code, including helpers like `LinearEquations`, unless Richard explicitly asks for that specific thing.

## VS Code setup: standard, not custom

Richard has used Visual Studio for 25 years. Prefer the standard setup over homemade config:

- C# Dev Kit, plus Microsoft's Visual Studio Keymap extension: F5 debug, Ctrl+F5 run, F9 breakpoint, F10/F11 step, Ctrl+Shift+B build.
- The repo holds no VS Code config except the AI block in `.vscode/settings.json`. No `launch.json`, `tasks.json` or `extensions.json`. Everything else is global, in the user settings (synced with Settings Sync) and shared by all of Richard's repos:
  - Ctrl+Shift+B: a user task (`~/.config/Code/User/tasks.json`) runs `dotnet build` in the open folder.
  - F5 / Ctrl+F5: C# Dev Kit's own "C#: <project>" entries in the Run and Debug list; VS Code remembers the chosen one per folder.
  - Program output goes to the terminal (user setting `csharp.debug.console`).
- Keep exactly one `.sln` (the root `AdventOfCode.sln`), so `dotnet build` and C# Dev Kit pick it without asking.
- C# extensions: C# Dev Kit and the C# extension do everything. Don't add older C# helper extensions or packs that duplicate them (test explorers, NuGet managers, class templates); they were removed on 2026-12-01 because they cluttered the UI.
- Tests: Test Explorer (beaker icon) and the ▶ icons next to tests.

## Toolchain

- .NET 10 SDK from Ubuntu's archive (`apt install dotnet-sdk-10.0`), at `/usr/lib/dotnet`. Both projects target `net10.0`.
- Build: `dotnet build AdventOfCode.sln`. Tests: `dotnet test AdventOfCode.sln` (xunit).
- `*.sessioncookie` files hold the adventofcode.com login cookie. They are git-ignored; never commit or print them.

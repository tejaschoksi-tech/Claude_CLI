# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a simple console-based calculator application built with .NET 8 (C#). The entire application logic is contained in a single file (`Program.cs`) with a basic menu-driven interface for arithmetic operations.

## Build and Run Commands

**Build the project:**
```bash
dotnet build
```

**Run the application:**
```bash
dotnet run
```

**Build for release:**
```bash
dotnet build -c Release
```

**Run release build:**
```bash
dotnet run -c Release
```

**Clean build artifacts:**
```bash
dotnet clean
```

## Architecture

This is a single-file console application with the following structure:

- **Program.cs**: Contains the entire application logic
  - `Main()`: Entry point with a while loop handling the menu system and operation dispatch
  - `ReadNumber()`: Helper method for parsing user input to doubles

The application uses a switch statement to handle operation selection (addition, subtraction, multiplication, division) and includes basic input validation and division-by-zero checking.

## Code Conventions

- Target framework: .NET 8 (`net8.0`)
- Nullable reference types are enabled
- Implicit usings are enabled

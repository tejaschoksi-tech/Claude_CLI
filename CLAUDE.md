# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a console-based calculator application built with .NET 8 (C#) that demonstrates TDD principles. The project includes both a console UI and a separate `Calculator` class with comprehensive xUnit test coverage.

## Build and Run Commands

**Build the project:**
```bash
dotnet build
```

**Run the application:**
```bash
dotnet run
```

**Run tests:**
```bash
dotnet test
```

**Run tests with detailed output:**
```bash
dotnet test --verbosity normal
```

**Run tests with coverage:**
```bash
dotnet test /p:CollectCoverage=true
```

**Build for release:**
```bash
dotnet build -c Release
```

**Clean build artifacts:**
```bash
dotnet clean
```

## Architecture

The codebase is split into two projects:

### Main Application (`Claude_CLI.csproj` - .NET 8)
- **Program.cs**: Console UI with menu-driven interface
  - `Main()`: Entry point with while loop for menu system and operation dispatch
  - `ReadNumber()`: Helper method for parsing user input to doubles
  - Switch statement for operation selection (addition, subtraction, multiplication, division)
  - Includes input validation, division-by-zero checking, and operation history tracking

- **Calculator.cs**: Core calculator logic (TDD-designed)
  - `Add(double a, double b)`: Addition operation
  - Following TDD principles - methods documented to throw NotImplementedException until tests are written

### Test Project (`Claude_CLI.Tests.csproj` - .NET 9)
- **CalculatorAdditionTests.cs**: Comprehensive xUnit tests for `Calculator.Add()` method
  - 18 test cases organized by category (basic functionality, negative numbers, zero/identity, commutative property, boundary/precision)
  - Uses `[Fact]` and `[Theory]` attributes with `[InlineData]` for parameterized tests
  - Follows AAA pattern (Arrange, Act, Assert)

The test project references the main project and uses xUnit with Visual Studio test runner and coverlet for code coverage.

## Code Conventions

- Main project: .NET 8 (`net8.0`)
- Test project: .NET 9 (`net9.0`)
- Nullable reference types are enabled
- Implicit usings are enabled
- XML documentation comments on public methods
- Test methods use descriptive names following pattern: `MethodName_Scenario_ExpectedResult`

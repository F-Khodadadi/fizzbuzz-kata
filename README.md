# FizzBuzz Kata

![Build](https://github.com/F-Khodadadi/fizzbuzz-kata/actions/workflows/build.yml/badge.svg)

A C# implementation of the classic FizzBuzz kata built using Test-Driven Development (TDD).

The solution demonstrates both the classic FizzBuzz implementation and a configurable rule-based solution designed to support arbitrary substitution rules while maintaining a clean separation of concerns.

---

## Solution Structure

```
FizzBuzz-Kata
│
├── FizzBuzz
│   ├── FizzBuzzGenerator.cs
│   ├── RuleBasedGenerator.cs
│   └── SubstitutionRule.cs
│
├── FizzBuzz.Console
│   └── Program.cs
│
└── FizzBuzz.Tests
    ├── FizzBuzzGeneratorTests.cs
    └── RuleBasedGeneratorTests.cs
```

---

## Architecture

The solution is split into three projects, each with a single responsibility.

### FizzBuzz

A class library containing the business logic.

It contains:

- `FizzBuzzGenerator` – the classic FizzBuzz implementation.
- `RuleBasedGenerator` – a configurable implementation supporting arbitrary substitution rules.
- `SubstitutionRule` – represents a single divisor-to-word mapping.

Keeping the logic in a class library makes it reusable, independently testable and easy to host in different applications.

### FizzBuzz.Tests

An xUnit test project verifying both implementations.

### FizzBuzz.Console

A lightweight console application used only to demonstrate the output.

The console application references the class library and contains no business logic.

---

## Part One

Generate numbers from **1** to **n**.

Rules

- Multiples of 3 → Fizz
- Multiples of 5 → Buzz
- Multiples of both → FizzBuzz

Example

```
1
2
Fizz
4
Buzz
Fizz
...
FizzBuzz
```

---

## Part Two

Generalise the solution so that substitution rules are configurable.

Example rules

| Divisor | Word |
|---------:|------|
| 2 | Foo |
| 3 | Bar |
| 4 | Baz |

Example

```
12 → FooBarBaz
```

Rules are automatically sorted by divisor before execution, ensuring deterministic output regardless of the order in which they are supplied.

---

## Technologies

- .NET 10
- C#
- xUnit
- Rider
- Git
- GitHub Actions

---

## Running

```bash
dotnet build
dotnet test
```

---

## Design Decisions

The implementation begins with the classic FizzBuzz kata before being refactored into a configurable rule engine.

Instead of embedding substitution rules directly inside the algorithm, the `RuleBasedGenerator` receives a collection of `SubstitutionRule` objects and applies them dynamically.

This approach:

- keeps business rules separate from the algorithm
- makes the solution easy to extend
- keeps the implementation independently testable
- follows the Open/Closed Principle by allowing new rules to be added without changing the generator itself
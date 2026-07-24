# FizzBuzz Kata

A C# implementation of the classic FizzBuzz kata built using Test-Driven Development (TDD).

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

## Part One

Generate numbers from 1 to n.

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

## Part Two

Generalise the solution so that substitution rules are configurable.

Example rules

| Divisor | Word |
|---------:|------|
| 2 | Foo |
| 3 | Bar |
| 4 | Baz |

Example output

```
12 -> FooBarBaz
```

The rules are sorted by divisor before execution, ensuring the output order is deterministic regardless of the order in which the rules are supplied.

## Technologies

- .NET 10
- C#
- xUnit
- Rider
- Git
- GitHub Actions

## Running

```bash
dotnet build
dotnet test
```

## Design

The solution evolves from a simple FizzBuzz implementation to a configurable rule engine.

Instead of hard-coding substitution rules into the algorithm, the generator receives a collection of rules and applies them dynamically. This keeps the implementation open for extension while avoiding modifications to the core algorithm.
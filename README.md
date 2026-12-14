# Bulls and Cows

A C# console application in which the computer tries to guess a number chosen by the player. The game uses candidate filtering and optimized guessing strategies to find the hidden number using the player's feedback.

## Overview

**Bulls and Cows** is a number-guessing game where the player thinks of a secret number and the computer attempts to discover it.

At the beginning of each game, the player chooses the number of digits (from 1 to 6). The secret number must contain unique digits and cannot start with zero.

After every guess, the player provides feedback:

- **Bulls** – the number of correct digits in the correct positions.
- **Cows** – the number of correct digits in the wrong positions.

The computer uses this feedback to eliminate impossible candidates and calculate its next guess.

## Features

- Supports secret numbers from **1 to 6 digits**.
- Generates all valid numbers for the selected length.
- Uses unique digits and does not allow leading zeros.
- Validates player input and feedback.
- Filters possible numbers after every response.
- Selects guesses using specialized optimization strategies.
- Allows the player to start a new game without restarting the application.

## How It Works

The application follows an iterative guessing process:

1. The player selects the length of the secret number.
2. The application generates all valid numbers of that length.
3. An optimization strategy selects the computer's first guess.
4. The player enters the number of bulls and cows for that guess.
5. The application compares the feedback with all remaining candidates.
6. Candidates that do not match the feedback are removed.
7. The optimizer selects the next guess.
8. The process continues until the computer guesses the number or the feedback becomes inconsistent with all remaining candidates.

## Guess Optimization

The application uses different strategies depending on the selected number length.

| Number length | Optimization strategy |
|---|---|
| 3 or 4 digits | `TanakaInspiredOptimizer` |
| 1, 2, 5 or 6 digits | `EntropyOptimizer` |

### Tanaka-Inspired Strategy

For 3- and 4-digit numbers, the application uses precomputed decision trees stored in lookup tables. The next guess is selected using the history of previous feedback.

This approach is inspired by Tetsuro Tanaka's *An Optimal MOO Strategy* (1996).

### Entropy-Based Strategy

For the other supported number lengths, the application uses an entropy-based optimizer to evaluate possible guesses and select one that is expected to reduce uncertainty.

### Candidate Filtering

After receiving the player's feedback, the application compares every remaining candidate with the previous guess. Only numbers that produce exactly the same Bulls and Cows result are retained.

This ensures that every subsequent guess is consistent with the information received so far.

## Project Structure

The solution contains the following main components:

- **Game** – controls the overall game loop, displays results and handles replay.
- **Gameplay** – manages the guessing process and reads the player's feedback.
- **NumbersGenerator** – generates all valid numbers for a selected length.
- **BullsAndCowsLogic** – maintains the candidate list and coordinates the guessing process.
- **CodedNumber** – provides an optimized representation of numbers for fast comparison.
- **GuessOptimizer** – defines the common functionality of the optimization algorithms.
- **GuessOptimizerFactory** – selects the appropriate optimizer based on the number length.
- **TanakaInspiredOptimizer** – uses precomputed decision trees for 3- and 4-digit games.
- **EntropyOptimizer** – selects guesses using an entropy-based approach.
- **ConsoleManager** – handles console input and output.

The solution also includes two auxiliary projects:

- **GameTester** – tests the guessing logic against all generated numbers for lengths 1 through 4 and checks the total and maximum number of guesses.
- **TreeBuilder** – generates decision-tree lookup data used by the Tanaka-inspired optimizer.

## Requirements

- .NET SDK compatible with the target framework specified in the project files.
- A terminal or an IDE that supports C# and .NET, such as Visual Studio or JetBrains Rider.

## Getting Started

1. Clone the repository:

   ```bash
   git clone <repository-url>
   ```

2. Open the solution in Visual Studio or your preferred C# IDE.

3. Set the main console application as the startup project.

4. Build and run the application.

Alternatively, run the console project from a terminal:

```bash
dotnet run --project path/to/BullsAndCowsConsoleGame.csproj
```

Replace the path with the actual location of the console application's `.csproj` file.

## Testing

The `GameTester` project checks the guessing algorithm against every valid secret number for lengths 1 through 4.

It compares the calculated total and maximum number of guesses with the expected results:

| Number length | Expected total guesses | Maximum guesses |
|---|---:|---:|
| 1 digit | 45 | 9 |
| 2 digits | 391 | 6 |
| 3 digits | 3,153 | 7 |
| 4 digits | 23,302 | 7 |

The test project reports whether the calculated results match the expected values.

## Technologies

- C#
- .NET
- Console application
- Object-oriented programming
- Interfaces and dependency abstraction
- Algorithm optimization
- Bitwise operations

## Purpose

This project explores algorithmic problem-solving through a classic number-guessing game. It demonstrates how candidate elimination, optimized data representation, precomputed decision trees and entropy-based selection can be combined to create an efficient guessing system.

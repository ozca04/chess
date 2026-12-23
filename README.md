# Quick-Chess

I play chess at Jönköpings Schacksällskap, and I wanted to understand how a chess engine actually thinks. So I'm building one from scratch in C# / .NET, and using it to learn backend development along the way.

It started as a simple console game. The plan is to grow it step by step into a web app with an API, a database and online play.

## Where it's at right now

You can play a full game in the console, two players on one keyboard. Every piece follows its own movement rules, and pieces can't jump over each other (except the knight).

For now, the game ends when a king is captured. Proper check and checkmate are next on the list.

## Try it

You need the .NET 10 SDK.

```
dotnet run
```

Type the square you're moving from, then the square you're moving to:

```
From: e2
To: e4
```

Type `q` to quit.

## What's in the code

- `Program.cs` starts the game and runs the game loop
- `ChessGame.cs` holds the board, the rules and whose turn it is
- `Engine.cs` will be the computer opponent (work in progress)

## How I built it

### 1. Board, input and turns

The board is a `char[8, 8]`. Uppercase letters are white pieces, lowercase are black, and `.` is an empty square.

When you type a square like `e2`, I check that it's valid _before_ converting it to array indexes. That way a typo can't crash the program.

`PlayTurn` reads your move, runs all the checks, moves the piece, switches the turn and prints the board again.

### 2. Piece rules

`IsLegalMove` looks at how many rows and columns a piece travels, and checks that this fits the piece's shape.

Rooks, bishops and queens also need a clear path. `IsPathClear` walks from the start square toward the target one step at a time, and stops if anything is in the way.

Pawns move in one direction only, +1 or -1 depending on their colour, so they can't go backwards.

`IsOwnPiece` makes sure you only move your own pieces and never capture them.

### 3. Ending the game

Before a move is made, I check what's on the target square. If it's a king, the game ends and the player who moved wins.

### 4. Listing every legal move

`GetLegalMoves` tries each of your pieces against every square on the board and collects every move that's allowed. From the starting position that gives 20 moves, which is the correct number. The engine will choose its moves from this list.

## Problems I ran into

At first I worked out whose turn it was from the column a piece was in, which broke as soon as pieces moved. I switched to checking the piece itself: uppercase is white, lowercase is black.

## What's next

- [x] Board, input and turns
- [x] Movement rules for every piece, including blocking
- [x] Game ends when a king is captured
- [x] List of all legal moves
- [ ] Engine: random moves first, then preferring valuable captures
- [ ] ASP.NET Core API and a web page to play on
- [ ] Deploy to Azure
- [ ] Check, checkmate, castling, en passant and promotion
- [ ] Database with EF Core, tests, and CI/CD with GitHub Actions
- [ ] Online multiplayer with SignalR
- [ ] Chrome extension

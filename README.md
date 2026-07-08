# Tic Tac Toe Game – C# Windows Forms

A classic Tic Tac Toe game developed using C# and Windows Forms.

The game allows two players to compete on a 3x3 board. Players take turns placing X and O symbols, while the application automatically detects winners, handles draws, and manages the game state.

This project was created to practice Windows Forms development, event-driven programming, and implementing game logic in C#.

---

## Features

* Two-player Tic Tac Toe gameplay
* Player turn switching
* Automatic winner detection
* Draw detection
* Highlight winning combination
* Game restart functionality
* Player status display
* Game over message notifications
* Interactive graphical interface

---

## Technologies Used

* C#
* .NET Framework
* Windows Forms (WinForms)
* Object-Oriented Programming (OOP)
* Event-Driven Programming
* GUI Development

---

## How The Game Works

1. Player 1 starts with **X**.
2. Player 2 plays with **O**.
3. Players select empty cells on the board.
4. After each move:

   * The game checks all possible winning combinations.
   * The winner is announced if three matching symbols are found.
   * The game declares a draw if all cells are filled.
5. Players can restart the game at any time.

---


## Requirements

* Windows operating system
* Visual Studio 2022 or later
* .NET Framework

---

## Installation and Running

Clone the repository:

```bash
git clone https://github.com/your-username/csharp-winforms-tic-tac-toe.git
```

Open the solution file:

```text
TicTacToe.sln
```

Build and run the project using Visual Studio.

---



## Concepts Demonstrated

This project demonstrates:

* Windows Forms controls
* Button event handling
* Working with images and resources
* Enumerations (`enum`)
* Structures (`struct`)
* Game state management
* Conditional logic
* Method organization
* User interaction handling

---

## Game Logic

The application checks the following winning conditions:

* Three symbols horizontally
* Three symbols vertically
* Two diagonal combinations

The winning cells are highlighted when a player wins.

---

## Future Improvements

* Add single-player mode against AI
* Add difficulty levels
* Add score tracking
* Add player names
* Add animations
* Add sound effects
* Add multiplayer support
* Improve UI design
* Add game history

---

## License

This project is licensed under the MIT License.

---

## Author

Developed by Hamza Amro.

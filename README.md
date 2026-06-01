# ♠️ BlackJack Game – C# Windows Forms

---

## 🎮 Overview

This project is a **desktop BlackJack game** built using **C# and Windows Forms**.
It simulates a classic casino-style BlackJack experience with a graphical interface and game logic implemented using object-oriented programming.

The application allows the player to compete against a dealer, following standard BlackJack rules.

---

## 🧠 About the Project

The project demonstrates:

* 🎴 Card game logic (BlackJack rules)
* 🧩 Object-Oriented Programming (OOP)
* 🖥️ GUI development using Windows Forms
* 🎲 Randomized deck & gameplay mechanics

---

## 🔥 Features

### 🃏 Core Gameplay

* Standard BlackJack rules
* Player vs Dealer
* Automatic dealer logic (draw until 17)
* Blackjack detection
* Bust detection (over 21)

---

### 🎮 Player Actions

* **Hit** → Draw a new card
* **Stand** → End turn
* Automatic win/lose evaluation

---

### 🤖 Dealer Logic

* Dealer draws cards until reaching **17**
* Detects:

  * Bust
  * Blackjack

---

### 🖥️ Graphical Interface (WinForms)

* Start screen
* Game screen
* Buttons:

  * Start Game
  * Hit
  * Stand
  * Play Again
  * Exit
* Displays:

  * Player score
  * Dealer score
  * Game result

---

## 🧱 Project Structure

```
📦 BlackJack-Game
 ┣ 📜 Card.cs              # Card model (value, suit, rank)
 ┣ 📜 Deck.cs              # Deck generation & shuffle
 ┣ 📜 Player.cs            # Player logic
 ┣ 📜 Dealer.cs            # Dealer logic
 ┣ 📜 proiectBlackJack.cs  # Core game mechanics
 ┣ 📜 EndGame.cs           # Winner calculation
 ┣ 📜 Form1.cs             # GUI logic
 ┣ 📜 Form1.Designer.cs    # UI design
 ┗ 📜 README.md
```

---

## ⚙️ How It Works

### 🃏 Deck System

* 52 cards (4 suits × 13 ranks)
* Values:

  * Number cards → face value
  * Face cards → 10
  * Ace → 11 (or 1 if needed)

---

### 🧮 Hand Value Calculation

* Total value is calculated dynamically
* Aces adjust automatically to avoid bust

---

### 🔄 Game Flow

1. Start game
2. Deal 2 cards to player & dealer
3. Player chooses:

   * Hit / Stand
4. Dealer plays automatically
5. Winner is determined

---

## 🧠 Concepts Used

* Object-Oriented Programming:

  * Inheritance (`Player`, `Dealer`)
  * Encapsulation
* Collections:

  * `List<T>`
* Randomization:

  * Deck shuffle
* Event-driven programming:

  * Button clicks
* GUI design:

  * Windows Forms

---

## 📌 Notes

* Project is designed for **educational purposes**
* UI is simple but functional
* Works locally (no networking implemented)

---

## 🚀 Possible Improvements

* 🃏 Add card images (real visual cards)
* 🎨 Improve UI design (modern styling)
* 🌐 Multiplayer (network play)
* 💰 Betting system
* 🔊 Sound effects
* 📊 Score tracking

---

## 👨‍💻 Author

**Stefan Virlan**

---



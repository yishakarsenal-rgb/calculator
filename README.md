# Windows Forms Calculator

![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-Windows%20Forms-512BD4?logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/IDE-Visual%20Studio-5C2D91?logo=visualstudio&logoColor=white)
![License](https://img.shields.io/badge/License-Educational-blue)

A multi-mode desktop calculator built with **C# and Windows Forms (.NET Framework)**, modeled after the native Windows Calculator. The application uses a single-form (`Form1`) architecture with a collapsible hamburger (`☰`) navigation menu to switch seamlessly between **Standard**, **Scientific**, and **Programmer** modes in a clean, default light theme.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Author](#author)

---

## Overview

This project was developed for **Windows Programming (COSC-4021)** at **Unity University** to demonstrate event-driven desktop UI design, modular panel switching, number base conversion, bitwise arithmetic, and structured exception handling (`try-catch`, `FormatException`, `DivideByZeroException`).

---

## Features

| Mode           | Capabilities                                                                                                                                                                                                                                                 |
| :------------- | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --- | ---------------------------------- |
| **Standard**   | Basic arithmetic (`+`, `-`, `*`, `/`), percentage (`%`), sign toggle (`+/-`), decimal input, reciprocal (`1/x`), square (`x²`), square root (`√x`), Clear (`C`), Clear Entry (`CE`), and Backspace (`⌫`).                                                    |
| **Scientific** | Full standard arithmetic plus trigonometry in degrees (`sin`, `cos`, `tan`), constants (`π`, `e`), logarithms (`log`, `ln`), powers (`xʸ`, `10ˣ`), modulo (`mod`), absolute value (`                                                                         | x   | `), and factorial (`n!`for`0–20`). |
| **Programmer** | Live synchronized base readouts (**HEX**, **DEC**, **OCT**, **BIN**), dynamic key enabling/disabling per active radix, integer arithmetic (`+`, `-`), bitwise logic (`AND`, `OR`, `XOR`), and bit shifts (`<<`, `>>`) using 64-bit (`long`) signed integers. |

### Error Handling & Validation

- Guards against division by zero, negative square roots, invalid logarithmic inputs, and factorial inputs outside `0–20`.
- Catches 64-bit integer overflow and invalid format conversions with user-friendly `MessageBox` alerts instead of crashing.
- Automatically resets state cleanly when switching modes via the navigation menu.

---

## Architecture

- **Single-Form Navigation:** A single `Form1` hosts a persistent top bar (`btnMenu`, `lblMode`), a shared right-aligned display (`txtDisplay`), and a floating navigation drawer (`panelMenu`).
- **Overlapping Mode Panels:** `panelStandard`, `panelScientific`, and `panelProgrammer` share identical bounds (`Location: 10, 115`, `Size: 322, 345`) and toggle visibility cleanly on mode selection.
- **Dynamic Radix Control:** Switching bases in Programmer mode updates all four base labels simultaneously and disables invalid digit buttons (e.g., disabling `A–F` in `DEC`, `8–9` in `OCT`, and `2–9` in `BIN`).

---

## Getting Started

### Prerequisites

- **Windows** operating system
- **Visual Studio** (2019 or 2022) with the **.NET desktop development** workload installed

### Installation & Running

1. **Clone the repository:**
   ```bash
   git clone https://github.com/yishakarsenal-rgb/calculator.git
   ```
2. **Open the solution:**
   - Launch Visual Studio and open the `.sln` file in the cloned directory.
3. **Build and run:**
   - Press **`F5`** (or click **Start**) to compile and launch the application.

---

## Project Structure

```text
calculator/
├── Form1.cs              # Core logic and event handlers for all three modes
├── Form1.Designer.cs     # Windows Forms designer layout for panels and controls
├── Program.cs            # Application entry point
└── calculator.csproj     # Visual Studio project configuration
```

---

## Author

**Yishak Mekuannent**  
B.Sc. Computer Science — Unity University, Addis Ababa  
GitHub: [@yishakarsenal-rgb](https://github.com/yishakarsenal-rgb)

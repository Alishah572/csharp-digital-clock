# Digital Clock (C# WinForms)

## Overview

A real-time digital clock desktop application built using C# and Windows Forms. The application continuously displays the current system time and updates every second using a timer-based event mechanism.

## Features

* Real-time clock display
* Automatic update every second
* Lightweight Windows desktop application
* Simple and clean user interface

## Technologies Used

* C#
* Windows Forms (.NET Framework / .NET)
* System.Timers / Windows Forms Timer

## How It Works

The application uses a Windows Forms `Timer` control to trigger an event (`Tick`) every second. On each tick, the system time is retrieved using `DateTime.Now` and displayed in the UI.

### Core Logic

```csharp
private void timer1_Tick(object sender, EventArgs e)
{
    Clock.Text = DateTime.Now.ToLongTimeString();
}
```

* `DateTime.Now` fetches the current system time
* `ToLongTimeString()` formats it into a readable time format
* The timer ensures the UI updates every second

## How to Run

1. Open solution in Visual Studio
2. Press F5
3. Done 

### Requirements

* Visual Studio (recommended)
* .NET Framework or .NET SDK installed

### Steps

1. Clone the repository:
   git clone 

2. Open the solution file:
   Digital Clock.sln

3. Build the project

4. Run the application
   
## Learning Outcomes

* Understanding event-driven programming in Windows Forms
* Working with timers and real-time updates
* Using `DateTime` for system-based operations
* Building simple desktop GUI applications in C#

## Author

Syed Muhammad Ali Shah

# SMT Lab 14: Factory Design Pattern in C#

## Objective
To understand and implement the Factory Design Pattern using a C# console application, themed on the Zivelle jewellery store.

## What is the Factory Design Pattern?
The Factory pattern is a **creational design pattern**. Instead of the client creating objects directly with `new`, it asks a factory class for the object. The factory decides which class to create.

## Structure

| File | Role | Description |
|---|---|---|
| `IJewellery.cs` | Product interface | Declares the `Display()` method |
| `RingJewellery.cs` | Concrete product | Implements `IJewellery` for rings |
| `NecklaceJewellery.cs` | Concrete product | Implements `IJewellery` for necklaces |
| `JewelleryFactory.cs` | Factory | Creates the object for the requested type |
| `Program.cs` | Client | Uses the factory to get an item |

## How it works
1. The client calls `JewelleryFactory.Create("ring")`.
2. The factory checks the type and creates a `RingJewellery` object.
3. It returns the object as `IJewellery`.
4. The client calls `Display()` without depending on the concrete class.

## Advantages
- Object creation is kept in one place.
- The client is loosely coupled from the concrete classes.
- A new item needs only a new class and one new line in the factory.

## Output
```
Ring selected: Rose gold with a zircon stone
```

## How to run
Open `FactoryDP.slnx` in Visual Studio 2026 and press `Ctrl + F5`.

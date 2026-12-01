# C# Design Patterns

Two small console programs from my Principles of Software Design course (Lotus University, Faculty of Computers, Information & AI). Each one is a single C# file.

## 1. App Store (Prototype pattern)

Folder: `AppStore-Prototype` (file `2-Program.cs`)

An app store sells devices (laptop, tablet). Every device can copy itself with `Clone()`. A registry keeps one ready laptop and one ready tablet and hands out copies, so the original is never changed.

- Abstract class `Device` with 7 private fields and Get/Set methods
- `Laptop` and `Tablet` are the concrete prototypes
- `Registry.GetClone("Laptop")` returns a copy
- In `Main`: clone a laptop and a tablet, set the laptop maker to Lenovo, set the tablet quantity to 2, print both

## 2. Files (Factory pattern)

Folder: `Files-Factory` (file `3-Program.cs`)

An app opens and deletes PDF and Word files, each in its own way. `FileFactory.CreateFile("PDF")` returns the right object, so `Main` never calls `new PDFFile()` itself.

- Abstract class `File` with `Open()` and `Delete()`
- `PDFFile` and `WordFile` override both
- `FileFactory` is the only place that knows the concrete classes

## How to run

Needs the .NET SDK.

```
cd AppStore-Prototype   # or Files-Factory
dotnet new console
# replace Program.cs with the .cs file from this folder
dotnet run
```

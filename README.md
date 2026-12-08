# Crazy Zoo

Crazy Zoo is a WPF application developed in C# using MVVM, Repository Pattern, Events, LINQ, Dependency Injection, Serialization (JSON/XML), ADO.NET and Entity Framework Core.

---

# Vol.2 Features

## Animals

- Monkey
- Penguin
- Lion
- Tiger
- Bear
- Wolf
- Fox

## Architecture

- MVVM Pattern
- Repository Pattern
- Event-based communication
- RelayCommand

## LINQ

- Where
- OrderBy
- GroupBy

## Additional Features

- Animal search
- Statistics
- Crazy Actions
- Special Actions
- Event Log

---

# Vol.3 Features

## Sequential Processing

CPU-intensive calculations are executed one animal at a time.

## Parallel Processing

CPU-intensive calculations are executed in parallel using:

- Task.Run()
- Task.WhenAll()

## Performance Measurement

- Stopwatch

## Cancellation

- CancellationToken
- CancellationTokenSource

## Reports

Each report contains:

- Animal name
- Status
- Result
- Duration

Supported statuses:

- Success
- Cancelled
- Failed

## Responsive UI

The application remains responsive during calculations.

---

# Vol.4 Features

## DTO Pattern

DTO classes:

- AnimalDto
- WorldDto

## World Storage

Storage implementations:

- JsonWorldStorage
- XmlWorldStorage
- DatabaseWorldStorage

Shared contract:

- IWorldStorage

## JSON Serialization

Supports:

- Save world to JSON
- Load world from JSON

## XML Serialization

Supports:

- Save world to XML
- Load world from XML

## LocalDB & ADO.NET

Uses:

- SQL Server LocalDB
- Microsoft.Data.SqlClient

Supports:

- Save world to database
- Load world from database

## Persistence

Stored data:

- Animal ID
- Animal type
- Animal name
- Energy
- World state

---

# Vol.5 Features

## Entity Framework Core

Uses:

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools

## DbContext

- ZooDbContext

## EF Storage

- EfWorldStorage

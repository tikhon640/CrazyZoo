# Crazy Zoo

Crazy Zoo is a WPF application developed in C# using MVVM, Repository Pattern, Events, LINQ, Dependency Injection, Serialization (JSON/XML), and ADO.NET (LocalDB).

---

## Vol.2 Features

### Animals
- Monkey
- Penguin
- Lion
- Tiger
- Bear
- Wolf
- Fox

### Architecture
- MVVM Pattern
- Repository Pattern (`Repository<T>`)
- Event-based communication
- Commands (`RelayCommand`)

### LINQ Usage
- `Where`
- `OrderBy`
- `GroupBy`

### Additional Functionality
- Animal search
- Animal statistics
- Animal actions (`CrazyAction`)
- Special actions based on interfaces
- Event log

---

## Vol.3 Features

### Sequential Processing
Resource-intensive calculations are executed one animal at a time.

### Parallel Processing
Resource-intensive calculations are executed in parallel using:
- `Task.Run()`
- `Task.WhenAll()`

### Performance Measurement
Execution time is measured using:
- `Stopwatch`

### Cancellation
Long-running calculations can be cancelled using:
- `CancellationToken`
- `CancellationTokenSource`

### Reports
Calculation report includes:
- Animal name
- Status
- Result
- Duration

Supported statuses:
- `Success`
- `Cancelled`
- `Failed`

### Responsive UI
The user interface remains responsive while calculations are running.

---

## Vol.4 Features (Persistence, DI & LocalDB)

### Project Structure Additions
- `DTOs/`:
  - `AnimalDto.cs`
  - `WorldDto.cs`
- `Storage/`:
  - `IWorldStorage.cs`
  - `JsonWorldStorage.cs`
  - `XmlWorldStorage.cs`
  - `DatabaseWorldStorage.cs`

### World State Serialization (DTOs)
- Full world state persistence using `WorldDto` and `AnimalDto` (without saving UI windows, commands, or event subscriptions).
- Preserves animal `ID`, type, name, mutable fields, and group membership.
- Reconstructs concrete animal types, `Repository<T>` stores, and reaction bindings on load.
- Replaces the current world only after successful reading and validation, then notifies the UI.
- Displays a clear error message on corrupted or incompatible files while keeping the existing world intact.

### JSON, XML & Dependency Injection (`IWorldStorage`)
- `JsonWorldStorage` and `XmlWorldStorage` implement the shared `IWorldStorage` contract (`SaveAsync` and `LoadAsync` with `CancellationToken`) and restore the same world state.
- `ViewModel` receives `IWorldStorage` via constructor injection, with implementation selection and registration at application startup.
- File path selection is handled by the UI or dialog service, while save/load I/O stays inside the storage service.

### LocalDB & ADO.NET (`DatabaseWorldStorage`)
- Persists animals and group memberships in relational tables using IDs and foreign keys via ADO.NET.
- Uses parameterized SQL queries and saves related changes within a transaction.
- Restores the same domain model, `Repository<T>` stores, and reactions as file loading.

---

## Technologies
- C#
- .NET / WPF
- MVVM
- Dependency Injection (DI)
- LINQ
- GitHub
- Task Parallel Library (TPL)
- JSON & XML Serialization
- ADO.NET & SQL Server LocalDB

---

## How to Run & LocalDB Setup

### LocalDB Setup
1. Ensure **SQL Server Express LocalDB** is installed and running (e.g., `(localdb)\MSSQLLocalDB`).
2. Verify the connection string used by `DatabaseWorldStorage` and initialize the database/tables if they do not exist yet.
3. Select and register the desired `IWorldStorage` implementation (`JsonWorldStorage`, `XmlWorldStorage`, or `DatabaseWorldStorage`) via DI at startup.

### Running & Testing the Application
1. Open the solution in Visual Studio.
2. Build the solution.
3. Start the application.
4. Add at least three animals, modify state and group membership, and save to both JSON and XML.
5. Close and reopen the application, load each file, and verify that IDs, types, mutable fields, and groups are restored.
6. Run `CrazyAction` in the restored world and verify that reactions and UI work properly.
7. Try loading a corrupted or invalid file and verify that a clear error is shown while keeping the current world.
8. Save to LocalDB via `DatabaseWorldStorage`, restart the application, and restore the same state; verify the selected storage implementation via DI.
9. Enter a workload value and test Sequential processing, Parallel processing, Cancellation, and calculation reports.

---

## Git Workflow

### Vol.2
- Feature branch created by a second student
- Pull Request created
- Code Review completed
- Changes merged into `master`

### Vol.3
- Separate feature branch
- Pull Request created
- Parallel processing implementation merged into `master`

### Vol.4
- Separate feature branch for DTOs, `IWorldStorage` (JSON/XML/LocalDB), and DI
- Pull Request created and changes merged into `master`
```[cite: 1, 2, 3, 4, 5, 6]

Если в `DatabaseWorldStorage.cs` у тебя задано конкретное имя БД или строка подключения (например, `AttachDbFilename` или `Initial Catalog=...`), можешь вписать её прямо во 2-й пункт **LocalDB Setup** — тогда инструкция будет вообще точь-в-точь под твой код[cite: 3, 5].

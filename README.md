# Monastery Club - Billar Control

A desktop application for managing billiard tables, game sessions, and daily revenue tracking at **Monastery Club**.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Language | Visual Basic .NET (VB.NET) |
| UI Framework | WPF (Windows Presentation Foundation) |
| ORM | Entity Framework Core 8 |
| Database | SQL Server LocalDB |
| Target Framework | .NET 8.0 Windows |

---

## Features

- **Real-time table monitoring** — Live clock and automatic table status updates
- **Start a game session** — Assign a client to any available table with a single click
- **Finish & charge** — Automatically calculates time played and total cost (billed per minute)
- **Table management** — Add new tables with custom names and hourly rates
- **Daily sessions** — Each day's activity is grouped into a `JornadaDiaria` record
- **Persistent storage** — All data saved locally in SQL Server LocalDB (no internet required)

---

## Project Structure

```
MonasteryBillarVB/
├── Data/
│   └── BillarDbContext.vb       # Entity Framework DbContext & DB configuration
├── Models/
│   ├── MesaBillar.vb            # Billiard table entity
│   ├── Partida.vb               # Game session entity
│   └── JornadaDiaria.vb         # Daily work session entity
├── Views/
│   ├── MainWindow.xaml/.vb      # Main screen — live table grid
│   ├── AgregarMesaDialog.xaml/.vb    # Dialog — add a new table
│   ├── IniciarPartidaDialog.xaml/.vb # Dialog — start a game session
│   └── FinalizarPartidaDialog.xaml/.vb # Dialog — finish & charge a session
├── Startup.vb                   # Application entry point
├── MonasteryBillarVB.vbproj     # Project file
└── .gitignore
```

---

## Database Schema

### `MesasBillar` — Billiard Tables
| Column | Type | Description |
|---|---|---|
| Id | int | Primary key |
| Numero | int | Table number |
| Nombre | nvarchar | Display name (e.g. "Mesa 1") |
| PrecioPorHora | decimal(18,2) | Hourly rate |
| Activo | bit | Soft delete flag |

### `Partidas` — Game Sessions
| Column | Type | Description |
|---|---|---|
| Id | int | Primary key |
| MesaBillarId | int | Foreign key → MesasBillar |
| NombreCliente | nvarchar | Client name |
| HoraInicio | datetime2 | Session start time |
| HoraFin | datetime2? | Session end time (null if active) |
| PrecioPorHora | decimal(18,2) | Rate snapshot at session start |
| MinutosCobrados | int | Total minutes charged |
| Total | decimal(18,2) | Total amount charged |
| Estado | nvarchar | `EN_CURSO` or `FINALIZADA` |
| JornadaFecha | date | Date of the daily session |

### `JornadasDiarias` — Daily Sessions
| Column | Type | Description |
|---|---|---|
| Id | int | Primary key |
| Fecha | date | Work day date |
| CreadoEn | datetime2 | Record creation timestamp |

---

## Billing Logic

> Cost is calculated **per minute**, not per hour.

```
Price * minute = Precio*Hora / 60
Minutes played   = Ceiling(HoraFin - HoraInicio) in minutes
Total charged    = Round(Minutes * PricePerMinute)
```

Partial minutes are always rounded **up** (`Math.Ceiling`) — the client is charged for every started minute.

---

## Getting Started

### Prerequisites

- Windows 10 or later
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server LocalDB (included with Visual Studio)

### Run locally

```bash
git clone https://github.com/Edwin950821/billar-control-.git
cd billar-control-
dotnet run
```

The database is created automatically on first launch via `EnsureCreated()`.

### Connection string

Located in [Data/BillarDbContext.vb](Data/BillarDbContext.vb):

```
Server=(localdb)\MSSQLLocalDB;Database=MonasteryBillar;Trusted_Connection=True;
```

No configuration needed for local development.

---

## Architecture

The application follows a **layered architecture**:

```
┌─────────────────────────────┐
│         Views (WPF)         │  UI — XAML + code-behind
├─────────────────────────────┤
│       BillarDbContext       │  Data access — Entity Framework Core
├─────────────────────────────┤
│          Models             │  Domain entities
├─────────────────────────────┤
│      SQL Server LocalDB     │  Persistent storage
└─────────────────────────────┘
```

---

## Author

**Edwin Sanjuan** — [@Edwin950821](https://github.com/Edwin950821)

---

## License

ISC

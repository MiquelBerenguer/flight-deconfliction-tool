# Flight Deconfliction Tool

A desktop workstation for air traffic controllers. It loads the flights entering a sector, finds every pair that
will get too close, proposes the smallest fix (by speed or by flight level) and writes the report each airline
needs about its changes.

Built in C# with Windows Forms for the **Informàtica II** course at university, as a four-version project (V0 → V3).

## How it was made

Most of the project was written by hand, step by step, as the course required. The exception is the **3D
rendering** (the projection and the drawing of the 3D view), which was built with help from an AI assistant. The
idea of moving the simulation logic into its own `Simulacion` class was also an AI suggestion, and it is credited
in that file.

Built in C# with Windows Forms for the **Informàtica II** course at university, as a four-version project (V0 → V3).

![3D view of the airspace over Catalonia](docs/img/view-3d.png)

## What it does

| | |
|---|---|
| **Load traffic** | Read a flight file or add flights by hand. Both are validated with the same rules. |
| **Anticipate conflicts** | Before the simulation starts, every pair of flights is checked over its whole route. A conflict means two flights closer than the safety distance horizontally **and** closer than the vertical separation. |
| **Propose a fix** | The tool suggests the smallest speed change that removes each conflict. The controller can accept it, reject it, or solve the conflict by changing the flight level. |
| **Simulate** | Step by step, automatic, undo and restart. An alarm fires the moment a new conflict appears during the simulation. |
| **3D and 2D views** | Rotatable, zoomable 3D view of Catalonia with each aircraft at its flight level and its safety ellipse, plus a flat 2D map with cities and airports. |
| **Airlines and report** | Airlines (phone and email) and controllers are stored in SQLite. The report tells each airline which of its flights changed and how. |

## Screenshots

**Controller workstation.** Flight strips on the left, the 3D view in the centre, and the selected flight's card
for changing speed or level by hand.

![Controller workstation](docs/img/workstation.png)

**Home screen.** Flights, airlines and parameters, each in its own tab.

![Flight list](docs/img/flights-table.png)

**2D map.** The same traffic seen from above.

<img src="docs/img/map-2d.png" alt="2D map of the sector" width="600">

## How it is built

```
FlightLib/          logic only: flights, positions, conflict maths, simulation, 3D projection, SQLite access
SimulatorForms/     the Windows Forms app: login, home, simulation workstation, dialogs
SimulatorConsole/   console version used for the first versions of the project
Ficheros/           sample flight files, including ones with deliberate errors for testing
SQLite/             table definitions and the SQLite library
```

All the calculations live in `FlightLib` and the forms only show data and call into it, so the console and the
desktop app share the same code. The project only uses what the course teaches: plain Windows Forms, `Graphics`
for drawing, `Timer`, lists and classes. There are no external UI or graphics libraries.

## Run it

Requirements: Windows and Visual Studio with .NET Framework 4.7.2.

1. Open `PrimerProyecto.sln`.
2. Set **SimulatorForms** as the startup project and run it.
3. Log in with `demo` / `demo`, or register a new controller.
4. Load `Ficheros/vuelos_catalunya.txt`, set the parameters (for example distance `15`, cycle `1`, separation `10`)
   and open the simulation.

Flight file format, one flight per line:

```
ID  Airline  X0  Y0  X1  Y1  Speed(km/h)  FlightLevel
VY5705 Vueling 0 101 275 222 720 320
```

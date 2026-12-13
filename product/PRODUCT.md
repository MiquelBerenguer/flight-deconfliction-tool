# Deconflicting Tool: product

## 1. Who
**Primary: an air traffic controller** at an area control centre who receives the flights entering their sector. They need to understand the whole situation (every flight, its company, speed and flight level), spot the pairs that will get too close, change speed or level to fix them, and tell the companies.

**Second audience that shapes the design: classmates** who test the tool for **5 minutes**, with no explanation, and tick each requirement on the cross-evaluation form. Every requirement must be easy to find and visibly working.

## 2. Problem and moment
The controller has a batch of incoming flights and little time. Seeing conflicts on a flat list or a 2D map is slow, and it is hard to tell which flights actually need a change. Informing the companies afterwards is manual.

## 3. Why this tool
It shows the traffic in **3D** (position and flight level), marks the conflicts so they can't be missed, proposes a fix by speed or by level that the controller chooses, and produces the report for the companies with their phone and email.

## 4. The feeling
- **Must feel:** in control, clear at a glance. Won in the 3D view, the conflict badge and the coloured strips.
- **Must never feel:** lost, unsure which button to press. Lost in crowded screens and unexplained popups.
- Popups are fine where they add something (confirmations, a result worth stopping for).

## 5. Objective
A classmate who has never seen the tool logs in, loads a file, sees the conflicts in 3D, solves them and saves the report for the companies in under 5 minutes, without asking anything.

## 6. Improvement over V3 requirements-only (tag `v3-requisitos`)
That version works but looks like a class exercise: grey forms, a menu screen with a list of steps, a simulation window with eight equal buttons, 2D only, speed as the only fix. This round gives it a clean, professional look, flight levels, a rotatable 3D view, and a workstation layout like the real thing.

## 7. Principles
1. The home page is for settings and data; the simulation is the workstation, and the 3D view is its centre of attention.
2. Same colours everywhere: red = conflict, amber = warning, green = safe, blue = selected / alive.
3. Every requirement a tester must tick is visible on screen, not hidden.
4. Light and clean: off-white background, white cards, one dark main button, plain Spanish text.
5. Only what the course teaches: plain Windows Forms, `Graphics`, `Timer`, lists, classes. Calculations in FlightLib, screens in the forms.

## 8. Non-goals (this round)
- Climbing or descending animation (level changes are instant).
- Ghost preview of the proposed fix, automatic rotation.
- Any library or syntax not seen in class.
- Changing the login rules or the database design of the requirements.

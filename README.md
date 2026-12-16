# Faith: SERENE

An atmospheric first-person psychological exploration game built with Unity (URP).

## Overview
*Faith: SERENE* explores the quiet aftermath of trauma—contrasting sterile, luminous stillness with underlying psychological tension through a modular **Serenity** state system.

## Tech Stack
* **Engine:** Unity (Universal Render Pipeline)
* **Language:** C#

## Script Architecture (`FaithSerene/Assets/Scripts/`)
* **`Core/`** — Central psychological state management (`SerenityController`) and event broadcasting.
* **`Player/`** — First-person movement motor and raycast interaction scanner.
* **`Systems/`** — Event-driven visual (URP Post-Processing) and audio feedback listeners.
* **`World/`** — Modular `IInteractable` objects, sanctuary altars, and spatial trigger zones.
* **`Entity/`** — Proximity and line-of-sight presence entities.
* **`UI/`** — Minimalist, event-driven HUD and interaction prompts.

## Setup Notes
1. Open `FaithSerene/` in Unity Hub using a **3D (URP)** template.
2. Ensure a **Global Volume** with `Vignette`, `Bloom`, and `Color Adjustments` overrides is active in the scene for Serenity visual feedback.

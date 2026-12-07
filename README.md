# Project Mechanism

A self-directed project for building game programming and architecture skills. Each phase is a mechanics-only sandbox focused on systems design, not art or publishable games. Everything is designed to be engine-agnostic: built in Unity, with key systems ported to Godot.

**Timeline:** ~1.5 years at ~7 hours/week (Dec 2026 – Summer 2028)

**Approach:** each phase builds on the previous ones, so every new system is also a test of earlier knowledge. Each phase ends with a design doc covering the problem, the options considered, and the trade-offs.

## Roadmap

| Phase | Focus | Status |
|---|---|---|
| 1 | Programming Foundations | In progress |
| 2 | Design Patterns for Games | Planned |
| 3 | Game Architecture | Planned |
| 4 | Player Systems | Planned |
| 5 | Communication and Decoupling | Planned |
| 6 | Game Math, Physics, and Movement | Planned |
| 7 | AI I: Scripted and Rule-Based | Planned |
| 8 | Optimization | Planned |
| — | **Capstone 1** | Planned |
| 9 | AI II: Utility and Planning | Planned |
| 10 | Save/Load and Tools | Planned |
| 11 | Procedural Generation | Planned |
| 12 | LLM-Driven NPCs | Planned |
| — | **Capstone 2** | Planned |

## Capstones

- **Capstone 1** (after Phase 8): a polished vertical slice combining the core
  systems: player controller, event-driven architecture, FSM and behavior-tree
  AI, and a profiling pass. *(Repo link coming)*
- **Capstone 2** (after Phase 12): a demo built around procedural generation,
  with advanced AI and save/load. *(Repo link coming)*

Each capstone includes full documentation, and at least one of its systems is
ported to Godot to show the architecture carries across engines.

## Repo Structure
```text
Unity-Lab/       Only one Unity project; Each phase has its own folder, scene and assembly definition

godot-ports      Systems re-implemented in Godot
Docs/            Design docs and development logs.  
```

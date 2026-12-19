# HUD UI Guide — Questline Open World

Roll: 25051830

## Architecture

The HUD is deliberately decoupled from gameplay. Each UI element talks to its
gameplay system through a small interface (`IHealthSource`,
`IQuestTrackerSource`, `IInventorySource`) instead of referencing concrete
gameplay classes. This keeps UI logic separate from gameplay systems, as
required.

```
Gameplay systems                HUD (UI layer)
-----------------               -------------------------
PlayerHealth  --implements-->   IHealthSource
QuestSystem   --implements-->   IQuestTrackerSource
Inventory     --implements-->   IInventorySource
        \                            /
         \--> *Locator.Current <------/
                  (static fallback when no
                   component is on the same GO)
```

Two ways to bind a source:

1. Put the UI component on the same GameObject as a component implementing the
   interface — `Awake` picks it up via `GetComponent<T>()`.
2. Set `HealthSourceLocator.Current` / `QuestTrackerLocator.Current` from your
   gameplay bootstrap (e.g. in `QuestManager.Awake`).

## Components

### HealthBarUI.cs
- Fill `Image` drains and recolors (green → amber → red) based on
  `warningThreshold` / `criticalThreshold`.
- Optional label shows `current / max`.
- Refreshes every frame; safe to swap to event-driven later.

### QuestTrackerUI.cs
- Shows active quest title, current objective, and `done/total` progress.
- Hides itself automatically when no quest is active.
- Feed it by implementing `IQuestTrackerSource` on your quest manager and
  registering it with `QuestTrackerLocator.Current`.

### MinimapUI.cs
- Two modes:
  - **Live:** assign a top-down orthographic `Camera` and a `RawImage`; the
    camera renders to a `RenderTexture` shown in the corner.
  - **Placeholder:** with no camera assigned, only the player blip moves on
    the radar frame — enough to validate layout.
- `worldRadius` controls how far the blip can travel before clamping.
- `rotationSpeed` = 0 keeps north-up; any other value rotates the blip with
  the player's heading.

### InventoryUI.cs
- Toggleable panel (default **Tab**; change `toggleKey` in the Inspector).
- With an `IInventorySource` bound, slots show `GetSlotLabel(i)`; without one
  it spawns numbered placeholder slots (`placeholderSlotCount`, default 20).
- Assign `slotPrefab` for real slot art; otherwise a simple translucent
  placeholder is generated at runtime.

## Setup checklist

1. Create a Canvas (Screen Space - Overlay) and add an empty HUD root.
2. Add each UI component to its own child GameObject.
3. Wire the serialized references (fill image, texts, container, prefab).
4. Implement the three `I*Source` interfaces on your gameplay systems and
   register them with the matching `*Locator.Current` in `Awake`.
5. Press Play — health drains, quest text updates, Tab toggles inventory.

## Flow

```
PlayerHealth.OnDamaged ──> IHealthSource.CurrentHealth ──> HealthBarUI.Refresh()
QuestManager.OnObjective ──> IQuestTrackerSource ────────> QuestTrackerUI.Refresh()
Input (Tab) ──────────────> InventoryUI.SetOpen() ───────> panel.SetActive()
LateUpdate (player pos) ──> MinimapUI blip position
```

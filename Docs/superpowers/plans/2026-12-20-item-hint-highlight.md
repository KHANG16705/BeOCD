# Item Hint Spotlight & Brightening Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Brighten and spotlight up to 4 hinted items in House 01's "Còn X món · Gợi ý" across all 4 rooms (with hover + 5-second click-to-pin), plus unify standalone Bathroom `Kiểm tra` and Lan's letter clue highlights.

**Architecture:** Add a shared zero-shader pixel-art spotlight helper (`DrawSpotlight` and `DrawFramePulse` with cached per-sprite silhouette glow textures) to `Shared/View/ItemGuideUI.cs`, collect structured `HintTarget` records in `HouseVisit` alongside `left`, drive hover + 5s pin spotlight rendering in `HouseUI`/`HouseDemo`/`DrawLetters`, and upgrade standalone Bathroom's `lit` renderer to use the same helper.

**Tech Stack:** Unity 6000.6 (C# 9.0, URP, UGUI `RoomCanvas`), `dotnet build` (`Assembly-CSharp.csproj`, `Assembly-CSharp-Editor.csproj`).

**Spec:** `Docs/superpowers/specs/2026-12-20-item-hint-highlight-design.md`

## Global Constraints

- C# 9.0 only (`Assembly-CSharp.csproj` has `<LangVersion>9.0</LangVersion>`).
- Fixed `1280 × 720` top-left `RoomCanvas` coordinates; pixel-art `FilterMode.Point`, `HideFlags.HideAndDontSave` for runtime glow textures.
- Keep `HouseVisit.left` (`List<string>`) API and `HouseCheck`/`BathV3PlayCheck` existing assertions intact.
- Do not add custom shaders, do not modify `.prefab`/`.unity` files, and do not commit pre-existing uncommitted files on `codex/living-sofa-dialogue`.

## Review Focus

- **Empty/uninitialized item rect (`width <= 0`):** If `Bounds(i)` is default/zero (e.g. item inside closed reserve cabinet or hidden), never draw a spotlight at `(0, 0)` — skip or route to `ReturnToRoom`.
- **Bathroom unfolded 3-roll paper pack:** When `BathGrid.Unfolded(lit, spot)` is true in standalone Bathroom, `mark` covers 3 rolls while `props[lit]` is 1 pack sprite; pass `sprite: null` to `DrawSpotlight` so the frame hugs all 3 rolls cleanly without stretching one sprite.
- **Bedroom camera & ink bounds:** Bedroom `Drop` sprites can have transparent margins and `WarmOakDemo.Pixel` uses `610 - y`; `SpriteRect` and `InkRect` must align pixel-for-pixel with `HouseDemo`'s `RoomCanvas` overlay.
- **Kitchen `Focus` panel overlap:** When Kitchen cabinet detail panel (`Rect(16, 119, 566, 448)`) covers a loose room item, route that target to `ReturnToRoom` (highlighting the close button `Rect(526, 129, 44, 36)`) rather than glowing on top of the open cabinet view.
- **Duplicate UI control highlights & dropdown overlap:** When multiple hinted items are in a closed basket or outside an open cabinet, pulse `Gom [G]` / `Phòng` / close button once per frame; during 5s pin with cursor off the hint button, collapse the dropdown so Bathroom's upper-right wall cabinet stays unobstructed.

---

### Task 1: Shared Pixel-Art Spotlight & Pulse Helper (`ItemGuideUI`)

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Shared/View/ItemGuideUI.cs`

**Interfaces:**
- Consumes: `RoomCanvas.Fill`, `RoomCanvas.Tile`, `RoomCanvas.Image` (`Shared/View/RoomCanvas.cs`).
- Produces:
  - `ItemGuideUI.DrawSpotlight(RoomCanvas ui, Rect focusRect, Rect spriteRect, Sprite sprite, bool flipX, float time)`
  - `ItemGuideUI.DrawFramePulse(RoomCanvas ui, Rect rect, float time, int accent = 0xffd391)`
  - `ItemGuideUI.ClearGlowCache()`

- [ ] **Step 1:** Add cached `GlowPack` (`Texture2D outline`, `Texture2D fill`) generation in `ItemGuideUI.cs` reading `sprite.rect` pixels (`alpha >= 0.25f`), generating a 2px padded pixel-art silhouette outline texture and exact opaque fill texture (`FilterMode.Point`, `HideFlags.HideAndDontSave`), with safe fallback when `texture == null || !texture.isReadable` and domain-reload reset via `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- [ ] **Step 2:** Implement `DrawSpotlight(RoomCanvas ui, Rect focusRect, Rect spriteRect, Sprite sprite, bool flipX, float time)`: guard `ui == null || focusRect.width <= 0 || focusRect.height <= 0`; draw pulsing soft warm-gold halo (min `26 × 26`, padded `+4px`), cached 2px silhouette outline around `spriteRect` (scaled by `spriteRect / sprite.rect` and honoring `flipX`), crisp re-drawn sprite on top, pulsing warm-white brightening wash (`alpha 0.24..0.44`) strictly over the opaque silhouette, and pulsing high-contrast golden corner brackets.
- [ ] **Step 3:** Implement `DrawFramePulse(RoomCanvas ui, Rect rect, float time, int accent = 0xffd391)` for pulsing UI controls/basket slots (guard `ui == null || rect.width <= 0 || rect.height <= 0`).
- [ ] **Step 4:** Run `dotnet build "D:\LT Game\BeOCD\FG_BeOCD\Assembly-CSharp.csproj" -nologo -v minimal`. Expected: `Build succeeded. 0 Warning(s), 0 Error(s)`.

---

### Task 2: Room Read-Only Bounds Helpers & Standalone Bathroom `Kiểm tra` Glow

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakRail.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/View/DrawRoom.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/View/DrawControls.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/PickUpItem.cs`

**Interfaces:**
- Consumes: `ItemGuideUI.DrawSpotlight` (Task 1).
- Produces:
  - `LivingDemo.SpriteOf(int i) -> Sprite`, `LivingDemo.Flipped(int i) -> bool`, `LivingDemo.VisibleProp(int i) -> bool`
  - `WarmOakDemo.SpriteRect(Drop d) -> Rect`, `WarmOakDemo.InkRect(Drop d) -> Rect`
  - `WarmOakRail.ShirtRect(int slot) -> Rect`, `WarmOakRail.SlotSprite(int slot) -> Sprite`

- [ ] **Step 1:** Add `SpriteOf`, `Flipped`, `VisibleProp` to `LivingDemo.cs`.
- [ ] **Step 2:** Add `SpriteRect(Drop d)` and `InkRect(Drop d)` to `WarmOakDemo.cs`, plus `ShirtRect(int slot)` and `SlotSprite(int slot)` to `WarmOakRail.cs`.
- [ ] **Step 3:** Update Bathroom standalone `lit` rendering:
  - In `DrawRoom.cs`, remove the dark `0x8f663b` card behind `lit` and replace lines 129–138's 2px brackets with `ItemGuideUI.DrawSpotlight(canvas, mark, mark, BathGrid.Unfolded(lit, Grid.spots[lit]) ? null : props[lit], false, Time.unscaledTime)`.
  - In `DrawControls.cs`, extend `Notify` duration to `4.5f` when `highlight >= 0` and draw `ItemGuideUI.DrawSpotlight(canvas, rect, rect, s, false, Time.unscaledTime)` when `lit == i` on a cabinet shelf.
  - In `PickUpItem.cs`, mark `dirty = true` inside `UpdatePointer()` while `lit >= 0` so the standalone highlight animates smoothly until dismissed or expired.
- [ ] **Step 4:** Run `dotnet build "D:\LT Game\BeOCD\FG_BeOCD\Assembly-CSharp.csproj" -nologo -v minimal`. Expected: `Build succeeded. 0 Warning(s), 0 Error(s)`.

---

### Task 3: House 01 Hint Target Tracking, 4-Item Hover/Pin Spotlight & Lan Letter Glow

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/House01/HouseVisit.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/HouseDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/Actions/EnterRoom.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/Actions/HandleInput.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/Actions/HandOver.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/HouseUI.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/Actions/CheckLetters.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/View/DrawLetters.cs`

**Interfaces:**
- Consumes: `ItemGuideUI.DrawSpotlight`, `ItemGuideUI.DrawFramePulse` (Task 1), room helpers (Task 2), `BasketUI.GatherButton`, `BasketUI.SlotRect`.
- Produces:
  - `HouseVisit.HintKind`, `HouseVisit.HintTarget`, `HouseVisit.hintTargets` (`List<HintTarget>`)
  - `HouseVisit.FindClue(out Vector2 point, out HintTarget target)`
  - `HouseDemo.RoomHintActive` (`bool`, for tests) and `"room_hint"` command

- [ ] **Step 1:** In `HouseVisit.cs`, add `HintKind` (`RoomItem`, `BasketSlot`, `ClosedBasket`, `ReturnToRoom`), `HintTarget`, and `public readonly List<HintTarget> hintTargets = new();`. Populate `hintTargets` in lockstep with `left` in `CheckLivingRoom`, `CheckKitchen`, `CheckBedroom`, `CheckBathroom`, and `CheckBasket`, handling open/closed basket slots, Bathroom `View != 0` (`Rect(424, 12, 136, 36)`), Kitchen `Focus` overlap with `Rect(16, 119, 566, 448)` (`Rect(526, 129, 44, 36)`), and skipping/guarding empty rects.
- [ ] **Step 2:** In `HouseDemo.cs`, `EnterRoom.cs`, `HandleInput.cs`, `HandOver.cs`, add `float roomHintUntil;` (with `public bool RoomHintActive => Time.unscaledTime < roomHintUntil;`), reset it on room entry/exit, start, letter/review open, and handle `case "room_hint":` to toggle a 5-second pin (`5f`).
- [ ] **Step 3:** In `HouseUI.cs` `RoomBar()`, reset `roomHintUntil = 0` when `done`; register `buttons.Add((area, "room_hint"))` when `!done && !Current.Busy`; style `area` when hovered or pinned; draw up to 4 spotlights/frame pulses (deduplicating `ClosedBasket` and `ReturnToRoom`) when `hovering || pinned` BEFORE drawing the hover-only dropdown box; include any `ReturnToRoom`/`ClosedBasket` note and `"Bấm để giữ sáng 5 giây"` / `"Đang giữ sáng · Bấm để tắt"` cue in the hover dropdown.
- [ ] **Step 4:** In `CheckLetters.cs` and `DrawLetters.cs`, add `FindClue(out Vector2 point, out HintTarget target)` returning the clued shirt/cutlery/book target (including basket slot/button if inside bag), and draw its spotlight/frame pulse in `DrawLetters.cs` beneath the bouncing arrow.
- [ ] **Step 5:** Run `dotnet build "D:\LT Game\BeOCD\FG_BeOCD\Assembly-CSharp.csproj" -nologo -v minimal`. Expected: `Build succeeded. 0 Warning(s), 0 Error(s)`.

---

### Task 4: Regression Checks (`HouseCheck.cs`) & Full Verification

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/House01/Editor/HouseCheck.cs`

**Interfaces:**
- Consumes: `HouseVisit.hintTargets`, `HouseVisit.HintKind`, `HouseDemo.RoomHintActive`.

- [ ] **Step 1:** Add assertions in `HouseCheck.Bath()` verifying that before cleaning Bathroom, `demo.Current.hintTargets.Count == demo.Current.left.Count`, the first 4 targets are valid `RoomItem` rects with positive width/height and non-null sprites, clicking `"Còn X món · Gợi ý"` (`new V(998, 34)`) activates `demo.RoomHintActive`, clicking again toggles it off, and when inside Mirror view (`Key.M`) floor targets report `HintKind.ReturnToRoom` without zero-sized rects.
- [ ] **Step 2:** Build both `Assembly-CSharp.csproj` and `Assembly-CSharp-Editor.csproj` cleanly via `dotnet build` and verify `git diff --stat` shows only our scoped changes plus pre-existing uncommitted work untouched.
- [ ] **Step 3:** Run a fresh whole-diff self-review (or subagent code review) against every item in Review Focus and the Spec.

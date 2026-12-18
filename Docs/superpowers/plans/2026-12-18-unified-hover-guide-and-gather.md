# Unified Hover Preview & Single-Key Gather Basket Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Unify hover highlight + left-side item preview card (`ItemGuideUI`) and single-button `[G]` gather + 6-slot right-side carry basket (`BasketUI` + `CarryBasket`) across all 4 rooms (Kitchen, Bathroom, Living Room, Bedroom) and House 01, removing the separate `[B]` button and hotkey everywhere.

**Architecture:** Add two shared `RoomCanvas` UI modules under `Assets/_Game/Shared/` (`View/ItemGuideUI.cs` and `Carry/BasketUI.cs`), upgrade `RoomCanvas.Image` to slice `sprite.rect` UVs for atlas sub-sprites, add `CarryBasket.ToggleGather()`, then wire Kitchen, Bathroom, Living Room, Bedroom, and `House01` onto those shared modules. Rebuild `Bedroom.unity` (for `Drop.suggestion`) and House 01 room prefabs (`HouseScene.Build`), and verify via all 5 Unity batch PlayCheck suites.

**Tech Stack:** Unity `6000.6.0f1`, C#, URP 2D, Unity Input System, Newtonsoft.Json (`JObject`), `RoomCanvas` (`1280 × 720` WorldSpace Canvas), Unity batch PlayMode checks (`D:\Python\6000.6.0f1\Editor\Unity.exe`).

**Spec:** `Docs/superpowers/specs/2026-12-18-unified-hover-guide-and-gather-design.md`

## Global Constraints

- Coordinate space is fixed `1280 × 720` top-left pixels via `RoomCanvas` positioned at `(roomCamera.transform.position.x, roomCamera.transform.position.y, 0)`.
- Hover tint constant is `new Color(1f, 0.94f, 0.6f, 1f)` (`ItemGuideUI.HoverTint`) in all 4 rooms.
- Hover clears on press, drop commit, cancel, and reset, and only activates when the pointer moves while idle.
- Full left preview card rect is `Rect(40, 234, 204, 212)`; compact cabinet-view preview card rect is `Rect(1062, 514, 208, 78)`.
- Single bottom-left gather button rect is `Rect(32, 616, 122, 52)` (icon + live `X/6` count; label `"Gom [G]"` / `"Dừng [G]"` below); no `[B]` button or `Key.B` anywhere.
- Right-side 2×3 basket panel rect is `Rect(1062, 146, 208, 360)` with 6 slots (`93 × 94` at `SlotRect(k) = Rect(1070 + (k % 2) * 99, 190 + (k / 2) * 102, 93, 94)`).
- Never stage or modify unrelated pre-existing dirty `.meta` files under `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Sprites/`.

## Review Focus

- **Atlas sub-sprite preview clipping:** Hovering a Bedroom hanging shirt (`WarmOakRail`) must render only that single `32 × 68` frame inside `ItemGuideUI`, not the full `288 × 68` sprite sheet — pinned in Task 1 & Task 5.
- **No overlap with Bathroom open cabinet doors (`x = 220..1058`):** In Mirror/Vanity view, `BasketUI.Panel` (`x = 1062..1270`) and `ItemGuideUI.CompactCard` (`x = 1062..1270, y = 514..592`) stay strictly right of `x = 1058`, and pressing `Key.B` has no effect — pinned in Task 3.
- **Bedroom basket items never collide or fake room completion:** A `Drop` inside `Bedroom.Bag` must be skipped by `WarmOakGrid` collision/drawer-path checks, counted as remaining by `HouseVisit.CheckBedroom()`, and restored back into its basket slot on `Esc` or invalid drop — pinned in Task 5 & Task 6.
- **Pixel-exact regression tests remain green:** `WarmOakPlayCheck` (`02_Open == 19_OriginalRail`, `02_Open == 11_Reverse`, `13_Rearranged == 14_RoundTrip`) and `BathV3PlayCheck` (`01_Room == 05_Return`) must pass unchanged because idle hover clears on drop/cancel and empty basket closes on cabinet exit — pinned in Task 3 & Task 5.
- **Cabinet exit basket visibility rule:** Closing a cabinet (`View -> 0`) collapses the basket when empty (`Bag.Count == 0`) and keeps it visible when non-empty (`Bag.Count > 0`), while `Esc` closes cabinet first, then basket, then leaves room — pinned in Task 2, Task 3, Task 6.

---

### Task 1: Shared UI Modules & `CarryBasket` Single-Key Helper

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Shared/View/RoomCanvas.cs`
- Modify: `FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs`
- Create: `FG_BeOCD/Assets/_Game/Shared/View/ItemGuideUI.cs`
- Create: `FG_BeOCD/Assets/_Game/Shared/Carry/BasketUI.cs`

**Interfaces:**
- Produces in `BeOCD.RoomCanvas`:
  - `public void Image(Rect r, Sprite sprite, Color? color = null)` — computes normalized UV from `sprite.rect` when `sprite != null` so sub-rect atlas sprites render only their frame.
- Produces in `BeOCD.Carry.CarryBasket`:
  - `public void ToggleGather()` — calls `SetCollecting(!Collecting)`.
- Produces in `BeOCD.ItemGuideUI`:
  - `public static readonly Color HoverTint = new Color(1f, 0.94f, 0.6f, 1f);`
  - `public static readonly Rect FullCard = new Rect(40, 234, 204, 212);`
  - `public static readonly Rect CompactCard = new Rect(1062, 514, 208, 78);`
  - `public static void Draw(RoomCanvas ui, Sprite sprite, string label, string suggestion, bool compact = false)`
- Produces in `BeOCD.Carry.BasketUI`:
  - `public readonly struct SlotView { public readonly Sprite sprite; public readonly string caption; public readonly bool selected; public readonly bool hidden; ... }`
  - `public static readonly Rect GatherButton = new Rect(32, 616, 122, 52);`
  - `public static readonly Rect Panel = new Rect(1062, 146, 208, 360);`
  - `public static Rect SlotRect(int index)` (`1070 + (index % 2) * 99, 190 + (index / 2) * 102, 93, 94`)
  - `public static bool OverGather(Vector2Int point)`
  - `public static bool OverPanel(CarryBasket bag, Vector2Int point)`
  - `public static int SlotAt(CarryBasket bag, Vector2Int point)`
  - `public static Rect IconRect(Sprite sprite, Rect slot, bool withCaption = false)`
  - `public static void DrawGatherButton(RoomCanvas ui, CarryBasket bag, Vector2Int cursor)`
  - `public static void DrawPanel(RoomCanvas ui, CarryBasket bag, Func<string, SlotView> describe, int highlightSlot = -1, Action<int, Rect> onSlot = null)`

- [ ] **Step 1: Update `RoomCanvas.Image` to slice `sprite.rect` UVs**

Edit `FG_BeOCD/Assets/_Game/Shared/View/RoomCanvas.cs`: when `sprite != null`, compute `uv = new Rect(sprite.rect.x / sprite.texture.width, sprite.rect.y / sprite.texture.height, sprite.rect.width / sprite.texture.width, sprite.rect.height / sprite.texture.height)` and pass it to `Tile(...)`; when `sprite == null`, keep `Texture2D.whiteTexture` and `new Rect(0, 0, 1, 1)`.

- [ ] **Step 2: Add `ToggleGather()` to `CarryBasket.cs`**

Edit `FG_BeOCD/Assets/_Game/Shared/Carry/CarryBasket.cs`: add `public void ToggleGather() => SetCollecting(!Collecting);`. Keep `SetCollecting` and `SetVisible` intact.

- [ ] **Step 3: Create `ItemGuideUI.cs`**

Create `FG_BeOCD/Assets/_Game/Shared/View/ItemGuideUI.cs` in namespace `BeOCD`. Implement `HoverTint`, `FullCard`, `CompactCard`, and `Draw(RoomCanvas ui, Sprite sprite, string label, string suggestion, bool compact = false)`:
- Colors: card bg `0x34333e`, border `0x766353`, art bg `0x39504d`, title `0xffd391`, suggestion `0xb5dfa6`.
- Full card art box: `Rect(card.x + 8, card.y + 8, 188, 128)`; compact card art box: `Rect(card.x + 6, card.y + 6, 58, 66)`.
- Sprite sizing uses `sprite.rect.width` and `sprite.rect.height` with `scale = Mathf.Min(4f, (art.width - 10) / sw, (art.height - 10) / sh)`, centered inside `art`, drawn via `ui.Image(...)`.
- Title font size `18` (full) / `14` (compact); suggestion font size `13` (full) / `12` (compact). Skip drawing if `sprite == null`.

- [ ] **Step 4: Create `BasketUI.cs`**

Create `FG_BeOCD/Assets/_Game/Shared/Carry/BasketUI.cs` in namespace `BeOCD.Carry`. Implement `SlotView`, geometry constants (`GatherButton`, `Panel`, `SlotRect`), hit helpers (`OverGather`, `OverPanel`, `SlotAt`), `IconRect`, `DrawGatherButton`, and `DrawPanel`:
- `DrawGatherButton`: renders Kitchen-style button card at `GatherButton` (gold fill `0xffd391` / border `0xc88040` when `bag.Collecting`; hover `0x504957`; idle `0x393844` with border `0xffd391` if `bag.Visible` else `0x625a64`), draws the 3-column gather icon at `x = 46..90, y = 626..657`, live count `bag.Count + "/" + bag.Capacity` at `Rect(98, 618, 48, 48)` (size 15), and label `bag.Collecting ? "Dừng [G]" : "Gom [G]"` at `Rect(GatherButton.x, GatherButton.yMax + 3, GatherButton.width, 22)` (size 13, color `0xffd391`).
- `DrawPanel`: renders `Panel` (`0x363440`, border `0x796258`), title `"GIỎ ĐỒ   " + bag.Count + "/" + bag.Capacity` at `Rect(Panel.x, Panel.y + 5, Panel.width, 32)` (size 16, `0xffd391`), and loops `k = 0..bag.Capacity - 1` drawing each `SlotRect(k)` (`0x364948`, border `0xffd391` if `highlightSlot == k` else `0x698273`), slot index `(k + 1)` top-left (`0xb5dfa6`, size 12). If `bag[k]` is non-null, calls `describe(bag[k])`; unless `view.hidden` or `view.sprite == null`, highlights selected slot (`0x705449`, border `0xffd391`), draws sprite with `IconRect(view.sprite, r, !string.IsNullOrEmpty(view.caption))`, optional bottom caption (size 12, `0xffefdc`), and invokes `onSlot?.Invoke(k, r)`.

- [ ] **Step 5: Verify compilation**

Run Unity batch compile check (via Task 2 verification or `-batchmode -quit` compile) once Task 2 wires Kitchen.

---

### Task 2: Migrate Kitchen to Shared `ItemGuideUI` & `BasketUI` (Remove `[B]`)

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/UseBasket.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/OpenCabinet.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/PickUpItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/Actions/PlaceItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/KitchenDrag.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawRoom.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawCabinet.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawRack.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/DrawControls.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/View/ShowHint.cs`
- Test: `FG_BeOCD/Assets/_Game/Rooms/Kitchen/Editor/KitchenPlayCheck.cs`

**Interfaces:**
- Consumes: `ItemGuideUI.HoverTint`, `ItemGuideUI.Draw`, `BasketUI.*`, `CarryBasket.ToggleGather()`.
- Produces on `KitchenDemo`: `public void SetBasket(CarryBasket shared)` (allows optional shared session basket; defaults to `new CarryBasket()`).

- [ ] **Step 1: Update Kitchen tests (`KitchenPlayCheck.cs`) for single `[G]` button and no `[B]`**

In `KitchenPlayCheck.cs` around line 545:
- Replace `Click(162, 643)` (old Basket `[B]` button) with `Click(P.RoundToInt(BasketUI.GatherButton.center))` to verify clicking the single Gather button toggles collecting off and collapses the basket while retaining all 6 items.
- Add assertion: `Tap(Key.B)` leaves `demo.Bag.Visible` unchanged (`false`), then `Tap(Key.G)` reopens the basket (`Bag.Visible && Bag.Collecting`), and `Tap(Key.Escape)` closes the basket (`!Bag.Visible`).
- Add assertion: dragging item 33 to `P.RoundToInt(BasketUI.SlotRect(0).center)` stores it in slot 0.

- [ ] **Step 2: Remove `[B]` and migrate Kitchen input/actions to `BasketUI`**

- `KitchenDemo.cs`: remove `Gather`, `Basket`, `Panel`, `Slot(j)` constants; remove `Key.B` branch in `Update()`; on `EscapePressed` when `Bag.Visible`, call `Bag.SetVisible(false)` directly; add `public void SetBasket(CarryBasket shared)`.
- `UseBasket.cs`: update `GatherMode()` to call `Cancel(); Bag.ToggleGather();`; remove `BagMode()`.
- `OpenCabinet.cs`: in `OpenDoor(int n)`, when `!Focus` (exiting back to room view, `n == 0`), if `Bag.Count == 0` call `Bag.SetVisible(false)`.
- `PickUpItem.cs`: in `Press(P p)`, replace `Gather.Contains(p)` with `BasketUI.OverGather(p)`, remove `Basket.Contains(p)`, replace `Panel.Contains(p)` with `BasketUI.OverPanel(Bag, p)`.
- `PlaceItem.cs`: in `Destination(int i, P p)`, use `BasketUI.OverPanel(Bag, p)` and `BasketUI.SlotAt(Bag, p)` (if `slot < 0`, return `"Thả vào ô giỏ"`).
- `KitchenDrag.cs`: use `BasketUI.IconRect(gripSprite, grip, Utensil(i))` in `BeginGrip`, and `BasketUI.SlotRect(plan.slot)` in `DragFeedback`.

- [ ] **Step 3: Migrate Kitchen views to `ItemGuideUI` & `BasketUI`**

- `DrawRoom.cs`, `DrawCabinet.cs`, `DrawRack.cs`: replace inline hover colors with `ItemGuideUI.HoverTint`.
- `ShowHint.cs`: replace `ItemGuide(int i)` body with `ItemGuideUI.Draw(ui, Normal(i), Grid.labels[i], suggestion, Focus)`. Update `DrawHint()`: replace `Gather.Contains(cursor)` with `BasketUI.OverGather(cursor)` and remove `Basket.Contains(cursor)` branch.
- `DrawControls.cs`: remove `DrawBag()`, replace Gather/Basket icon drawing in `Controls()` with `BasketUI.DrawGatherButton(ui, Bag, cursor)`, and in `Draw()` replace `Panel`/`DrawBag()` with `layers.Add((BasketUI.Panel, null, -1))` + `BasketUI.DrawPanel(ui, Bag, describe, highlightSlot, (k, r) => Register(itemIndex, r, null))`.

- [ ] **Step 4: Run `KitchenPlayCheck.Run` in Unity batch mode**

Run:
```powershell
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.KitchenV3.KitchenPlayCheck.Run -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\KitchenPlayCheck.log"
```
Expected: Exit code `0`, log contains `Kitchen batch exit 0` and all `Kitchen PASS` lines.

- [ ] **Step 5: Commit Task 1 + Task 2**

Stage only the modified/created files in `Shared/` and `Rooms/Kitchen/` and commit with message `"Unify hover preview and single-G basket UI in Shared and Kitchen"`.

---

### Task 3: Migrate Bathroom to Shared `ItemGuideUI` & `BasketUI` (Remove `[B]`)

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/BathGrid.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/BathroomV3.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/UseBasket.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/OpenCabinet.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/PickUpItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Actions/PlaceItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/View/DrawRoom.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/View/DrawControls.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/View/ShowHint.cs`
- Test: `FG_BeOCD/Assets/_Game/Rooms/Bathroom/Editor/BathV3PlayCheck.cs`

**Interfaces:**
- Consumes: `ItemGuideUI.HoverTint`, `ItemGuideUI.Draw`, `BasketUI.*`, `CarryBasket.ToggleGather()`.
- Produces on `BathGrid`: `public Zone HomeZone(int i) => Model[i].start;`
- Produces on `BathroomV3`: `public void SetBasket(CarryBasket shared)`, `public int Hovered => hover;`

- [ ] **Step 1: Update `BathV3PlayCheck.cs` for single `[G]`, right-side `BasketUI` slots, and hover preview**

In `BathV3PlayCheck.cs`:
- Replace `new P(BathGrid.TrayX(k), 640)` / `655` with `P.RoundToInt(BasketUI.SlotRect(k).center)`.
- Replace lines 362–369 (`Tap(Key.G)`, `Tap(Key.B)`, `Click(220, 630)`): verify `Tap(Key.G)` turns off collecting & hides bag (`!bag.Collecting && !bag.Visible && bag.Count == 6`), verify `Tap(Key.B)` does NOT open bag (`!bag.Visible`), then `Click(P.RoundToInt(BasketUI.GatherButton.center))` opens bag + collecting (`bag.Visible && bag.Collecting && demo.Bounds(gel).width > 0`).
- Replace line 443 (`Tap(Key.B)` before manual drag to slot 4) with `Tap(Key.G)` (and assert `bag[4] == demo.ids[serum]`).
- Replace line 451 (`Click(99, 634)`) with `Click(P.RoundToInt(BasketUI.GatherButton.center))`.
- Replace line 493 (`Tap(Key.B)` before `05_Return`) with `Tap(Key.Escape)` (or `if (bag.Visible) Tap(Key.Escape)` — wait: after returning all 28 items, `bag.Count == 0`, so exiting the last cabinet already auto-hid `bag`, making `05_Return.png` match `01_Room.png` pixel-for-pixel!).
- Add hover check: move pointer over `serum` while idle -> verify `demo.Hovered == serum` and capture `07_HoverGuide`; move pointer to `(100, 100)` -> verify `demo.Hovered == -1`.

- [ ] **Step 2: Expose `HomeZone(int i)` on `BathGrid.cs` and add `SetBasket` on `BathroomV3.cs`**

- `BathGrid.cs`: add `public Zone HomeZone(int i) => Model[i].start;`.
- `BathroomV3.cs`: remove `GatherButton`, `BagButton`, `Tray` rects; remove `Key.B` from `Update()`; on `EscapePressed` when `View == 0 && Bag.Visible`, call `Bag.SetVisible(false); Draw();`; add `public void SetBasket(CarryBasket shared)` and `public int Hovered => hover;`.

- [ ] **Step 3: Update Bathroom actions to `BasketUI`**

- `UseBasket.cs`: `ToggleCollect()` switches to `View == 0` if needed, clears selection/hover/lit/message, calls `Bag.ToggleGather()`; remove `ToggleBag()`.
- `OpenCabinet.cs`: in `Switch(int view, int selected = -1)`, when `view != 0` set `Collecting = false; Visible = true;`; when `view == 0 && Bag.Count == 0` set `Bag.SetVisible(false)`.
- `PickUpItem.cs`: in `Press`, check `BasketUI.OverGather(p)`, remove `BagButton.Contains(p)`; in `OverButton`, replace `GatherButton`/`BagButton` with `BasketUI.OverGather(p)`; in `UpdatePointer`, clear `hover = -1` on drag commit/cancel and keep `hover = Pick(p)` on mouse movement while idle.
- `PlaceItem.cs`: in `Destination`, replace `Bag.Visible && Tray.Contains(p)` with `BasketUI.OverPanel(Bag, p)` and `int slot = BasketUI.SlotAt(Bag, p)` (return error `"Thả vào ô giỏ"` when `slot < 0`).

- [ ] **Step 4: Update Bathroom views to `ItemGuideUI` & `BasketUI`**

- `DrawRoom.cs`: on room sprites (line 96), when not projecting `Held`, tint with `hover == i && Held < 0 ? ItemGuideUI.HoverTint : Color.white` (remove the old box drawn behind hovered items during `Bag.Collecting` so hover visual matches Kitchen identically!).
- `DrawControls.cs`:
  - Replace `GatherButton` / `BagButton` / horizontal `Tray` in `DrawButtons()` with `BasketUI.DrawGatherButton(canvas, Bag, cursor)`.
  - In `DrawStoredItems()`, skip `row == 0` (basket items are now rendered via `BasketUI.DrawPanel`), apply `hover == i && Held < 0 ? ItemGuideUI.HoverTint : Color.white` on cabinet shelf items (`row > 0`), and call `BasketUI.DrawPanel(canvas, Bag, describe, highlightSlot, (k, r) => Register(itemIndex, r))` when `Bag.Visible`!
- `ShowHint.cs`:
  - When `hover >= 0 && Held < 0 && Selected < 0`, compute `suggestion = close[hover] ? (Grid.personal[hover] ? "Tủ gương" : "Tủ lavabo") : BathGrid.Labels[(int)Grid.HomeZone(hover)]` and call `ItemGuideUI.Draw(canvas, close[hover] ? close[hover] : props[hover], labels[hover], suggestion, compact: View != 0)`.
  - Fix bottom hint rect to `new Rect(200, 675, 880, 30)` (matching Kitchen, since the bottom horizontal tray is gone!), remove old `hintY = Bag.Visible ? 568 : 620` workaround, and add `if (BasketUI.OverGather(cursor)) hint = Bag.Collecting ? "Dừng gom" : "Gom đồ vào giỏ";`.

- [ ] **Step 5: Run `BathV3PlayCheck.Run` in Unity batch mode**

Run:
```powershell
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.BathV3.BathV3PlayCheck.Run -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\BathV3PlayCheck.log"
```
Expected: Exit code `0`, including `All 28 restored pixel-for-pixel` PASS and hover guide capture.

- [ ] **Step 6: Commit Task 3**

Stage `Rooms/Bathroom/` files and commit with message `"Unify Bathroom hover preview and single-G basket UI"`.

---

### Task 4: Migrate Living Room to `RoomCanvas`, Shared `ItemGuideUI`, & Shared `BasketUI` (Remove `[B]`)

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingLayout.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/LivingDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PickUpItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Actions/PlaceItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/View/SortLayers.cs`
- Test: `FG_BeOCD/Assets/_Game/Rooms/LivingRoom/Editor/LivingCheck.cs`

**Interfaces:**
- Consumes: `RoomCanvas`, `ItemGuideUI.HoverTint`, `ItemGuideUI.Draw`, `BasketUI.*`, `CarryBasket.ToggleGather()`.
- Produces on `LivingLayout`: `public readonly string[] suggestions;` (55 Vietnamese area suggestions parsed from `states["02_Arranged"]`), `public void SetBasket(CarryBasket shared)`.
- Produces on `LivingDemo`: `public int Hovered => hover;`, `public void SetBasket(CarryBasket shared)`.

- [ ] **Step 1: Update `LivingCheck.cs` for `BasketUI` slot positions, single `[G]`, and hover guide**

In `LivingCheck.cs`:
- Update `Move()` basket pickup point (line 173) from `new P(60, 132 + G.Bag.Find(name) * 90)` to `P.RoundToInt(BasketUI.SlotRect(G.Bag.Find(name)).center)`.
- Update `CheckSofa()` and `DinoOrange` bag drop points (`new P(65, 132)`, `222`, `312`, `new P(64, 120)`) to `P.RoundToInt(BasketUI.SlotRect(k).center)`.
- Update lines 443–453: verify `Key.G` enables collecting + opens basket, click `BK_05` stores it, `Key.B` does NOT hide basket, `Key.G` turns off collecting & hides basket, clicking `BasketUI.GatherButton.center` reopens basket, and dragging `BK_05` out onto `Surface.Second` empties basket.
- Add hover check: move pointer over `Grip(G.Index("Flowers"))` while idle -> verify `demo.Hovered == G.Index("Flowers")` and `G.suggestions[demo.Hovered] == "Bàn trà"`, capture `06_HoverGuide`.

- [ ] **Step 2: Parse `suggestions` in `LivingLayout.cs` and switch `Slot` to `BasketUI`**

- In `LivingLayout.cs`:
  - Change `Bag` from `readonly` field to `public CarryBasket Bag { get; private set; } = new CarryBasket();` with `public void SetBasket(CarryBasket shared)`.
  - Add `public readonly string[] suggestions;` populated in constructor from `data["states"]["02_Arranged"][ids[i]]`:
    - `drawer != null` -> `"Ngăn tủ TV"`
    - `pose == "up"` -> `"Giỏ đựng ô"`
    - `id is "Cup0" or "Cup1" or "Teapot"` -> `"Khay trà"`
    - `id is "Art0" or "Art1" or "Clock"` -> `"Tường"`
    - `z == 0` -> `"Sàn"`
    - `z == 16` -> `"Hộc tủ TV"`
    - `z == 55 && v > 120` -> `"Kệ TV"`
    - `z == 45` -> `"Bàn trà"`
    - `z == 46` -> `"Sofa"`
    - `z == 57` -> `"Bàn cạnh sofa"`
    - `z == 80` -> `"Bệ cửa sổ"`
    - `z >= 180` -> `"Nóc kệ sách"`
    - else -> `"Kệ sách"`
- In `LivingRoom/Actions/PlaceItem.cs`:
  - Remove old left-strip `Slot(P point)`; delegate `Slot(P point) => BasketUI.SlotAt(Bag, point);`.
  - In `Resolve`: if `BasketUI.OverPanel(Bag, cursor)`, return `slot >= 0 ? Store(i, slot) : default;` (never falls through to room behind the basket panel!).

- [ ] **Step 3: Wire `RoomCanvas`, hover tracking, hover tint, `ItemGuideUI`, and `BasketUI` in `LivingDemo.cs`, `PickUpItem.cs`, and `SortLayers.cs`**

- `LivingDemo.cs`:
  - Remove `Key.B` / `bDown` and remove `OnGUI()`.
  - Initialize `RoomCanvas ui` in `Awake()` (`ui.root.name = "Living • 1280 × 720"`, `sortingOrder = 6000`, positioned at `roomCamera.transform.position` x/y).
  - Track `int hover = -1; P cursor;`; expose `public int Hovered => hover;` and `public void SetBasket(CarryBasket shared) => Grid.SetBasket(shared);`.
  - In `Update()`: `Key.G` calls `Grid.Bag.ToggleGather()`; clear `hover = -1` on press, drag start, commit, cancel, or `OnDisable`; when `!Drag.Active && Drag.Inside && Drag.Point != cursor`, update `hover = Pick(Drag.Point)` and `cursor = Drag.Point`. Call `DrawUI()` at end of `Update()`!
  - `DrawUI()` draws on `ui`:
    - Optional top-left group score when `ShowGroupScore` (`"Bốn Mùa   ·   " + Grid.Seasons() + " / 4"`).
    - `BasketUI.DrawGatherButton(ui, Grid.Bag, cursor)`.
    - When `Grid.Bag.Visible`: `BasketUI.DrawPanel(ui, Grid.Bag, describe, highlightSlot)` where `describe` resolves `art[Grid.ids[i]]` and hides item if `Drag.Moving && Drag.Item == i`.
    - When `hover >= 0 && !Drag.Active`: `ItemGuideUI.Draw(ui, hoverSprite, Grid.labels[hover], Grid.suggestions[hover])`.
    - Bottom hint label at `Rect(200, 675, 880, 30)` (matching Kitchen/Bathroom palette & font size 16).
- `PickUpItem.cs`:
  - In `Press(P p)`: check `BasketUI.OverGather(p)` -> `Grid.Bag.ToggleGather(); return;`; if `BasketUI.OverPanel(Grid.Bag, p)` and `Pick(p) < 0` -> `return;` (don't click through panel into drawers).
  - In `Pick(P p)`: use `BasketUI.SlotAt(Grid.Bag, p)` first.
- `SortLayers.cs`:
  - In `Render`: line 72 tint becomes `bad ? new Color(1, .45f, .42f, .86f) : picked ? new Color(.73f, 1, .84f, .94f) : (!initial && !moving && hover == i ? ItemGuideUI.HoverTint : Color.white)`.

- [ ] **Step 4: Run `LivingCheck.Run` in Unity batch mode**

Run:
```powershell
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.LivingRoom.LivingCheck.Run -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\LivingCheck.log"
```
Expected: Exit code `0`, log contains `Living batch exit 0` and all `Living PASS` lines.

- [ ] **Step 5: Commit Task 4**

Stage `Rooms/LivingRoom/` files and commit with message `"Migrate Living Room HUD to shared hover preview and single-G basket UI"`.

---

### Task 5: Add Shared `ItemGuideUI` & Single-Key `[G]` `BasketUI` to Bedroom

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Rules/BedroomItems.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Editor/WarmOakScene.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakRail.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakGrid.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Rules/CheckCollision.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakDetails.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/View/DrawDrawer.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/OpenFurniture.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/WarmOakDemo.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/PickUpItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Actions/PlaceItem.cs`
- Modify: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/View/DrawItems.cs`
- Test: `FG_BeOCD/Assets/_Game/Rooms/Bedroom/Editor/WarmOakPlayCheck.cs`

**Interfaces:**
- Consumes: `RoomCanvas`, `ItemGuideUI.HoverTint`, `ItemGuideUI.Draw`, `CarryBasket`, `BasketUI.*`.
- Produces on `WarmOakDemo.Drop`: `public string suggestion;`, `[NonSerialized] public bool inBasket;`
- Produces on `WarmOakRail`: `public int PickSlot(Vector2Int point)`, `public Sprite FrontSprite(int shirtId)`, `public void SetHover(int slot)`
- Produces on `WarmOakDemo`: `public CarryBasket Bag { get; private set; }`, `public void SetBasket(CarryBasket shared)`, `public Drop HoveredDrop => hoverDrop;`, `public int HoveredShirt => hoverShirt;`

- [ ] **Step 1: Add Bedroom hover & `[G]` basket test cases to `WarmOakPlayCheck.cs`**

In `WarmOakPlayCheck.cs` (add optional `Key key = Key.None` parameter to `Pointer` for `Key.G`/`Key.B` testing, and add after existing checks before final Reset):
- Hover test on `laptop` (`IT_02`): move pointer onto `At(laptop.location) + Solid(laptop)` -> verify `demo.HoveredDrop == laptop && laptop.suggestion == "Mặt bàn"`, capture `21_HoverItem`.
- Hover test on hanging shirt slot 0 (with wardrobe open): move pointer onto `At(rail.Hook(0) + new Vector2Int(0, 20))` -> verify `demo.HoveredShirt == 0`, capture `22_HoverShirt`.
- Gather `[G]` test: press `Key.G` -> verify `demo.Bag.Collecting && demo.Bag.Visible`; click `chair` -> verify rejected (`Bag.Count == 0 && !demo.chair.inBasket`); click `laptop`, `ssd`, `blue` -> verify `Bag.Count == 3 && laptop.inBasket && !laptop.item.enabled`; verify `Key.B` does NOT change `Bag.Visible`; drag `laptop` from slot 0 to slot 2 -> verify slot swap; drag `laptop` from slot 2 to Desk `(532, 231)` -> verify `!laptop.inBasket && Zone(laptop) == "Desk" && Bag.Count == 2`; drag `ssd` from basket to invalid edge `(158, 241)` -> verify `ssd.inBasket && Bag.Count == 2`; drag `ssd` from basket and cancel with `Esc` -> verify `ssd.inBasket && Bag.Count == 2`; press `Key.G` -> verify `!Bag.Collecting && !Bag.Visible && Bag.Count == 2`; reset -> verify `Bag.Count == 0 && !Bag.Visible && !ssd.inBasket`.
- Ensure `02_Open == 19_OriginalRail`, `02_Open == 11_Reverse`, `13_Rearranged == 14_RoundTrip` still run and pass verbatim!

- [ ] **Step 2: Bind `Drop.suggestion` and add `inBasket` + `Placement.basketSlot`**

- `BedroomItems.cs`: add `public string suggestion;`, `[NonSerialized] public bool inBasket;` on `Drop`; add `public int basketSlot;` (`-1` for room placement) on `Placement`, with `Accepted => basketSlot >= 0 || verdict == WarmOakGrid.Result.Ready`.
- `WarmOakScene.cs`: in `Bind(JToken item, WarmOakGrid grid, SpriteRenderer renderer)`, set `suggestion = item["example"] != null ? grid.surfaces[Index(grid, (string)item["example"]["surface"])].label : grid.surfaces[0].label`.
- `WarmOakRail.cs`: add `public int PickSlot(P point)` (same pixel hit loop as `Pick`, without calling `drag.Begin`), `public Sprite FrontSprite(int shirtId) => frames[shirtId, shirts.Length];`, and `public void SetHover(int slot)` (tints `shirts[order[slot]].color = ItemGuideUI.HoverTint`, all others `Color.white`, no-op when `Active`).

- [ ] **Step 3: Exclude `inBasket` drops from Bedroom collision & drawer rendering**

- `WarmOakGrid.cs` (`Resolve` L98): skip `other` when `other.inBasket`.
- `CheckCollision.cs` (`CanExtend` L144): skip `d` when `d.inBasket`.
- `WarmOakDetails.cs` (`SlideTray` L129) & `DrawDrawer.cs` (`Contact` L32, `Show` L126): skip `a` when `a.inBasket`.
- `OpenFurniture.cs` (`MoveDrawer` L57): skip `d` when `d.inBasket`.

- [ ] **Step 4: Wire `RoomCanvas`, hover tracking/tint, `ItemGuideUI`, and `CarryBasket`/`BasketUI` in Bedroom**

- `WarmOakDemo.cs`:
  - Add `public CarryBasket Bag { get; private set; }`, `public void SetBasket(CarryBasket shared)`, `RoomCanvas ui`, `Drop hoverDrop`, `int hoverShirt = -1`, `Vector2Int cursor`, `bool gDown`.
  - In `Awake()`: initialize `Bag ??= new CarryBasket();`, initialize `ui = new RoomCanvas(transform, roomCamera)` with `ui.root.name = "Bedroom • 1280 × 720"`, `ui.root.position = new Vector3(roomCamera.transform.position.x, roomCamera.transform.position.y, 0)`, `sortingOrder = 5000`; fill fallback `d.suggestion` if empty.
  - In `ResetRoom()`: clear `Bag.Clear()`, clear `d.inBasket = false`, clear `hoverDrop = null; hoverShirt = -1;`.
  - In `Update()`: read `Key.G` edge trigger -> when `!Interacting`, `Bag.ToggleGather()`; on `drag.EscapePressed` when `!Interacting && Bag.Visible` -> `Bag.SetVisible(false)`; track hover ONLY when `!Interacting && drag.Inside && drag.Point != cursor`; call `DrawUI()` at end of `Update()`.
- `PickUpItem.cs`:
  - Extract `Drop PickDrop(Vector2Int px, bool behind)` (checks `BasketUI.SlotAt(Bag, px)` first returning matching `Drop`, then checks room `Movable` skipping `d.inBasket`).
  - In `DragItem`: before picking, handle `BasketUI.OverGather(px)` -> `Bag.ToggleGather(); return;`; if `Bag.Collecting && !hit.inBasket`, gather into `Bag` (reject `chair` with `"Vật lớn, chỉ kéo trong phòng"`, reject full with `"Giỏ đầy"`, else set `hit.inBasket = true`, hide sprite & shadow, refresh open drawer if needed, show caption); if clicking empty area inside `BasketUI.Panel`, ignore furniture click.
  - When picking a drop from basket (`hit.inBasket`), set `hit.item.enabled = true`, position at `drag.World`, call `drag.BeginWorld(hit, drag.World)` so it drags cleanly under cursor.
  - While dragging over `BasketUI.OverPanel(Bag, drag.Point)`: set `preview.enabled = false`, keep `held.item` at cursor with valid/invalid tint, and highlight `plan.basketSlot` on `BasketUI`.
- `PlaceItem.cs`:
  - In `ResolvePlacement`: if `BasketUI.OverPanel(Bag, pointer)`, evaluate `slot = BasketUI.SlotAt(Bag, pointer)` and return basket `Placement` (valid iff `slot >= 0 && !item.chair && (item.inBasket || Bag.Count < Bag.Capacity)`).
  - In `PlaceItem`: if `plan.basketSlot >= 0`, store via `Bag.TryStore(item.item.name, plan.basketSlot)`, set `item.inBasket = true`, `EndPreview(item)`; else if `item.inBasket`, `Bag.Remove(item.item.name); item.inBasket = false;`, commit `location`/`zone`, `EndPreview(item)`.
  - In `Restore(Drop d)`: if `d.inBasket`, disable `d.item` and `d.shadow` and return early.
- `DrawItems.cs`:
  - Remove `OnGUI()`.
  - Add `DrawUI()` drawing `BasketUI.DrawGatherButton`, `BasketUI.DrawPanel`, `ItemGuideUI.Draw` (for `hoverDrop` or `hoverShirt`), and bottom hint label at `Rect(200, 675, 880, 30)` on `RoomCanvas`.

- [ ] **Step 5: Rebuild `Bedroom.unity` and run `WarmOakPlayCheck.Run`**

Run:
```powershell
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -quit -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.WarmOak.WarmOakScene.Build -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\WarmOakBuild.log"
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.WarmOak.WarmOakPlayCheck.Run -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\WarmOakPlayCheck.log"
```
Expected: Both exit `0`; `WarmOak PLAY CHECK COMPLETE` and all pixel-for-pixel comparisons PASS.

- [ ] **Step 6: Commit Task 5**

Stage `Rooms/Bedroom/` code, `Bedroom.unity`, and `WarmOakPlayCheck.cs` (do NOT touch pre-existing dirty `.meta` files) and commit with message `"Add shared hover preview and single-G basket to Bedroom"`.

---

### Task 6: Update `House01` Integration, Prefabs, Docs, and Full End-to-End Verification

**Files:**
- Modify: `FG_BeOCD/Assets/_Game/House01/HouseVisit.cs`
- Modify: `FG_BeOCD/Assets/_Game/House01/Editor/HouseCheck.cs`
- Rebuild: `FG_BeOCD/Assets/_Game/House01/Rooms/*.prefab` & `House01.unity` (via `HouseScene.Build`)
- Modify: `Docs/01_ThietKeVaCachChoiNha01.md`
- Modify: `Docs/03_KeoThaVaCham.md`

**Interfaces:**
- Consumes: `bedroom.Bag`, `d.inBasket`, `BasketUI.*`.

- [ ] **Step 1: Update `HouseVisit.cs`**

- `InDetail`: include `bedroom ? bedroom.Bag.Visible || bedroom.ActiveDrawer >= 0 : ...` (wait: check `HouseDemo.cs` L156 — `if (escape && !Current.Busy && !Current.InDetail) LeaveRoom();` so `Esc` closes Bedroom's open basket before leaving to Hall!).
- `CheckBedroom()`:
  - Inside `foreach (var d in bedroom.drops)`: if `d.inBasket`, add `left.Add(d.label); continue;`.
  - After loop: call `CheckBasket(bedroom.Bag.Count);`.

- [ ] **Step 2: Update `HouseCheck.cs`**

- Line 456 (Bath section): replace `if (d.Bag.Visible) foreach (var f in Tap(Key.B)) yield return f;` with `if (d.Bag.Visible) foreach (var f in Tap(Key.Escape)) yield return f;` (and verify `Key.B` has no effect).
- In `Bedroom()` section of `HouseCheck.cs`: add a quick verification that gathering one Bedroom item with `Key.G` keeps `demo.Current.Remaining > 0` (`inBasket` counted) and placing it back clears `d.Bag.Count == 0`.

- [ ] **Step 3: Rebuild `House01` prefabs & scene and run `HouseCheck.Run`**

Run:
```powershell
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -quit -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.House01.HouseScene.Build -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\HouseBuild.log"
& "D:\Python\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath "D:\LT Game\BeOCD\FG_BeOCD" -executeMethod BeOCD.House01.HouseCheck.Run -logFile "D:\LT Game\BeOCD\FG_BeOCD\Logs\HouseCheck.log"
```
Expected: Both exit `0`, log contains `House01 batch exit 0` and all `House01 PASS` lines.

- [ ] **Step 4: Visually inspect captured screenshots across all 4 rooms**

Read the newly captured PNGs from `ArtPreviews/House01_Welcome/Unity/` (`Living_Start.png`, `Kitchen_Spoon.png`, `Bedroom_Start.png`, `Bath_Start.png`) and hover/cabinet captures (`07_HoverGuide.png`, `03_Vanity.png`, `04_Mirror.png`, `06_HoverGuide.png`, `21_HoverItem.png`, `22_HoverShirt.png`) to confirm zero overlap, sharp sprites, consistent hover tint, and single `[G]` button across all 4 rooms.

- [ ] **Step 5: Update Vietnamese docs (`Docs/01_ThietKeVaCachChoiNha01.md`, `Docs/03_KeoThaVaCham.md`)**

Update mentions of `B mở hoặc đóng giỏ` and the Shared table in `Docs/03_KeoThaVaCham.md` to document `ItemGuideUI.cs`, `BasketUI.cs`, single-key `G` across all 4 rooms, and commit.

- [ ] **Step 6: Re-run ALL 5 verification suites one final time**

Run `KitchenPlayCheck.Run`, `BathV3PlayCheck.Run`, `LivingCheck.Run`, `WarmOakPlayCheck.Run`, and `HouseCheck.Run` after final edits to confirm 5/5 green.

# Unified Hover Preview & Single-Key Gather Basket Design

**Date:** 2026-12-18
**Repo:** `BeOCD` (`FG_BeOCD`)

## Intent & Why

Currently, only the Kitchen room highlights hovered items with a warm glow and displays a left-side preview card (zoomed sprite, Vietnamese item name, suggested placement area). Meanwhile, the gather/basket feature is inconsistent across rooms: Kitchen uses a right-side 2×3 panel with two icon buttons (`G`/`B`), Bathroom uses a bottom 1×6 tray with two text buttons (`G`/`B`), Living Room uses an `OnGUI` vertical strip on the left (`G`/`B`), and Bedroom has no basket at all.

The goal is to make both **hover highlight + item preview card** and **single-key `[G]` gather + 6-slot carry basket** unified, shared features across **all 4 rooms** (Kitchen, Bathroom, Living Room, Bedroom) so the whole game looks and plays consistently, and every room supports gathering items (ready for future levels where misplaced items belong to other rooms).

## Goals, Non-Goals & Anti-Goals

- **Goals:**
  - One shared hover highlight tint and item preview card module (`Shared/View/ItemGuideUI.cs`) used by all 4 rooms.
  - One shared single-button `[G]` gather & 6-slot right-side basket UI module (`Shared/Carry/BasketUI.cs`) used by all 4 rooms, built on `Shared/Carry/CarryBasket.cs`.
  - Remove the separate `[B]` button and `[B]` hotkey everywhere; `[G]` is the single toggle for gathering + basket panel, with item count (`X/6`) always visible on the button.
  - Zero visual overlap between shared UI panels and room/cabinet artwork in all 4 rooms and all cabinet/drawer views.
  - Keep all 4 room `PlayCheck` suites and `HouseCheck` green, plus verify hover and `[G]` basket flows in every room.
- **Non-Goals:**
  - Implementing cross-room item transfer rules in House 01 (House 01 has no cross-room items yet; rooms keep their own `CarryBasket` by default, with a `SetBasket` hook ready for future cross-room levels).
  - Changing room-specific placement, collision, drawer, or cabinet physics/rules.
- **Anti-Goals:**
  - Duplicating hover-card or basket-panel drawing code per room.
  - Covering open Bathroom cabinet doors (`x = 220..1058`) or Bedroom/Living Room walls (`x = 250..1030`) with UI panels.
  - Breaking pixel-for-pixel regression checks (`WarmOakPlayCheck`, `BathV3PlayCheck`) or losing items on cancel/Esc/invalid drop.

## Constraints

- Fixed `1280 × 720` top-left coordinate system via `RoomCanvas` (WorldSpace Canvas attached to each room's `roomCamera`, positioned at `roomCamera.transform.position` x/y).
- Pixel-art sprites remain `FilterMode.Point`, `PPU = 128`, uncompressed; sub-rect atlas sprites (Bedroom hanging shirts) must render only `sprite.rect`, never the full sheet.
- Bedroom (`WarmOakDemo`) keeps `[ExecuteAlways]` safe in Edit Mode (only instantiate runtime `RoomCanvas` when `Application.IsPlaying(gameObject)`).
- After modifying Bedroom serialized data (`Drop.suggestion`), rebuild `Bedroom.unity` (`WarmOakScene.Build`) and House 01 prefabs (`HouseScene.Build`).
- Do not modify unrelated pre-existing dirty `.meta` files in git.

## Approaches Considered

1. **Shared `RoomCanvas` UI modules (`ItemGuideUI` + `BasketUI`) consumed directly by all 4 room controllers (Recommended — Selected):**
   - Extract `ItemGuideUI` (`Shared/View/ItemGuideUI.cs`) and `BasketUI` (`Shared/Carry/BasketUI.cs`), upgrade `RoomCanvas.Image` to respect `sprite.rect` UVs, and migrate Living Room and Bedroom HUDs from `OnGUI` to `RoomCanvas`.
   - *Tradeoffs:* Small, idiomatic files matching `RoomDrag` and `CarryBasket`; every room renders with identical crisp pixel-art style (including in `cam.Render()` test captures); each room keeps full ownership of its own picking and placement rules.
2. **Global `HouseDemo` overlay owning hover card and basket across rooms:**
   - *Why rejected:* Rooms also run standalone (`Kitchen.unity`, `Bathroom.unity`, `LivingRoom.unity`, `Bedroom.unity`) without `HouseDemo`. Putting shared UI inside `HouseDemo` would break standalone scenes and force `HouseDemo` to reach into every room's internal drag/pick state.
3. **Keep `OnGUI` in Living Room and Bedroom and duplicate the card style in `OnGUI`:**
   - *Why rejected:* Duplicates drawing logic across two rendering systems (`RoomCanvas` vs `OnGUI`), does not appear in `cam.Render()` captures, and causes font/pixel mismatch against Kitchen and Bathroom.

## Approved Behavior & Layout

### Shared Hover Highlight & Item Preview Card (`ItemGuideUI`)
- **Hover tint:** `ItemGuideUI.HoverTint = new Color(1f, 0.94f, 0.6f, 1f)` applied to the hovered item sprite in room view and cabinet/rack/wardrobe views when idle (`!dragging && !selected`).
- **Hover activation:** Hover clears on press, drop commit, cancel, and reset; it activates only when the pointer moves while idle (preserving clean post-drop visuals and pixel-exact screenshot tests).
- **Card geometry (`1280 × 720`):**
  - Full left card (all 4 rooms in normal room view): `Rect(40, 234, 204, 212)` — clear of all 4 rooms (`x >= 250`).
  - Compact card (Kitchen `Focus` and Bathroom cabinet `View != 0`): `Rect(1062, 514, 208, 78)` directly below the right-side basket panel — clear of Kitchen focus panels (`x <= 582` / `960`), Bathroom open cabinet doors (`x = 220..1058`), and bottom-right score/check controls (`y >= 612`).
- **Content:** Zoomed crisp sprite (using `sprite.rect` UVs, up to `4×` in full card), Vietnamese item name (gold `0xffd391`), and green suggested placement area (`0xb5dfa6`):
  - **Kitchen:** `Owner(example.s) > 0 ? Titles[owner] : Grid.names[(int)example.s]` (unchanged).
  - **Bathroom:** `close[i] != null ? (personal[i] ? "Tủ gương" : "Tủ lavabo") : BathGrid.Labels[(int)Grid.HomeZone(i)]`.
  - **Living Room:** Derived from `Inventory.json` `states["02_Arranged"]` (e.g., `Kệ sách`, `Bàn trà`, `Sofa`, `Ngăn tủ TV`, `Tường`, `Khay trà`, `Giỏ đựng ô`, `Kệ TV`, `Hộc tủ TV`, `Bàn cạnh sofa`, `Nóc kệ sách`, `Sàn`).
  - **Bedroom:** Bound from `Layout.json` `items[*].example.surface` -> `surface.label` (e.g., `Mặt bàn`, `Khay bàn phím`, `Kệ tủ áo trên`, `Giường`, `Ngăn bàn 1`…), `"Sàn"` for chair, and `"Thanh treo đồ"` for the 8 hanging wardrobe shirts (showing full front shirt sprite).

### Shared Single-Key `[G]` Gather & 6-Slot Carry Basket (`CarryBasket` + `BasketUI`)
- **Enabled in all 4 rooms:** Kitchen, Bathroom, Living Room, Bedroom. Each room creates a `CarryBasket(6)` by default and exposes `SetBasket(CarryBasket)` for future cross-room sessions.
- **Single control (`[G]` only, no `[B]`):**
  - Bottom-left button `Rect(32, 616, 122, 52)` with gather icon + live `X/6` count badge, and label `"Gom [G]"` / `"Dừng [G]"` below (`y = 671`).
  - Remove `[B]` button and `Key.B` handling in Kitchen, Bathroom, and Living Room.
- **Right-side 2×3 Basket Panel:**
  - `Rect(1062, 146, 208, 360)` titled `"GIỎ ĐỒ   X/6"`, 6 numbered slots (`93×94` in 2 columns × 3 rows). Clears all 4 rooms (`maxX <= 1030`) and Bathroom open cabinet doors (`maxX = 1058`).
- **Interaction rules (Cách 1):**
  - Pressing `G` or clicking the gather button calls `Bag.ToggleGather()`:
    - If `Bag.Collecting` is false -> sets `Collecting = true, Visible = true`.
    - If `Bag.Collecting` is true -> sets `Collecting = false, Visible = false`.
  - Opening a cabinet (Kitchen `Focus`, Bathroom `View != 0`) sets `Collecting = false, Visible = true`. Closing a cabinet back to room view hides the basket automatically if `Bag.Count == 0`, or keeps it visible if items remain so the player can place them out (or press `Esc` to hide / `G` to collect more).
  - While the basket panel is open (even with `Collecting == true`), clicking/dragging a basket slot drags that item out to place into the room/cabinet/drawer or swaps basket slots; clicking a portable room item while `Collecting == true` adds it to the basket.
  - Bulky non-portable items (Kitchen fixed/large items, Bathroom `fixedItems`, Bedroom `chair`, Living Room holder with children on it) are rejected with feedback and stay in place.
  - `Esc` priority: active drag / selection -> open cabinet or drawer -> open basket panel (`Bag.SetVisible(false)`) -> leave room to Hall (`HouseDemo`).
  - `HouseVisit` counts items in `Bag` as remaining in all 4 rooms (including Bedroom `d.inBasket` and `CheckBasket(bedroom.Bag.Count)`).

## Left to Implementation Plan

- Exact helper method signatures and file layout in `Shared/View/ItemGuideUI.cs`, `Shared/Carry/BasketUI.cs`, and `Shared/Carry/CarryBasket.cs`.
- Room-by-room migration order, scene/prefab rebuild commands (`WarmOakScene.Build`, `HouseScene.Build`), and updates to all 5 batch PlayCheck suites plus docs.

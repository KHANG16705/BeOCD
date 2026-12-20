# Item Hint Spotlight & Brightening Design

**Date:** 2026-12-20
**Repo:** `BeOCD` (`FG_BeOCD`)

## Intent & Why

When cleaning a room in House 01 — especially the Bathroom, where dozens of small props sit tightly packed on the floor and around the bathtub — hovering the top-right **"Còn X món · Gợi ý"** indicator only lists up to 4 item names as text. Players frequently cannot spot which tiny object matches the hinted name among the clutter. Meanwhile, standalone Bathroom's **Kiểm tra** highlight (`lit`) uses a dim brown card and thin 2px brackets that barely stand out, and Lan's letter clue (**Chỉ món cần sửa**) only draws a pointer arrow without brightening the target item.

The goal is to make hinted items genuinely **light up and stand out clearly** in pixel-art style across all 4 rooms in House 01 (for up to the 4 items shown in the hint list), while also synchronizing standalone Bathroom's **Kiểm tra** and Lan's letter clue highlights.

## Goals, Non-Goals & Anti-Goals

- **Goals:**
  - Brighten and spotlight up to 4 hinted items listed by House 01's **"Còn X món · Gợi ý"** across all 4 rooms (Bathroom, Kitchen, Living Room, Bedroom).
  - Support both **hover** (live preview while hovering the hint box) and **click-to-pin for 5 seconds** (collapsing the dropdown while keeping the 4 items glowing so players can move the cursor down to pick/gather them without losing sight or covering the room).
  - Handle non-floor items cleanly: highlight the item's open basket slot, pulse the `Gom [G]` button if inside a closed basket, or pulse the room/close-cabinet control with a brief note if currently inside a cabinet/focus view.
  - Render spotlights on the overlay `RoomCanvas` so occluded items (e.g., tucked behind the Bathroom bathtub lip) remain clearly readable.
  - Upgrade standalone Bathroom's `Kiểm tra` (`lit`) highlight and Lan's letter **Chỉ món cần sửa** clue to use the same shared spotlight visual.
- **Non-Goals:**
  - Changing room completion rules, item placement/collision physics, or the hover preview card (`ItemGuideUI.Draw`).
  - Adding custom shader assets or modifying serialized scene/prefab structures.
- **Anti-Goals:**
  - Leaving the dropdown list open over Bathroom's top-right wall cabinet during the 5-second pinned highlight.
  - Breaking existing `HouseVisit.left` (`List<string>`) contracts, `Esc` priority, or `HouseCheck`/`BathV3PlayCheck` assertions.
  - Drawing ghost spotlights at `(0, 0)` when a sprite rect is empty or hidden.

## Constraints

- C# 9.0 (`Assembly-CSharp.csproj` / `Assembly-CSharp-Editor.csproj`), Unity 6000.6 URP, `1280 × 720` top-left `RoomCanvas` coordinates.
- Zero custom shaders; cached glow textures use `FilterMode.Point`, `HideFlags.HideAndDontSave`, and safe fallback if a sprite texture is non-readable.
- Do not commit or disturb pre-existing uncommitted work on branch `codex/living-sofa-dialogue`.

## Approaches Considered

1. **Shared `ItemGuideUI` pixel-art silhouette glow + `HouseVisit.hintTargets` rendered on `HouseDemo` overlay `RoomCanvas` (Recommended — Selected):**
   - Generate lightweight cached per-sprite outline & brightening-fill masks in `ItemGuideUI` and render pulsing warm-gold aura, crisp 2px pixel-art silhouette rim, re-drawn sprite, warm brightening wash, and corner brackets on `RoomCanvas`.
   - *Tradeoffs:* Zero custom shaders, works identically across all 4 rooms + standalone Bathroom + Lan's letters, automatically renders above occluders like the bathtub, and stays 100% consistent with `RoomCanvas` pixel art.
2. **Tint `SpriteRenderer.color` / `RawImage.color` per room only:**
   - *Why rejected:* Multiplicative UI/sprite color cannot brighten pixels above `1.0` (only dims/tints) and cannot lift items tucked behind the Bathroom's foreground bathtub sprite.
3. **Custom additive/outline Shader Graph material across rooms:**
   - *Why rejected:* Requires creating/binding shader & material assets across both `SpriteRenderer` and `RawImage` pipelines and risks URP/Standalone stripping issues.

## Approved Behavior

- **Visual spotlight (`ItemGuideUI.DrawSpotlight`):** Soft pulsing warm-gold halo (minimum `26 × 26` around tight item bounds), crisp 2px pixel-art silhouette glow outline, crisp re-drawn sprite on top, pulsing warm-white brightening wash strictly on the item's opaque pixels (`+24%..44%`), and high-contrast pulsing gold corner brackets.
- **UI control pulse (`ItemGuideUI.DrawFramePulse`):** Soft warm-gold pulsing glow + crisp 2px border for basket slots, `Gom [G]` button, Bathroom `Phòng` tab, or Kitchen focus close button.
- **House 01 `"Còn X món · Gợi ý"` interaction:**
  - Hovering shows the dropdown (up to 4 items + `"Bấm để giữ sáng 5 giây"` / `"Đang giữ sáng · Bấm để tắt"`) and lights up those up to 4 items immediately.
  - Clicking pins the highlight for **5 seconds** (or toggles off if already pinned); when the mouse leaves the top button, the dropdown collapses while the up-to-4 items keep glowing cleanly.
  - While `Current.Busy` (active drag/selection), spotlights hide cleanly so placement is unobstructed; in Gather mode (`G`), quick clicks remove collected items from `hintTargets` while remaining hinted items stay lit for the rest of the 5s window.
  - Pin resets on room exit, letter/review modal open, new run, or room completion.
- **Standalone Bathroom `Kiểm tra`:** Replaces the dim brown card/thin brackets on `lit` with `ItemGuideUI.DrawSpotlight` (both in room view above the tub and on cabinet shelves), extends highlight duration to `4.5s`, and animates pulse while `lit >= 0`.
- **Lan's letter `Chỉ món cần sửa`:** Keeps the bouncing arrow and text banner while adding `ItemGuideUI.DrawSpotlight` / `DrawFramePulse` on the clued book, shirt, or cutlery item.

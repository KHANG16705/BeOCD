# Mint & Warm Oak · Nguồn ảnh phòng tắm

Cả hai lượt dùng ImageGen tích hợp với nền trong suốt. Bản ráp cuối dùng [Render.cjs](Render.cjs) để dựng phòng, lấy từng cụm từ hai ảnh nguồn, căn hướng, thêm bóng tiếp xúc và xuất các khung hình duyệt.

## 01 · Sáu cụm nội thất

Ảnh tham chiếu là [phòng ngủ Warm Oak đã duyệt](../../../WarmOak36/VolumePlacement/02_Open.png). Kết quả gốc nằm trong [Fixtures.png](Fixtures.png).

~~~text
Use case: stylized-concept. Create a game sprite atlas on TRANSPARENT background for a new original room in my game. Image 1 is my approved bedroom, for the precise pixel-art style, projection and colors only. Draw BATHROOM FURNITURE, entirely new objects. NOT a whole room. One wide 3:2 landscape sheet, TWO rows of THREE separate objects, exactly six. Each object must be fully visible surrounded by empty transparent gaps, perfectly isolated, no cast shadows outside the objects, no walls or floor, no text, no frame, no grids, no watermark.
ART: professional beautiful hand-placed 2D pixel art for an isometric cozy unpacking game. Match the bedroom's strict orthographic 2:1 isometric projection with every diagonal edge rising 1 pixel for every 2 horizontal pixels. Diagonals run at 26.565 degrees, verticals upright. Consistently chunky well-defined pixels and tidy stair steps, neat dark aubergine-brown thin selective outlines, small stepped highlights, delightfully tactile. Broad flat color blocks with 4-5 shades per material. Warm sun on the top-left. Shaded faces are substantially darker. Warm saturated honey oak, reddish-brown deep shadows, vanilla porcelain with blue-grey shadows, antique brass hardware, and mint, peach and mustard accents. Avoid gradients, texture noise, painterly or photorealistic 3D, thin pale vector art, blurred edges.
Layout with EXACTLY these six separate transparent sprites centered at 17, 50 and 83 percent of the width, two rows, each has wide clear padding. Arrange as follows:
UPPER LEFT: the beautiful wide low oak bathroom vanity cabinet, ivory stone slab top with an inset oval sink and a single curved shiny silver faucet. The cabinet is backed against the RIGHT wall so its broad FRONT runs DOWNWARD TO THE RIGHT like a backslash, its narrow RIGHT SIDE is visible. Two honey wood cupboard doors at left, two drawers at right and tiny brass handles. A sage-green hand towel hangs on its right SIDE. Expansive counter holds a coral pump soap on far left and blue toothbrush mug with two brushes. No mirror attached.
UPPER MIDDLE: one compact white front-loading WASHING MACHINE. Its broad FRONT runs UPWARD TO THE RIGHT as a slash, its left side in shade, round navy glass porthole with chrome rim, little program selector, buttons, single tiny teal indicator, bare top. No clothes dryer stacked on it.
UPPER RIGHT: white porcelain toilet with tank at back and closed honey oak oval wooden seat projecting DOWN and LEFT, toward viewer. Tiny silver flush button. Isolated toilet only.
LOWER LEFT: a luxurious white freestanding elongated oval bathtub with rounded corners on tiny bronze claw feet. The LENGTH of the bath slopes DOWN TO THE RIGHT like a backslash. The left short end has a small arched chrome tap. Entire interior visible with pale blue water and one charming tiny golden rubber duck. A narrow honey-oak bath bridge across the middle holding a small mint soap dish. No high shower pipe, no curtain, no walls.
LOWER MIDDLE: an upright medicine cabinet for above the vanity, same orientation as vanity, wide front runs DOWN TO THE RIGHT. A double mirrored blue-glass door with thin warm oak frame, 2 small brass knobs, a small warm white strip light mounted above. No sink, no other furniture and no images in the mirror, just two diagonal blocks of reflection.
LOWER RIGHT: a CLOSED tall simple oak bathroom door in its own plain timber frame, as if on the LEFT wall. Its top and bottom edges run UPWARD TO THE RIGHT as a slash. Warm light oak vertical panels with slim bevels, dark brass lever handle, no wall, no floor, no step. 
Keep directions exact. Every sprite should fit comfortably inside its individual cell. No cropping.
~~~

## 02 · Chín cụm phụ kiện

Ảnh tham chiếu theo thứ tự là [phòng ngủ Warm Oak](../../../WarmOak36/VolumePlacement/02_Open.png) và [sáu cụm nội thất phòng tắm](Fixtures.png). Kết quả gốc nằm trong [Accessories.png](Accessories.png).

~~~text
Use case: stylized-concept. A sprite sheet for an original 2D isometric game. Image 1 is the approved apartment bedroom style and CAMERA reference. Image 2 is the six bathroom items already created for my new room, reference for the MATERIALS and PALETTE only. Create NINE NEW beautifully designed SEPARATE SMALL ACCESSORIES for this same cozy apartment bathroom. Deliver a square transparent PNG divided into THREE rows and THREE columns with NO visible grid or words. Isolate each prop with a lot of clear space around it. No ground or walls, no shadows outside sprite, no silhouettes behind, no background color. Each sprite centered in its own cell, with no other props. A clean pixel-art sprite atlas.
PIXEL STYLE: classic hand drawn video game pixel sprites, DELIBERATELY LOW RESOLUTION, little sculpted clusters of obvious square pixels, perfect isometric perspective with 2 pixels horizontally and 1 pixel vertically on both diagonals. Use beautiful selective brown-black ONE pixel outlines and 4 or 5 flat steps of palette shading. Match the warmth of image 1. Colorful terracotta, navy, mint, turquoise, cherry coral, mustard, rosy cream towels, golden honey oak wood, blue grey silver. No gradients, no stickers, zero lettering.
Top row, from LEFT to RIGHT: 
1) A short FLOATING HONEY WOOD WALL SHELF with a folded chunky stack of three coral, ivory and teal towels and beside them a little amber glass pump bottle. Shelf's broad front edge runs uphill to the right like /, left end visible. No wall behind.
2) A lush small pothos houseplant with a cluster of beautiful drooping heart shaped green leaves in a low ribbed terracotta pot sitting on its little saucer. 
3) One square warm grey wall vent with ivory beveled frame and 5 horizontal slats, for mounting on right wall, its broad front facing down-left, its top and bottom run downhill to right like backslash.
Middle row:
4) One open round woven wicker laundry basket, showing an off-white cloth lining and a few folded pale cotton towels inside, little handle loops.
5) One little honey oak shower stool, short chunky rounded square wood seat over four stout short legs and foot braces, bare seat, 3/4 isometric view.
6) Small pedal trashcan, cylindrical brushed blue-tinted stainless steel, black base, silver closed lid, tiny black pedal.
Bottom row:
7) Short metal towel bar with big indigo hand towel with ivory stripes at bottom hem and smaller mustard towel side by side, oriented facing down-right on LEFT wall, bar angled UP toward the right like /, no wall.
8) A small set of three bright bathtime bottles arranged on a simple thin oak wall shelf, shapely coral bottle with a pump, a tall teal shampoo, short lemon yellow conditioner. Shelf long front edge angles UP to the right like /, left end visible, no background.
9) Classic white toilet paper roll on tiny brass wall bracket to face down-left on RIGHT WALL. The paper hangs down a little.
Nine distinct sprites, good separation, fully contained, no decor surrounding, no buttons, no icons or borders.
~~~


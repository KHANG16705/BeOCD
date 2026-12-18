// Vẽ bếp và đồ vật theo thứ tự trước sau.
using UnityEngine;
using static BeOCD.KitchenV3.KitchenGrid;

namespace BeOCD.KitchenV3
{
    public sealed partial class KitchenDemo
    {
        public Rect Bounds(int i) => hits[i];

        void Tile(string name)
        {
            int n = index[name];
            ui.Image(tilesAt[n], tiles[n]);
            layers.Add((tilesAt[n], tiles[n], -1));
        }

        Rect RoomRect(int i, Spot spot)
        {
            var s = props[i];
            var xy = spot.Pixel;
            return new Rect(xy.x - Mathf.RoundToInt(s.pivot.x), xy.y + Mathf.RoundToInt(s.pivot.y) - s.texture.height, s.texture.width, s.texture.height);
        }

        void Register(int i, Rect r, Sprite s)
        {
            hits[i] = r;
            layers.Add((r, s, i));
        }

        static int Depth(Spot p) => p.z * 1024 + (FreeShelf(p.s) ? p.v : p.u + p.v);
        bool Hidden(int i) => i == Held && moving;

        void Items(Surface from, Surface to)
        {
            foreach (int i in order)
            {
                var p = Grid.current[i];
                if (p.s < from || p.s > to)
                    continue;
                if (p.rail >= 0 && Cabinet(p.s))
                {
                    var rail = Grid.rails[p.rail];
                    var xy = new Spot(p.s, rail.u, rail.v, p.z).Pixel;
                    ui.Image(new Rect(xy.x - 22, xy.y - 35, 44, 40), Art("iso" + Grid.fit[i]));
                    continue;
                }
                var r = RoomRect(i, p);
                if (p.rail >= 0)
                {
                    var rail = Grid.rails[p.rail];
                    r = RoomRect(i, new Spot(p.s, rail.u, rail.v, p.z));
                }
                int half = Grid.size[i].x / 2;
                ui.Image(new Rect(p.Pixel.x - half, p.Pixel.y - 1, half * 2, 3), null, new Color(.18f, .09f, .12f, .23f));
                ui.Image(r, props[i], hover == i ? new Color(1, .94f, .6f) : Color.white);
                Register(i, r, props[i]);
            }
        }

        void Room()
        {
            Tile("Shell");
            Tile("WindowDoor");
            Tile("Fridge");
            Tile("Breakfast");
            Items(Surface.Breakfast, Surface.Breakfast);
            Tile("Kitchen");
            Tile(View == 7 ? "SinkOpen" : "SinkClosed");
            int tray = View >= 4 && View <= 6 ? View - 3 : 0;
            Tile("Lower" + tray);
            if (tray > 0)
            {
                Items(Surface.Tray1, Surface.Tray10);
                Tile("Lip" + tray);
            }
            Items(Surface.Sink, Surface.Landing);
            Tile("Cubbies");
            Items(Surface.DishesA, Surface.DishesB);
            Items(Surface.PantryA, Surface.PantryA);
            Tile("Divider");
            Items(Surface.CupsA, Surface.CupsB);
            Items(Surface.PantryB, Surface.PantryB);
            Tile("Canopy");
            Items(Surface.Spices, Surface.SpicesTop);
            Tile("Upper" + (View <= 3 ? View : 0));
            Items(Surface.Floor, Surface.Floor);
            if (Grid.boxB)
            {
                Tile("BoxB");
                Items(Surface.BoxB, Surface.BoxB);
            }
            if (Grid.boxA)
            {
                Tile("BoxA");
                Items(Surface.BoxA, Surface.BoxA);
            }
            Tile("StoolLeft");
            Items(Surface.LeftSeat, Surface.LeftSeat);
            Tile("Table");
            Items(Surface.Table, Surface.Table);
            Tile("StoolRight");
            Items(Surface.RightSeat, Surface.RightSeat);
        }
    }
}

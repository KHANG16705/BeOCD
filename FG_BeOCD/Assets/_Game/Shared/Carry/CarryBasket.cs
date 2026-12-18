using System;

namespace BeOCD.Carry
{
    // A session can own one basket and pass it to any room. Use stable instance IDs,
    // not sprite names or scene object references. Placement rules belong to each room.
    public sealed class CarryBasket
    {
        readonly string[] slots;
        public int Capacity => slots.Length;
        public int Count { get; private set; }
        public bool Collecting { get; private set; }
        public bool Visible { get; private set; }
        public string this[int index] => slots[index];

        public CarryBasket(int capacity = 6)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new string[capacity];
        }

        public void SetCollecting(bool enabled)
        {
            Collecting = enabled;
            Visible = enabled;
        }

        public void ToggleGather() => SetCollecting(!Collecting);

        public void SetVisible(bool visible)
        {
            Visible = visible;
            if (!visible) Collecting = false;
        }

        public int Find(string id) => string.IsNullOrEmpty(id) ? -1 : Array.IndexOf(slots, id);

        // A move within the basket swaps slots even when full. A new item never evicts one.
        public bool TryStore(string id, int preferred = -1)
        {
            if (string.IsNullOrEmpty(id) || preferred < -1 || preferred >= Capacity) return false;
            int old = Find(id);
            if (old >= 0)
            {
                if (preferred >= 0)
                {
                    slots[old] = slots[preferred];
                    slots[preferred] = id;
                }
                return true;
            }
            if (Count >= Capacity) return false;
            int target = preferred >= 0 && slots[preferred] == null ? preferred : Array.IndexOf(slots, null);
            slots[target] = id;
            Count++;
            return true;
        }

        // Call only after a room has accepted the destination.
        public bool Remove(string id)
        {
            int index = Find(id);
            if (index < 0) return false;
            slots[index] = null;
            Count--;
            return true;
        }

        public void Clear()
        {
            Array.Clear(slots, 0, Capacity);
            Count = 0;
            SetCollecting(false);
        }
    }
}

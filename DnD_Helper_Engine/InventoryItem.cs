using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnD_Helper_Engine
{
    public class InventoryItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Count { get; set; }

    }

    public static class ItemRepository
    {
        public static List<InventoryItem> AllInventoryItems { get; } = new List<InventoryItem>
        {
            new InventoryItem {Name = "Blood vial", Description = "Can be used to restore 8 HP"}
        };

    }
}

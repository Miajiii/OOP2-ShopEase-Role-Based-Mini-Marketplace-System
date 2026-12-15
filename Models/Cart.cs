using System.Collections.Generic;

namespace ShopEase.Models
{
    /// <summary>Simple session cart placeholder for Customer sessions.</summary>
    public class Cart
    {
        private readonly List<string> _items = new List<string>();

        public int ItemCount => _items.Count;

        public void Clear()
        {
            _items.Clear();
        }
    }
}

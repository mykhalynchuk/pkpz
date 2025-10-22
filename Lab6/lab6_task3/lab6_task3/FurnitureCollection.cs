using System.Collections;
using System.Collections.Generic;

namespace lab6_task3.Models
{
    
    public class FurnitureCollection : IEnumerable<Furniture>
    {
        private readonly List<Furniture> _items = new List<Furniture>();

        public void Add(Furniture f) => _items.Add(f);

        public void Remove(Furniture f) => _items.Remove(f);

        public int Count => _items.Count;

        public Furniture this[int index] => _items[index];

        
        public List<Furniture> AsList() => _items;

        
        public IEnumerator<Furniture> GetEnumerator() => _items.GetEnumerator();

        
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}

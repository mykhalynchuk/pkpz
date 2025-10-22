using System.Collections.Generic;

namespace lab6_task3.Models
{
    
    public class FurnitureComparer : IComparer<Furniture>
    {
        
        private readonly bool _ascending;

        public FurnitureComparer(bool ascending = true)
        {
            _ascending = ascending;
        }

        public int Compare(Furniture x, Furniture y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return _ascending ? -1 : 1;
            if (y == null) return _ascending ? 1 : -1;

            
            int priceCmp = x.Price.CompareTo(y.Price);
            if (priceCmp != 0)
                return _ascending ? priceCmp : -priceCmp;

            
            int volCmp = x.Volume.CompareTo(y.Volume);
            if (volCmp != 0)
                return _ascending ? volCmp : -volCmp;

            
            int areaCmp = x.Footprint.CompareTo(y.Footprint);
            return _ascending ? areaCmp : -areaCmp;
        }
    }
}
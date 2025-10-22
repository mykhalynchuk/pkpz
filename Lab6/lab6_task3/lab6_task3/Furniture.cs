using System;

namespace lab6_task3.Models
{
    
    public class Furniture : IComparable<Furniture>
    {
        public string Name { get; set; }
        public decimal Price { get; private set; }    
        public bool IsInfinitePrice { get; private set; } 
        public double Length { get; set; } 
        public double Width { get; set; }  
        public double Height { get; set; } 

        public Furniture(string name, decimal price, double length, double width, double height, bool isInfinite = false)
        {
            Name = name;
            Price = price;
            IsInfinitePrice = isInfinite;
            Length = length;
            Width = width;
            Height = height;
        }

    
        public static Furniture CreateInfinite(string name, double length, double width, double height)
        {
            return new Furniture(name, decimal.MaxValue, length, width, height, isInfinite: true);
        }

        public double Volume => Length * Width * Height; 
        public double Footprint => Length * Width;       

        
        public int CompareTo(Furniture? other)
        {
            if (other == null) return 1;

            
            if (IsInfinitePrice && other.IsInfinitePrice) return 0;
            if (IsInfinitePrice) return 1;
            if (other.IsInfinitePrice) return -1;

            return Price.CompareTo(other.Price);
        }

        public override string ToString()
        {
            var priceStr = IsInfinitePrice ? "безлім" : Price.ToString("0.##");
            return $"{Name} — Ціна: {priceStr}, Розміри: {Length}x{Width}x{Height} см, Об'єм: {Volume:0.##} см³";
        }
    }
}
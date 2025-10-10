using System;

namespace project
{
    class Program
    
    {
        static void Hit(int x, int y , int R)
        {
            if ((x<R-y && x>0 && y<R-x && y>0 ) || (x<0 && y < 0 && x > -R-y && y> -R - x ))
            {
                Console.WriteLine("Yes");
            }
            else if ((x > R - y && x > 0 && y > R - x && y > 0) || (x < 0 && y < 0 && x < -R - y && y < -R - x) || (x<0 && y>0) || (x>0 && y<0))
            {
                Console.WriteLine("No");
            }
            else 
            {
                Console.WriteLine("On the verge");
            }
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Please, take a shot (enter coordinates): ");
           
           string lineX = Console.ReadLine();
           string lineY = Console.ReadLine();

           int x = int.Parse(lineX);
           int y = int.Parse(lineY);
           
           Console.WriteLine("Please, enter the radius of the shape: ");
           
           string radius = Console.ReadLine();
           int R = int.Parse(radius);
           
           Hit(x, y, R);


        }
    }
}


using System;

class ChessBoard
{
    static void Main()
    {
       
        int kingX, kingY;
        int pawnX, pawnY;
        int knightX, knightY;

        Console.WriteLine("Введіть координати фігур (1-8 для обох координат):");

        
        (kingX, kingY) = ReadCoordinates("Білий король");

        
        (pawnX, pawnY) = ReadCoordinates("Білий пішак");

        
        (knightX, knightY) = ReadCoordinates("Чорний кінь");

       
        Console.WriteLine("\nВиберіть фігуру для першого ходу:");
        Console.WriteLine("1 - Білий король");
        Console.WriteLine("2 - Білий пішак");
        Console.WriteLine("3 - Чорний кінь");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("\nПерший хід: Білий король");
                FirstMoveKing(kingX, kingY, pawnX, pawnY, knightX, knightY);
                break;
            case 2:
                Console.WriteLine("\nПерший хід: Білий пішак");
                FirstMovePawn(pawnX, pawnY, kingX, kingY, knightX, knightY);
                break;
            case 3:
                Console.WriteLine("\nПерший хід: Чорний кінь");
                FirstMoveKnight(knightX, knightY, kingX, kingY, pawnX, pawnY);
                break;
            default:
                Console.WriteLine("Невірний вибір.");
                break;
        }
    }

    
    static (int, int) ReadCoordinates(string figureName)
    {
        int x, y;
        while (true)
        {
            Console.Write($"{figureName} - X (1-8): ");
            x = int.Parse(Console.ReadLine());
            Console.Write($"{figureName} - Y (1-8): ");
            y = int.Parse(Console.ReadLine());

            if (x < 1 || x > 8 || y < 1 || y > 8)
            {
                Console.WriteLine("Координати повинні бути в межах 1-8. Спробуйте ще раз.");
                continue;
            }
            break;
        }
        return (x, y);
    }

    
    static void FirstMoveKing(int kingX, int kingY, int pawnX, int pawnY, int knightX, int knightY)
    {
        bool attackKnight = IsKingNear(kingX, kingY, knightX, knightY);
        bool knightAttacksPawn = IsKnightAttacking(knightX, knightY, pawnX, pawnY);

        if (attackKnight)
            Console.WriteLine("Здійснює напад на чорного коня");
        else if (knightAttacksPawn && IsKingNear(kingX, kingY, pawnX, pawnY))
            Console.WriteLine("Здійснюється захист білого пішака");
        else
            Console.WriteLine("Простий хід");
    }

   
    static void FirstMovePawn(int pawnX, int pawnY, int kingX, int kingY, int knightX, int knightY)
    {
        bool attackKnight = IsPawnAttacking(pawnX, pawnY, knightX, knightY);
        bool knightAttacksKing = IsKnightAttacking(knightX, knightY, kingX, kingY);

        if (attackKnight)
            Console.WriteLine("Здійснює напад на чорного коня");
        else if (knightAttacksKing && IsPawnAttacking(pawnX, pawnY, kingX, kingY))
            Console.WriteLine("Здійснюється захист білого короля");
        else
            Console.WriteLine("Простий хід");
    }

  
    static void FirstMoveKnight(int knightX, int knightY, int kingX, int kingY, int pawnX, int pawnY)
    {
        bool attackKing = IsKnightAttacking(knightX, knightY, kingX, kingY);
        bool attackPawn = IsKnightAttacking(knightX, knightY, pawnX, pawnY);

        if (attackKing)
            Console.WriteLine("Здійснює напад на білого короля");
        else if (attackPawn)
            Console.WriteLine("Здійснює напад на білого пішака");
        else
            Console.WriteLine("Простий хід");
    }

    
    static bool IsKingNear(int kx, int ky, int tx, int ty)
    {
        int dx = Math.Abs(kx - tx);
        int dy = Math.Abs(ky - ty);
        return dx <= 1 && dy <= 1;
    }

   
    static bool IsPawnAttacking(int px, int py, int tx, int ty)
    {
       
        return (tx == px + 1 && ty == py + 1) || (tx == px - 1 && ty == py + 1);
    }

    
    static bool IsKnightAttacking(int kx, int ky, int tx, int ty)
    {
        int dx = Math.Abs(kx - tx);
        int dy = Math.Abs(ky - ty);
        return (dx == 2 && dy == 1) || (dx == 1 && dy == 2);
    }
}

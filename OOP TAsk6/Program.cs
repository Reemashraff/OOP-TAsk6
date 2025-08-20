namespace OOP_TAsk6
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //    Point3D P = new Point3D(10, 10, 10);
        //    Console.WriteLine(P);

        //    Console.WriteLine("Enter Point P1 ");
        //    int x1 = int.Parse(Console.ReadLine());
        //    int y1 = int.Parse(Console.ReadLine());
        //    int z1 = int.Parse(Console.ReadLine());
        //    Point3D P1 = new Point3D(x1, y1, z1);

        //    Console.WriteLine("Enter Point P2");
        //    int x2 = int.Parse(Console.ReadLine());
        //    int y2 = int.Parse(Console.ReadLine());
        //    int z2 = int.Parse(Console.ReadLine());
        //    Point3D P2 = new Point3D(x2, y2, z2);

        //    Console.WriteLine("P1 = " + P1);
        //    Console.WriteLine("P2 = " + P2);

        //    if (P1 == P2)
        //        Console.WriteLine("P1 and P2 are Equal");
        //    else
        //        Console.WriteLine("P1 and P2 are NOT Equal");

        //    Point3D[] points =
        //    {
        //    new Point3D(5, 2, 3),
        //    new Point3D(1, 4, 7),
        //    new Point3D(8, 1, 2),
        //    new Point3D(5, 1, 0),
        //};

        //    Console.WriteLine("Before Sorting:");
        //    for (int i = 0; i < points.Length; i++)
        //        Console.WriteLine(points[i]);

        //    for (int i = 0; i < points.Length - 1; i++)
        //    {
        //        for (int j = 0; j < points.Length - 1; j++)
        //        {
        //            if (points[j].X > points[j + 1].X ||
        //               (points[j].X == points[j + 1].X && points[j].Y > points[j + 1].Y))
        //            {
        //                Point3D temp = points[j];
        //                points[j] = points[j + 1];
        //                points[j + 1] = temp;
        //            }
        //        }
        //    }

        //    Console.WriteLine("After Sorting:");
        //    for (int i = 0; i < points.Length; i++)
        //        Console.WriteLine(points[i]);

        //    Point3D cloned = (Point3D)P1.Clone();
        //    Console.WriteLine("Cloned P1 = " + cloned);

            #region Q2
            Console.WriteLine("Add: " + Maths.Add(100, 5));
            Console.WriteLine("Subtract: " + Maths.Subtract(55, 5));
            Console.WriteLine("Multiply: " + Maths.Multiply(85, 5));
            Console.WriteLine("Divide: " + Maths.Divide(70, 5));
            #endregion


            #region Q3
            Discount d1 = new PercentageDiscount(10);  
            Discount d2 = new FlatDiscount(50);         
            Discount d3 = new BuyOneGetOneDiscount();   

            Console.WriteLine($"{d1.Name}: {d1.CalculateDiscount(100, 2)}");
            Console.WriteLine($"{d2.Name}: {d2.CalculateDiscount(200, 3)}");
            Console.WriteLine($"{d3.Name}: {d3.CalculateDiscount(100, 4)}");
            #endregion

        }
    }

    
}


using System;
using OOP06_Assignment; 

namespace OOP06_Console
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region project01
            //// Input for Point 1
            //Console.Write("Enter X1: ");
            //double.TryParse(Console.ReadLine(), out double x1);

            //Console.Write("Enter Y1: ");
            //double.TryParse(Console.ReadLine(), out double y1);

            //Console.Write("Enter Z1: ");
            //double.TryParse(Console.ReadLine(), out double z1);

            //Point3D P1 = new Point3D(x1, y1, z1);

            //Console.WriteLine("---- Define Two Points ----");
            //// Input for Point 2
            //Console.Write("Enter X2: ");
            //double.TryParse(Console.ReadLine(), out double x2);

            //Console.Write("Enter Y2: ");
            //double.TryParse(Console.ReadLine(), out double y2);

            //Console.Write("Enter Z2: ");
            //double.TryParse(Console.ReadLine(), out double z2);

            //Point3D P2 = new Point3D(x2, y2, z2);

            //Console.WriteLine("\n" + P1);
            //Console.WriteLine(P2);

            //// Compare Points
            //Console.WriteLine($"\nP1 == P2 ? {(P1 == P2 ? "Equal" : "Not Equal")}");

            //// -------- Array of Points and Sorting --------
            //Point3D[] points =
            //{
            //    new Point3D(5, 7, 2),
            //    new Point3D(2, 3, 8),
            //    new Point3D(5, 1, 0),
            //    new Point3D(2, 9, 1),
            //    new Point3D(10, 0, 0)
            //};

            //Array.Sort(points);

            //Console.WriteLine("\n---- Sorted Points (by X then Y) ----");
            //foreach (var p in points)
            //    Console.WriteLine(p);

            //// -------- Clone Example --------
            //Point3D cloned = (Point3D)P1.Clone();
            //Console.WriteLine($"\nCloned Point: {cloned}");

            #endregion

            #region Project02
            //double num1 = 10;
            //double num2 = 5;

            //Console.WriteLine("---- Maths Operations ----");
            //Console.WriteLine($"Add: {Maths.Add(num1, num2)}");
            //Console.WriteLine($"Subtract: {Maths.Subtract(num1, num2)}");
            //Console.WriteLine($"Multiply: {Maths.Multiply(num1, num2)}");
            //Console.WriteLine($"Divide: {Maths.Divide(num1, num2)}");
            #endregion

            #region Project03
            //Console.WriteLine("Enter your user type (Regular / Premium / Guest): ");
            //string userType = Console.ReadLine()?.Trim().ToLower();

            //Console.Write("Enter your name: ");
            //string userName = Console.ReadLine();

            //User user = userType switch
            //{
            //    "regular" => new RegularUser(userName),
            //    "premium" => new PremiumUser(userName),
            //    "guest" => new GuestUser(userName),
            //    _ => new GuestUser(userName)
            //};

            //Console.Write("Enter product price: ");
            //decimal price = decimal.Parse(Console.ReadLine() ?? "0");

            //Console.Write("Enter quantity: ");
            //int quantity = int.Parse(Console.ReadLine() ?? "1");

            //Discount discount = user.GetDiscount();
            //decimal discountAmount = 0;

            //if (discount != null)
            //{
            //    discountAmount = discount.CalculateDiscount(price, quantity);
            //    Console.WriteLine($"\nApplied Discount: {discount.Name}");
            //}
            //else
            //{
            //    Console.WriteLine("\nNo discount applied for Guest users.");
            //}

            //decimal total = price * quantity;
            //decimal finalPrice = total - discountAmount;

            //Console.WriteLine($"\nTotal before discount: {total:C}");
            //Console.WriteLine($"Discount amount: {discountAmount:C}");
            //Console.WriteLine($"Final price after discount: {finalPrice:C}");
            #endregion
        }
    }
}


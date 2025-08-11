using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Program
    {
        static double TriangleSquare(double x, double y, double z)
        {
            double half_perimetr = (x + y + z) / 2;
            double square = Math.Sqrt(half_perimetr * (half_perimetr - x) * (half_perimetr - y) * (half_perimetr - z));
            return Math.Round(square, 2);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите стороны первого треугольника");
            Console.WriteLine("x: ");
            double x1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("y: ");
            double y1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("z: ");
            double z1 = Convert.ToDouble(Console.ReadLine());
            double s1 = TriangleSquare(x1, y1, z1);

            Console.WriteLine("Введите стороны второго треугольника");
            Console.WriteLine("x: ");
            double x2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("y: ");
            double y2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("z: ");
            double z2 = Convert.ToDouble(Console.ReadLine());
            double s2 = TriangleSquare(x2, y2, z2);

            if (s1 == s2)
                Console.WriteLine("Плошади треуголников равны. {0} = {1}", s1, s2);
            else
                if (s1 < s2)
                Console.WriteLine("Площадь первого треугольника меньше плошади второго. {0} < {1}", s1, s2);
            else
                Console.WriteLine("Площадь первого треугольника больше плошади второго. {0} > {1}", s1, s2);
            Console.ReadKey();
        }
    }
}

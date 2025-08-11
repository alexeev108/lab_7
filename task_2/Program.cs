using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2
{
    class Program
    {
        static void CubeParams(double a, out double v, out double s)
        {
            s = 6 * a * a;
            v = a * a * a;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину ребра куба");
            Console.WriteLine("a: ");
            double a = Convert.ToDouble(Console.ReadLine());
            double s;
            double v;
            CubeParams(a, out v, out s);
            Console.WriteLine("Объем куба V = {0}", v);
            Console.WriteLine("Плошадь поверхности куба S = {0}", s);
            Console.ReadKey();
        }
    }
}

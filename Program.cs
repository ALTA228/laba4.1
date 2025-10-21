using System;
using System.Linq;

namespace Variant11
{
    interface IParent
    {
        string Info();
        double Method1();
        double Method2();
    }

    class Child2 : IParent
    {
        public double pole1;
        public double pole2;
        public int pole3;
        public double pole4;

        public Child2(int hours, double costPerHour)
        {
            pole3 = hours;
            pole4 = costPerHour;
        }

        public string Info()
        {
            return $"Годинник: години = {pole3}, ціна/год = {pole4}, зарплата = {pole1}, премія = {pole2}";
        }

        public double Method1()
        {
            pole1 = pole3 * pole4;
            return pole1;
        }

        public double Method2()
        {
            pole2 = 2000;
            return pole2;
        }
    }

    class Child3 : IParent
    {
        public double pole1;
        public double pole2;
        public double pole5;

        public Child3(double sumaProdazh)
        {
            pole5 = sumaProdazh;
        }

        public string Info()
        {
            return $"Продажі: сума = {pole5}, зарплата = {pole1}, премія = {pole2}";
        }

        public double Method1()
        {
            pole1 = pole5 * 0.10;
            return pole1;
        }

        public double Method2()
        {
            pole2 = pole1 * 0.20;
            return pole2;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random rand = new Random();

            Console.WriteLine("=== Масив працівників з погодинною оплатою (Child2) ===\n");
            Child2[] arr2 = new Child2[5];
            for (int i = 0; i < arr2.Length; i++)
            {
                int h = rand.Next(100, 200);
                double c = rand.Next(80, 150);
                arr2[i] = new Child2(h, c);
                arr2[i].Method1();
                arr2[i].Method2();
                Console.WriteLine(arr2[i].Info());
            }

            Console.WriteLine("\n=== Після сортування за зарплатою ===\n");
            arr2 = arr2.OrderBy(x => x.pole1).ToArray();
            foreach (var obj in arr2)
            {
                obj.Method1();
                obj.Method2();
                Console.WriteLine(obj.Info());
            }

            Console.WriteLine("\n=== Масив працівників з відсотком від продажів (Child3) ===\n");
            Child3[] arr3 = new Child3[5];
            for (int i = 0; i < arr3.Length; i++)
            {
                double sales = rand.Next(15000, 60000);
                arr3[i] = new Child3(sales);
                arr3[i].Method1();
                arr3[i].Method2();
                Console.WriteLine(arr3[i].Info());
            }

            Console.WriteLine("\n=== Після сортування за сумою продажу ===\n");
            arr3 = arr3.OrderBy(x => x.pole5).ToArray();
            foreach (var obj in arr3)
            {
                obj.Method1();
                obj.Method2();
                Console.WriteLine(obj.Info());
            }
        }
    }
}

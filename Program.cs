using System;

namespace GiaiPT
{
    // LỚP GIẢI PHƯƠNG TRÌNH BẬC 1
    class LinearEquation
    {
        protected double a, b;

        public LinearEquation(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public virtual void Solve()   // virtual để lớp con có thể override
        {
            if (a == 0 && b == 0)
                Console.WriteLine("Phương trình vô số nghiệm.");
            else if (a == 0)
                Console.WriteLine("Phương trình vô nghiệm.");
            else
                Console.WriteLine($"Nghiệm của phương trình là x = {-b / a}");
        }
    }

    // LỚP GIẢI PHƯƠNG TRÌNH BẬC 2 - KẾ THỪA
    class QuadraticEquation : LinearEquation
    {
        private double c;

        public QuadraticEquation(double a, double b, double c)
            : base(a, b)          // Gọi constructor lớp cha
        {
            this.c = c;
        }

        public override void Solve() // Override phương thức Solve()
        {
            if (a == 0)
            {
                Console.WriteLine("a = 0 nên trở về phương trình bậc 1");
                base.Solve();     // Gọi phương thức lớp cha
                return;
            }

            double delta = b * b - 4 * a * c;
            Console.WriteLine($"Delta = {delta}");

            if (delta < 0)
                Console.WriteLine("Phương trình vô nghiệm thực.");
            else if (delta == 0)
                Console.WriteLine($"Phương trình có nghiệm kép x = {-b / (2 * a)}");
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"x1 = {x1}, x2 = {x2}");
            }
        }
    }

    // HÀM MAIN TEST
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Nhập b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Nhập c: ");
            double c = double.Parse(Console.ReadLine());

            QuadraticEquation pt2 = new QuadraticEquation(a, b, c);
            pt2.Solve();

            Console.ReadLine();
        }
    }
}

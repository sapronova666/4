using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Вариант 1");
        Console.WriteLine("Введите y: ");
        double y = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите f: ");
        double f = Convert.ToDouble(Console.ReadLine());

        double G = (Math.Exp(2 * y) + Math.Sin(f)) / Math.Log(3.8 * y + f);

        Console.WriteLine($"G = {G}");


        Console.WriteLine("Вариант 2");
        Console.WriteLine("Введите d: ");
        double d = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y1 = Convert.ToDouble(Console.ReadLine());

        double F = Math.Log(d) + (3.5 * Math.Pow(d, 2) + 1) / Math.Cos(2 * y1);

        Console.WriteLine($"F = {F}");


        Console.WriteLine("Вариант 3");
        Console.WriteLine("Введите k: ");
        double k = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y2 = Convert.ToDouble(Console.ReadLine());

        double U = (Math.Log(k - y2) + Math.Pow(y2, 4)) / (Math.Exp(y2) + 2.355 * Math.Pow(k, 2));

        Console.WriteLine($"U = {U}");


        Console.WriteLine("Вариант 4");
        Console.WriteLine("Введите w: ");
        double w = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y3 = Convert.ToDouble(Console.ReadLine());

        double G1 = (9.33 * Math.Pow(w, 3) + Math.Sqrt(w)) / (Math.Log(y3 + 3.5) + Math.Sqrt(y3));

        Console.WriteLine($"G = {G1}");


        Console.WriteLine("Вариант 5");
        Console.WriteLine("Введите a: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите r: ");
        double r = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y4 = Convert.ToDouble(Console.ReadLine());

        double D = (7.8 * Math.Pow(a, 2) + 3.52 * r) / (Math.Log(a + 2 * y4) + Math.Exp(y4));

        Console.WriteLine($"D = {D}");


        Console.WriteLine("Вариант 6");
        Console.WriteLine("Введите i: ");
        double i = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y5 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите r: ");
        double r1 = Convert.ToDouble(Console.ReadLine());

        double L = (0.81 * Math.Cos(i)) / (Math.Log(y5) + 2 * Math.Pow(r1, 3));

        Console.WriteLine($"L = {L}");


        Console.WriteLine("Вариант 7");
        Console.WriteLine("Введите m: ");
        double m = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y6 = Convert.ToDouble(Console.ReadLine());

        double N = (Math.Pow(m, 2) + 2.8 * m + 0.355) / (Math.Cos(2 * y6) + 3.6);

        Console.WriteLine($"N = {N}");


        Console.WriteLine("Вариант 8");
        Console.WriteLine("Введите t: ");
        double t = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y7 = Convert.ToDouble(Console.ReadLine());

        double T = (2.37 * Math.Sin(t + 1)) / Math.Sqrt(4 * Math.Pow(y7, 2) - 0.1 * y7 + 5);

        Console.WriteLine($"T = {T}");


        Console.WriteLine("Вариант 9");
        Console.WriteLine("Введите y: ");
        double y8 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите w: ");
        double w1 = Convert.ToDouble(Console.ReadLine());

        double V = Math.Pow(y8 + 2 * w1, 3) / Math.Log(y8 + 0.75);

        Console.WriteLine($"V = {V}");


        Console.WriteLine("Вариант 10");
        Console.WriteLine("Введите t: ");
        double t1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y9 = Convert.ToDouble(Console.ReadLine());

        double Z = (2 * t1 + y9 * Math.Cos(t1)) / Math.Sqrt(y9 + 4.831);

        Console.WriteLine($"Z = {Z}");


        Console.WriteLine("Вариант 11");
        Console.WriteLine("Введите y: ");
        double y10 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите n: ");
        double n = Convert.ToDouble(Console.ReadLine());

        double D1 = Math.Pow(y10, 2) + (0.5 * n + 4.8) / Math.Sin(y10);

        Console.WriteLine($"D = {D1}");


        Console.WriteLine("Вариант 12");
        Console.WriteLine("Введите t: ");
        double t2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y11 = Convert.ToDouble(Console.ReadLine());

        double R = (Math.Pow(Math.Sin(2 * t2 + 1), 2) + 0.3) / Math.Log(t2 + y11);

        Console.WriteLine($"R = {R}");


        Console.WriteLine("Вариант 13");
        Console.WriteLine("Введите y: ");
        double y12 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите h: ");
        double h = Convert.ToDouble(Console.ReadLine());

        double A = (Math.Sin(2 * y12 + h) + Math.Pow(h, 2)) / (Math.Exp(h) + y12);

        Console.WriteLine($"A = {A}");


        Console.WriteLine("Вариант 14");
        Console.WriteLine("Введите y: ");
        double y13 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите h: ");
        double h1 = Convert.ToDouble(Console.ReadLine());

        double P = (Math.Exp(y13 + 25) + 7.1 * Math.Pow(h1, 3)) / Math.Log(Math.Sqrt(y13 + 0.04 * h1));

        Console.WriteLine($"P = {P}");


        Console.WriteLine("Вариант 15");
        Console.WriteLine("Введите y: ");
        double y14 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите j: ");
        double j = Convert.ToDouble(Console.ReadLine());

        double F1 = (2 * Math.Sin(0.354 * y14 + 1)) / Math.Log(y14 + 2 * j);

        Console.WriteLine($"F = {F1}");


        Console.WriteLine("Вариант 16");
        Console.WriteLine("Введите t: ");
        double t3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите r: ");
        double r2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y15 = Convert.ToDouble(Console.ReadLine());

        double W = (4 * Math.Pow(t3, 3) + Math.Log(r2)) / (Math.Exp(y15 + r2) - 7.2 * Math.Sin(r2));

        Console.WriteLine($"W = {W}");


        Console.WriteLine("Вариант 17");
        Console.WriteLine("Введите y: ");
        double y16 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите n: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        double H = (Math.Pow(y16, 2) - 0.8 * y16 + Math.Sqrt(y16)) / (23.1 * Math.Pow(n1, 2) + Math.Cos(n1));

        Console.WriteLine($"H = {H}");


        Console.WriteLine("Вариант 18");
        Console.WriteLine("Введите y: ");
        double y17 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите k: ");
        double k1 = Convert.ToDouble(Console.ReadLine());

        double R1 = Math.Sqrt(Math.Pow(Math.Sin(y17), 2) + 6.835) / (Math.Log(y17 + k1) + 3 * Math.Pow(y17, 2));

        Console.WriteLine($"R = {R1}");


        Console.WriteLine("Вариант 19");
        Console.WriteLine("Введите y: ");
        double y18 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите q: ");
        double q = Convert.ToDouble(Console.ReadLine());

        double E = Math.Log(0.7 * y18 + 2 * q) / Math.Sqrt(3 * Math.Pow(y18, 2) + 0.5 * y18 + 4);

        Console.WriteLine($"E = {E}");


        Console.WriteLine("Вариант 20");
        Console.WriteLine("Введите t: ");
        double t4 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите l: ");
        double l = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y19 = Convert.ToDouble(Console.ReadLine());

        double K = (2 * Math.Pow(t4, 2) + 3 * l + 7.2) / (Math.Log(y19) + Math.Exp(2 * t4));

        Console.WriteLine($"K = {K}");


        Console.WriteLine("Вариант 21");
        Console.WriteLine("Введите k: ");
        double k2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите p: ");
        double p = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите d: ");
        double d1 = Convert.ToDouble(Console.ReadLine());

        double Q = Math.Sqrt(k2 + 2.6 * p * Math.Sin(k2)) / (x - Math.Pow(d1, 3));

        Console.WriteLine($"Q = {Q}");


        Console.WriteLine("Вариант 22");
        Console.WriteLine("Введите y: ");
        double y20 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите t: ");
        double t5 = Convert.ToDouble(Console.ReadLine());

        double S = (4.351 * Math.Pow(y20, 3) + 2 * t5 * Math.Log(t5)) / Math.Sqrt(Math.Cos(2 * y20) + 4.351);

        Console.WriteLine($"S = {S}");


        Console.WriteLine("Вариант 23");
        Console.WriteLine("Введите y: ");
        double y21 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите d: ");
        double d2 = Convert.ToDouble(Console.ReadLine());

        double R2 = (Math.Pow(Math.Sin(y21), 2) + 0.3 * d2) / (Math.Exp(y21) + Math.Log(d2));

        Console.WriteLine($"R = {R2}");


        Console.WriteLine("Вариант 24");
        Console.WriteLine("Введите k: ");
        double k3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y22 = Convert.ToDouble(Console.ReadLine());

        double U1 = Math.Log(2 * k3 + 4.3) / (Math.Exp(k3 + y22) + Math.Sqrt(y22));

        Console.WriteLine($"U = {U1}");


        Console.WriteLine("Вариант 25");
        Console.WriteLine("Введите c: ");
        double c = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите t: ");
        double t6 = Convert.ToDouble(Console.ReadLine());

        double L1 = Math.Pow(Math.Cos(c), 2) + (3 * Math.Pow(t6, 2) + 4) / Math.Sqrt(c + t6);

        Console.WriteLine($"L = {L1}");


        Console.WriteLine("Вариант 26");
        Console.WriteLine("Введите u: ");
        double u = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y23 = Convert.ToDouble(Console.ReadLine());

        double T1 = Math.Sin(2 * u) / Math.Log(2 * y22 + u);

        Console.WriteLine($"T = {T1}");


        Console.WriteLine("Вариант 27");
        Console.WriteLine("Введите p: ");
        double p1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y24 = Convert.ToDouble(Console.ReadLine());

        double Z1 = Math.Pow(Math.Sin(p1 + 0.4), 2) / (Math.Pow(y24, 2) + 7.325 * p1);

        Console.WriteLine($"Z = {Z1}");


        Console.WriteLine("Вариант 28");
        Console.WriteLine("Введите v: ");
        double v = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y25 = Convert.ToDouble(Console.ReadLine());

        double W1 = (0.004 * v + Math.Exp(2 * y25)) / Math.Exp(y25 / 2);

        Console.WriteLine($"W = {W1}");


        Console.WriteLine("Вариант 29");
        Console.WriteLine("Введите h: ");
        double h2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите y: ");
        double y26 = Convert.ToDouble(Console.ReadLine());

        double T2 = (0.355 * Math.Pow(h2, 2) - 4.355) / (Math.Exp(y26 + h2) + Math.Sqrt(2.7 * y26));

        Console.WriteLine($"T = {T2}");


        Console.WriteLine("Вариант 30");
        Console.WriteLine("Введите y: ");
        double y27 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите p: ");
        double p2 = Convert.ToDouble(Console.ReadLine());

        double N1 = (3 * Math.Pow(y27, 2) + Math.Sqrt(y27 + 1)) / (Math.Log(p2 + y27) + Math.Exp(p2));

        Console.WriteLine($"N = {N1}");
    }
}
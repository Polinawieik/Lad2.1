 Console.WriteLine("Введите x:");
double x = double.Parse(Console.ReadLine());
double a1 = 0.1;
double b1 = 0.5;
double z1 = Math.Exp(2.5 * a1 * x);
double y1;
double porog1 = Math.Pow(b1, 2.5);
if (x <= a1)
{
 y1 = 3.5 * Math.Pow(Math.Sin(b1 * x + z1), 3) - Math.Exp(3.5 * a1);
}
else if (x <= porog1)
{
 y1 = Math.Log(a1 + Math.Pow(b1, 3) * x) + a1;
}
else
{
 y1 = Math.Pow(Math.Cos(Math.Pow(a1, b1) + x * z1), 2) + a1 * a1;
}
Console.WriteLine("Вариант 1: a=0.1, b=0.5, z=" + z1);
Console.WriteLine("y = " + y1);
Console.WriteLine();
//2
double a2 = 1.2;
double b2 = 2.5;
double z2 = Math.Exp(2.5 * a2 * x);
double y2;
double porog2 = Math.Pow(b2, 2.5);
if (x <= a2)
{
 y2 = 3.5 * Math.Pow(Math.Sin(b2 * x + z2), 3) - Math.Exp(3.5 * a2);
}
else if (x <= porog2)
{
 y2 = Math.Log(a2 + Math.Pow(b2, 3) * x) + a2;
}
else
{
 y2 = Math.Pow(Math.Cos(Math.Pow(a2, b2) + x * z2), 2) + a2 * a2;
}
Console.WriteLine("Вариант 2: a=1.2, b=2.5, z=" + z2);
Console.WriteLine("y = " + y2);
Console.WriteLine();
//3
double a3 = 2.5;
double b3 = 1.2;
double z3 = Math.Exp(2.5 * a3 * x);
double y3;
double porog3 = Math.Pow(b3, 2.5);
if (x <= a3)
{
 y3 = 3.5 * Math.Pow(Math.Sin(b3 * x + z3), 3) - Math.Exp(3.5 * a3);
}
else if (x <= porog3)
{
 y3 = Math.Log(a3 + Math.Pow(b3, 3) * x) + a3;
}
else
{
 y3 = Math.Pow(Math.Cos(Math.Pow(a3, b3) + x * z3), 2) + a3 * a3;
}
Console.WriteLine("Вариант 3: a=2.5, b=1.2, z=" + z3);
Console.WriteLine("y = " + y3);
Console.ReadKey();
    
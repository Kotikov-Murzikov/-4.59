
Console.Write("Введите длину стороны a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину стороны b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину стороны c: ");
double c = Convert.ToDouble(Console.ReadLine());

//double i;
//i = a % b;

if (a == b & a == c & b == c)
{
    Console.WriteLine($"Треугольник равносторонний.");
}
else if (a == b)
{
    Console.WriteLine($"Треугольник равнобедренный.");
}
else
{
    Console.WriteLine($"Другое.");
}
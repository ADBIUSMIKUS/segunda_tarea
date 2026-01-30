Console.WriteLine("Por favor, ingrese tres números.");

Console.Write("Número 1: ");
int num1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Número 2: ");
int num2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Número 3: ");
int num3 = Convert.ToInt32(Console.ReadLine());

int smallest = Evaluator.FindSmallest(num1, num2, num3);

Console.WriteLine($"El número más pequeño es: {smallest}");

if (Evaluator.IsPrime(smallest))
{
    Console.WriteLine($"{smallest} es un número primo.");
}
else
{
    Console.WriteLine($"{smallest} no es un número primo.");
}

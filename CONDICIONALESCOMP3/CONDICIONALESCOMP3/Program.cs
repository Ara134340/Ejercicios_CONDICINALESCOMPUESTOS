internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese tercer número: ");
        int num3 = int.Parse(Console.ReadLine());



        if (num1 < 10 && num2 < 10 && num3 < 10)
        {
            Console.WriteLine("Todos los números son menores a diez..");
        }
    }
}
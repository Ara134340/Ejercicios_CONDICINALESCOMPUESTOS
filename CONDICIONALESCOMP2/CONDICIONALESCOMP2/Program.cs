internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primer valor: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo valor: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese tercer valor: ");
        int num3 = int.Parse(Console.ReadLine());




        if (num1 == num2 && num2 == num3)
        {
            int resultado = (num1 + num2) * num3;

            Console.WriteLine($"Resultado: {resultado}");
        }
    }
}
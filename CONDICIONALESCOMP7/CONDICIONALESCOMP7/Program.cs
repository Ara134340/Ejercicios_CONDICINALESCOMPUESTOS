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


        int M = num1;
        int m = num1;




        if (num2 > M) M = num2;
        if (num3 > M) M = num3;



        if (num2 < m) m = num2;
        if (num3 < m) m = num3;

        Console.WriteLine($"Mayor: {M}, Menor: {m}");
    }
}
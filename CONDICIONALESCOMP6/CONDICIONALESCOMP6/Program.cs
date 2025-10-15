internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese sueldo: ");
        double sueldo = double.Parse(Console.ReadLine());

        Console.Write("Ingrese años de antigüedad: ");
        int antiguedad = int.Parse(Console.ReadLine());




        if (sueldo < 500 && antiguedad >= 10)
        {
            sueldo = sueldo * 1.20;

            Console.WriteLine($"Sueldo a pagar: {sueldo}");
        }
        else if (sueldo < 500 && antiguedad < 10)
        {
            sueldo = sueldo * 1.05;

            Console.WriteLine($"Sueldo a pagar: {sueldo}");
        }
        else
        {
            Console.WriteLine($"Sueldo: {sueldo}");
        }
    }
}
internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese día: ");
        int dia = int.Parse(Console.ReadLine());

        Console.Write("Ingrese mes: ");
        int mes = int.Parse(Console.ReadLine());

        Console.Write("Ingrese año: ");
        int año = int.Parse(Console.ReadLine());



        if (dia == 25 && mes == 12)
        {
            Console.WriteLine("ES NAVIDAD");
        }
        else
        {
            Console.WriteLine("NO ES NAVIDAD");
        }
    }
}
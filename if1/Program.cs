
class Program
{
    static void Main()
    {
        // Entrada del usuario
        Console.Write("Ingrese un número: ");
        double numero = Convert.ToDouble(Console.ReadLine());

        // Condiciones con if
        if (numero > 0)
        {
            Console.WriteLine("El número es positivo.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("El número es negativo.");
        }
        else
        {
            Console.WriteLine("El número es cero.");
        }
    }
}


class Program
{
    static void Main()
    {
        // Pedir la calificación al usuario
        Console.Write("Ingrese la calificación del estudiante: ");
        double nota = Convert.ToDouble(Console.ReadLine());

        // Evaluar con if
        if (nota >= 70)
        {
            Console.WriteLine("El estudiante APROBÓ.");
        }
        else if (nota >= 50) // aquí ya sabemos que es < 70
        {
            Console.WriteLine("El estudiante está en RECUPERACIÓN.");
        }
        else
        {
            Console.WriteLine("El estudiante REPROBÓ.");
        }
    }
}

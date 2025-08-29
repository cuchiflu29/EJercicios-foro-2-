
class Program
{
    static void Main()
    {
        // Entrada
        Console.Write("Ingrese la calificación del estudiante: ");
        int nota = Convert.ToInt32(Console.ReadLine());

        int opcion;

        if (nota >= 70)
            opcion = 1; // Aprobado
        else if (nota >= 50)
            opcion = 2; // Recuperación
        else
            opcion = 3; // Reprobado

        // Evaluar con switch
        switch (opcion)
        {
            case 1:
                Console.WriteLine("El estudiante APROBÓ.");
                break;
            case 2:
                Console.WriteLine("El estudiante está en RECUPERACIÓN.");
                break;
            case 3:
                Console.WriteLine("El estudiante REPROBÓ.");
                break;
        }
    }
}

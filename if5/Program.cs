
class Program
{
    static void Main()
    {
        Console.Write("Ingrese un año: ");
        int anio = Convert.ToInt32(Console.ReadLine());

        // Primero vemos si es divisible entre 4
        if (anio % 4 == 0)
        {
            // Si también es divisible entre 100
            if (anio % 100 == 0)
            {
                // Aquí solo será bisiesto si también es divisible entre 400
                if (anio % 400 == 0)
                {
                    Console.WriteLine(anio + " es bisiesto.");
                }
                else
                {
                    Console.WriteLine(anio + " NO es bisiesto.");
                }
            }
            else
            {
                // Divisible entre 4 pero no entre 100 → bisiesto
                Console.WriteLine(anio + " es bisiesto.");
            }
        }
        else
        {
            // No divisible entre 4 → no bisiesto
            Console.WriteLine(anio + " NO es bisiesto.");
        }
    }
}

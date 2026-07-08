using System;

class Program
{
    static void Main()
    {
        // LLAMADAS DE PRUEBA

        Saludar("Agustin");

        int suma = Sumar(15, 25);
        Console.WriteLine($"2. Suma: {suma}");

        Console.WriteLine($"3. ¿El 8 es par?: {EsPar(8)}");

        Console.WriteLine($"4. El mayor entre 42 y 17 es: {Mayor(42, 17)}");

        Console.WriteLine($"5. Factorial de 5 es: {CalcularFactorial(5)}");

        double total = CalcularIVA(1000);
        Console.WriteLine($"6. Precio con IVA por defecto: {total}");

        DemostrarScope();

        int[] misNumeros = { 3, 8, 12, 5, 10 };
        Console.Write("8. Elementos del array: ");
        ImprimirArray(misNumeros);

        int cantidadPares = ContarPares(misNumeros);
        Console.WriteLine($"9. Cantidad de números pares en el array: {cantidadPares}");

        Console.WriteLine("\n--- 10. Demostración de los 3 métodos separados ---");
        int[] nuevosDatos = GenerarDatos();      
        int paresEnDatos = ContarPares(nuevosDatos); 
        MostrarResultado(paresEnDatos);         
    }

    //        MÉTODOS Y FUNCIONES DEL TP

    //  Crear método Saludar
    static void Saludar(string nombre)
    {
        Console.WriteLine($"1. ¡Hola, {nombre}!");
    }

    //  Crear método Sumar
    static int Sumar(int a, int b)
    {
        return a + b;
    }

    //  Crear método EsPar
    static bool EsPar(int n)
    {
        return n % 2 == 0;
    }
    static int Mayor(int a, int b)
    {
        if (a > b) return a;
        else return b;
    }

    // Crear método CalcularFactorial
    static int CalcularFactorial(int n)
    {
        int factorial = 1;
        for (int i = 1; i <= n; i++)
        {
            factorial *= i;
        }
        return factorial;
    }

    static double CalcularIVA(decimal precio, double iva = 0.21)
    {
        return (double)precio * (1 + iva);
    }

    static void DemostrarScope()
    {
        string variableLocal = "Esta variable sólo existe aca ademtro.";
        Console.WriteLine("7. Scope: " + variableLocal);
    }

    //Crear método ImprimirArray
    static void ImprimirArray(int[] arr)
    {
        foreach (int numero in arr)
        {
            Console.Write(numero + " ");
        }
        Console.WriteLine();
    }

    // Crear metodo ContarPares
    static int ContarPares(int[] arr)
    {
        int contador = 0;
        foreach (int numero in arr)
        {
            if (EsPar(numero))
            {
                contador++;
            }
        }
        return contador;
    }

    static int[] GenerarDatos()
    {
        return new int[] { 2, 4, 7, 9, 10, 14 };
    }

    static void MostrarResultado(int totalPares)
    {
        Console.WriteLine($"El array procesado contiene {totalPares} números pares.");
    }
}
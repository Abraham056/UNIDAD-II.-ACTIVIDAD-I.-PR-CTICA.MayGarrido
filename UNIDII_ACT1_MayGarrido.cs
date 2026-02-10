using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidad;

        // Solicitar cantidad válida
        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1)
                break;

            Console.WriteLine("⚠️ Cantidad inválida. Debe ser un número mayor o igual a 1.");
        }

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Captura de datos
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;
            while (true)
            {
                Console.Write("Edad: ");
                if (int.TryParse(Console.ReadLine(), out edad) && edad >= 0)
                    break;

                Console.WriteLine("⚠️ Edad inválida. Ingrese solo números.");
            }
            edades.Add(edad);
        }

        // Caso especial: solo una persona
        if (cantidad == 1)
        {
            Console.WriteLine("\n--- Resultado ---");
            Console.WriteLine($"Nombre: {nombres[0]}");

            if (edades[0] >= 18)
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");

            return;
        }

        // Caso general
        Console.WriteLine("\n--- Lista General ---");
        for (int i = 0; i < nombres.Count; i++)
        {
            Console.WriteLine($"{nombres[i]} - {edades[i]} años");
        }

        List<string> mayores = new List<string>();
        List<string> menores = new List<string>();

        for (int i = 0; i < nombres.Count; i++)
        {
            string registro = $"{nombres[i]} - {edades[i]} años";

            if (edades[i] >= 18)
                mayores.Add(registro);
            else
                menores.Add(registro);
        }

        // Mostrar mayores
        if (mayores.Count > 0)
        {
            Console.WriteLine("\n--- Mayores de Edad ---");
            foreach (var p in mayores)
                Console.WriteLine(p);
        }

        // Mostrar menores
        if (menores.Count > 0)
        {
            Console.WriteLine("\n--- Menores de Edad ---");
            foreach (var p in menores)
                Console.WriteLine(p);
        }
    }
}

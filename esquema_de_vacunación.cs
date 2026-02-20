using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCovid
{
    class Program
    {
        static void Main(string[] args)
        {
            // ============================
            // CREACIÓN DE CIUDADANOS
            // ============================
            // Conjunto que contiene a todos los ciudadanos 
            HashSet<string> todosCiudadanos = new HashSet<string>();
            // Diccionario es el encargado de relacionar a cada ciudadano con el conjunto de vacuna 
            // Clave: Ciudadano
            //Valor es el conjunto de vacunas "Pzifer, AstraZeneca o ambas"
            Dictionary<string, HashSet<string>> vacunasPorCiudadano = new Dictionary<string, HashSet<string>>();

            for (int i = 1; i <= 500; i++) // Generación de los 500 ciudadanos
            {
                string ciudadano = $"Ciudadano {i}";
                todosCiudadanos.Add(ciudadano); // Se agrega al conjunto universal
                vacunasPorCiudadano[ciudadano] = new HashSet<string>(); // Este codigo sirve para la verificación que el ciudadano no porta con ninguna vacuna
            }

            // ============================
            // ASIGNACIÓN DE VACUNAS
            // ============================

            // A los primeros ciudadanos se le asignan vacunas Pzifer
            int contador = 0;
            foreach (var c in todosCiudadanos)
            {
                if (contador == 75) break;
                vacunasPorCiudadano[c].Add("Pfizer");
                contador++;
            }

            // 75 AstraZeneca (desde posición 50 para generar intersección)
            contador = 0;
            foreach (var c in todosCiudadanos)
            {
                if (contador >= 50 && contador < 125)
                {
                    vacunasPorCiudadano[c].Add("AstraZeneca");
                }
                contador++;
            }

            // ============================
            // GENERACIÓN DE LISTADOS
            // ============================

            var noVacunados = vacunasPorCiudadano // Ciudadanos aquellos cuyo conjunto de vacunas esta vacío
                .Where(x => x.Value.Count == 0)
                .Select(x => x.Key)
                .ToHashSet();

            var ambasDosis = vacunasPorCiudadano // Ciudadanos que portan ambas dosis -> Intersección entre Pzfizer y AstraZeneca
                .Where(x => x.Value.Contains("Pfizer") && x.Value.Contains("AstraZeneca"))
                .Select(x => x.Key)
                .ToHashSet();

            var soloPfizer = vacunasPorCiudadano // Ciudadanos con solo la vacuna Pzifer. Pzifer - AstraZeneca
                .Where(x => x.Value.Contains("Pfizer") && !x.Value.Contains("AstraZeneca"))
                .Select(x => x.Key)
                .ToHashSet();

            var soloAstra = vacunasPorCiudadano // Ciudadanos con solo la vacuna de AstraZeneca 
                .Where(x => x.Value.Contains("AstraZeneca") && !x.Value.Contains("Pfizer"))
                .Select(x => x.Key)
                .ToHashSet();

            // ============================
            // IMPRESIÓN DE LISTADOS
            // ============================

            MostrarLista("CIUDADANOS NO VACUNADOS", noVacunados);
            MostrarLista("CIUDADANOS CON AMBAS DOSIS", ambasDosis);
            MostrarLista("CIUDADANOS SOLO PFIZER", soloPfizer);
            MostrarLista("CIUDADANOS SOLO ASTRAZENECA", soloAstra);

            // ============================
            // CONSULTA INTERACTIVA
            //Permite consultar a los ciudadanos hasta que el usuario decida salir.

            while (true) 
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("CONSULTA DE CIUDADANO");
                Console.WriteLine("==============================");

                Console.Write("Ingrese el número de ciudadano (1 - 500) o 0 para salir: ");
                string input = Console.ReadLine();

                if (input == "0")
                    break;

                string ciudadanoBuscar = $"Ciudadano {input}";

                if (!vacunasPorCiudadano.ContainsKey(ciudadanoBuscar)) // Verificación de que el ciudadano exista.
                {
                    Console.WriteLine("El ciudadano no existe.");
                }
                else
                {
                    Console.WriteLine($"Ciudadano: {ciudadanoBuscar}");

                    if (vacunasPorCiudadano[ciudadanoBuscar].Count == 0)
                    {
                        Console.WriteLine("Estado: No vacunado");
                    }
                    else
                    {
                        Console.WriteLine("Vacunas recibidas:");

                        foreach (var vacuna in vacunasPorCiudadano[ciudadanoBuscar]) /// Mostrar las vacunas que posee
                        {
                            Console.WriteLine($"- {vacuna}");
                        }
                    }
                }
            }

            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }

        static void MostrarLista(string titulo, HashSet<string> lista)
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine(titulo);
            Console.WriteLine($"TOTAL: {lista.Count}");
            Console.WriteLine("==============================");

            foreach (var item in lista)
            {
                Console.WriteLine(item);
            }
        }
    }
}
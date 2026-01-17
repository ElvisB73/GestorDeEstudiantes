using System;

namespace GestorDeEstudiantes
{
    internal static class Utilidades
    {
        public static double LeerNota(string mensaje)
        {
            double nota;
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();

                if (EsNumero(entrada))
                {
                    nota = double.Parse(entrada);
                    if (nota >= 0 && nota <= 100)
                    {
                        return nota;
                    }
                    else
                    {
                        MostrarMensaje("Error: La nota debe estar entre 0 y 100.");
                    }
                }
                else
                {
                    MostrarMensaje("Error: Debe ingresar un número válido.");
                }
            }
        }

        public static string LeerTexto(string mensaje)
        {
            string texto;
            while (true)
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    return texto;
                }
                MostrarMensaje("Error: El campo no puede estar vacío.");
            }
        }

        private static bool EsNumero(string texto)
        {
            return double.TryParse(texto, out _);
        }

        public static void MostrarMensaje(string texto)
        {
            Console.WriteLine(texto);
        }

        public static void MostrarMensaje(string texto, int veces)
        {
            for (int i = 0; i < veces; i++)
            {
                Console.WriteLine(texto);
            }
        }

        public static int LeerOpcion()
        {
            while (true)
            {
                Console.Write("\nSeleccione una opción: ");
                string entrada = Console.ReadLine();

                if (EsNumero(entrada))
                {
                    return int.Parse(entrada);
                }
                MostrarMensaje("Error: Debe ingresar un número.");
            }
        }
    }
}

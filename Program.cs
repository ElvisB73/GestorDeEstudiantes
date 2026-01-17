
using System;

namespace GestorDeEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante = new Estudiante();
            int opcion;
            bool salir = false;

            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║   GESTOR DE ESTUDIANTES - BIENVENIDO  ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            do
            {
                try
                {
                    MostrarMenu();
                    opcion = Utilidades.LeerOpcion();

                    switch (opcion)
                    {
                        case 1:
                            estudiante.RegistrarDatos();
                            break;

                        case 2:
                            if (estudiante.EstaRegistrado())
                            {
                                estudiante.MostrarResumen();
                            }
                            else
                            {
                                Utilidades.MostrarMensaje("\nError: Primero debe registrar un estudiante.");
                            }
                            break;

                        case 3:
                            if (estudiante.EstaRegistrado())
                            {
                                double promedio = estudiante.CalcularPromedio();
                                Console.WriteLine($"\n► El promedio del estudiante es: {promedio:F2}");
                            }
                            else
                            {
                                Utilidades.MostrarMensaje("\nError: Primero debe registrar un estudiante.");
                            }
                            break;

                        case 4:
                            Utilidades.MostrarMensaje("\n¡Gracias por usar el sistema!", 1);
                            Utilidades.MostrarMensaje("Saliendo del programa...", 1);
                            salir = true;
                            break;

                        default:
                            Utilidades.MostrarMensaje("\nOpción inválida. Intente nuevamente.");
                            break;
                    }

                    if (!salir)
                    {
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError inesperado: {ex.Message}");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (!salir);
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║          MENÚ PRINCIPAL                ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine("║  1. Registrar estudiante               ║");
            Console.WriteLine("║  2. Mostrar resumen del estudiante     ║");
            Console.WriteLine("║  3. Calcular promedio                  ║");
            Console.WriteLine("║  4. Salir                              ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
        }
    }
}
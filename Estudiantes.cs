using System;

namespace GestorDeEstudiantes
{
    internal class Estudiante
    {
        private string nombre;
        private string matricula;
        private double nota1;
        private double nota2;
        private double nota3;

        public void RegistrarDatos()
        {
            Console.WriteLine("\n=== REGISTRO DE ESTUDIANTE ===");
            nombre = Utilidades.LeerTexto("Ingrese el nombre: ");
            matricula = Utilidades.LeerTexto("Ingrese la matrícula: ");

            nota1 = Utilidades.LeerNota("Ingrese la nota 1 (0-100): ");
            nota2 = Utilidades.LeerNota("Ingrese la nota 2 (0-100): ");
            nota3 = Utilidades.LeerNota("Ingrese la nota 3 (0-100): ");

            Console.WriteLine("\n¡Estudiante registrado exitosamente!");
        }

        public double CalcularPromedio()
        {
            return (nota1 + nota2 + nota3) / 3.0;
        }

        public void MostrarResumen()
        {
            Console.WriteLine("\n=== RESUMEN DEL ESTUDIANTE ===");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Matrícula: {matricula}");
            Console.WriteLine($"Nota 1: {nota1:F2}");
            Console.WriteLine($"Nota 2: {nota2:F2}");
            Console.WriteLine($"Nota 3: {nota3:F2}");

            double promedio = CalcularPromedio();
            Console.WriteLine($"Promedio: {promedio:F2}");
            Console.WriteLine($"Estatus: {DeterminarEstatus(promedio)}");
        }

        private bool ValidarNota(double nota)
        {
            return nota >= 0 && nota <= 100;
        }

        private string DeterminarEstatus(double promedio)
        {
            return promedio >= 70 ? "Aprobado" : "Reprobado";
        }

        internal string ObtenerMatricula()
        {
            return matricula;
        }

        public bool EstaRegistrado()
        {
            return !string.IsNullOrEmpty(nombre);
        }
    }
}
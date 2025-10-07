using System;

namespace AumentoSalarialEmpleados
{
    class Program
    {
        // Constantes para los tipos de empleados
        const int OPERARIO = 0;
        const int TECNICO = 1;
        const int PROFESIONAL = 2;
        const int TIPOS_EMPLEADOS = 3;

        static void Main(string[] args)
        {
            // Arreglos para estadísticas por tipo de empleado
            int[] cantidadEmpleados = new int[TIPOS_EMPLEADOS];
            double[] totalNetoPorTipo = new double[TIPOS_EMPLEADOS];

            string[] nombresTipos = { "Operario", "Técnico", "Profesional" };
            double[] porcentajesAumento = { 0.15, 0.10, 0.05 };

            string continuar = "s";

            while (continuar.ToLower() == "s")
            {
                // Lectura de datos del empleado
                Console.Write("Ingrese número de cédula: ");
                string cedula = Console.ReadLine();

                Console.Write("Ingrese nombre del empleado: ");
                string nombre = Console.ReadLine();

                int tipoEmpleado;
                do
                {
                    Console.Write("Ingrese tipo de empleado (1-Operario, 2-Técnico, 3-Profesional): ");
                } while (!int.TryParse(Console.ReadLine(), out tipoEmpleado) || tipoEmpleado < 1 || tipoEmpleado > 3);

                // Ajustar índice para arreglos (0 = Operario, 1 = Técnico, 2 = Profesional)
                int indice = tipoEmpleado - 1;

                Console.Write("Ingrese cantidad de horas laboradas: ");
                double horas = double.Parse(Console.ReadLine());

                Console.Write("Ingrese precio por hora: ");
                double precioHora = double.Parse(Console.ReadLine());

                // Cálculos
                double salarioOrdinario = horas * precioHora;
                double aumento = salarioOrdinario * porcentajesAumento[indice];
                double salarioBruto = salarioOrdinario + aumento;
                double deduccion = salarioBruto * 0.0917;
                double salarioNeto = salarioBruto - deduccion;

                // Acumular estadísticas
                cantidadEmpleados[indice]++;
                totalNetoPorTipo[indice] += salarioNeto;

                // Mostrar resultados
                Console.WriteLine("\n--- Resultados del empleado ---");
                Console.WriteLine($"Cédula: {cedula}");
                Console.WriteLine($"Nombre del empleado: {nombre}");
                Console.WriteLine($"Tipo de empleado: {nombresTipos[indice]}");
                Console.WriteLine($"Salario por hora: {precioHora:C}");
                Console.WriteLine($"Cantidad de horas: {horas}");
                Console.WriteLine($"Salario ordinario: {salarioOrdinario:C}");
                Console.WriteLine($"Aumento: {aumento:C}");
                Console.WriteLine($"Salario bruto: {salarioBruto:C}");
                Console.WriteLine($"Deducción CCSS: {deduccion:C}");
                Console.WriteLine($"Salario neto: {salarioNeto:C}");
                Console.WriteLine("------------------------------\n");

                // ¿Desea continuar?
                Console.Write("¿Desea ingresar otro empleado? (s/n): ");
                continuar = Console.ReadLine();
                Console.WriteLine();
            }

            // Estadísticas finales
            Console.WriteLine("===== ESTADÍSTICAS FINALES =====");
            for (int i = 0; i < TIPOS_EMPLEADOS; i++)
            {
                if (cantidadEmpleados[i] > 0)
                {
                    Console.WriteLine($"{i * 3 + 1}) Cantidad Empleados Tipo {nombresTipos[i]}: {cantidadEmpleados[i]}");
                    Console.WriteLine($"{i * 3 + 2}) Acumulado Salario Neto para {nombresTipos[i]}: {totalNetoPorTipo[i]:C}");
                    Console.WriteLine($"{i * 3 + 3}) Promedio Salario Neto para {nombresTipos[i]}: {totalNetoPorTipo[i] / cantidadEmpleados[i]:C}");
                }
            }

            Console.WriteLine("\nGracias por usar el sistema. Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

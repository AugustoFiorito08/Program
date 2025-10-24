using System;

namespace LibretaSanitaria
{

    class Program
    {
        static void Main()
        {
            Sistema sistema = new Sistema();
            sistema.CargarDatos();

            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== LIBRETA SANITARIA DIGITAL ===");
                Console.WriteLine("1. Registrar Dueño");
                Console.WriteLine("2. Mostrar Dueños");
                Console.WriteLine("3. Registrar Veterinario");
                Console.WriteLine("4. Registrar Mascota");
                Console.WriteLine("5. Agregar Vacuna");
                Console.WriteLine("6. Ver Recordatorios");
                Console.WriteLine("7. Ver Estadísticas");
                Console.WriteLine("8. Guardar y Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1: sistema.RegistrarDueno(); break;
                    case 2: sistema.MostrarDuenos(); break;
                    case 3: sistema.RegistrarVeterinario(); break;
                    case 4: sistema.RegistrarMascota(); break;
                    case 5: sistema.AgregarVacuna(); break;
                    case 6: sistema.MostrarRecordatorios(); break;
                    case 7: sistema.MostrarEstadisticas(); break;
                    case 8:
                        sistema.GuardarDatos();
                        Console.WriteLine("👋 Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("⚠ Opción inválida.");
                        break;
                }

                if (opcion != 8)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 8);
        }
    }

}

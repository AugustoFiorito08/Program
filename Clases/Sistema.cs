using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LibretaSanitaria
{
    public class Sistema
    {
        private List<Dueño> duenos = new List<Dueño>();
        private List<Veterinario> veterinarios = new List<Veterinario>();
        private List<Turno> turnos = new List<Turno>();
        private List<Recordatorio> recordatorios = new List<Recordatorio>();

        private int contadorDueno = 1;
        private int contadorVeterinario = 1;
        private int contadorMascota = 1;
        private int contadorTurno = 1;
        private int contadorRecordatorio = 1;

        private const string ARCHIVO = "datos.json";

        // === GUARDAR Y CARGAR ===
        public void GuardarDatos()
        {
            var data = new
            {
                duenos,
                veterinarios,
                turnos,
                recordatorios,
                contadorDueno,
                contadorVeterinario,
                contadorMascota,
                contadorTurno,
                contadorRecordatorio
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ARCHIVO, json);
            Console.WriteLine("💾 Datos guardados correctamente.");
        }

        public void CargarDatos()
        {
            if (!File.Exists(ARCHIVO))
            {
                Console.WriteLine("📁 No hay datos guardados.");
                return;
            }

            string json = File.ReadAllText(ARCHIVO);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                var root = doc.RootElement;

                if (root.TryGetProperty("duenos", out var duenosJson))
                    duenos = JsonSerializer.Deserialize<List<Dueño>>(duenosJson.ToString());

                if (root.TryGetProperty("veterinarios", out var vetJson))
                    veterinarios = JsonSerializer.Deserialize<List<Veterinario>>(vetJson.ToString());

                if (root.TryGetProperty("turnos", out var turnosJson))
                    turnos = JsonSerializer.Deserialize<List<Turno>>(turnosJson.ToString());

                if (root.TryGetProperty("recordatorios", out var recJson))
                    recordatorios = JsonSerializer.Deserialize<List<Recordatorio>>(recJson.ToString());

                contadorDueno = root.GetProperty("contadorDueno").GetInt32();
                contadorVeterinario = root.GetProperty("contadorVeterinario").GetInt32();
                contadorMascota = root.GetProperty("contadorMascota").GetInt32();
                contadorTurno = root.GetProperty("contadorTurno").GetInt32();
                contadorRecordatorio = root.GetProperty("contadorRecordatorio").GetInt32();
            }

            Console.WriteLine("✅ Datos cargados correctamente.");
        }

        // === DUEÑOS ===
        public void RegistrarDueno()
        {
            Dueño d = new Dueño();
            d.ID = contadorDueno++;
            Console.Write("Nombre: ");
            d.Nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            d.Apellido = Console.ReadLine();
            Console.Write("Email: ");
            d.Email = Console.ReadLine();
            duenos.Add(d);
            Console.WriteLine("✅ Dueño registrado correctamente.");
        }

        public void MostrarDuenos()
        {
            Console.WriteLine("\n--- DUEÑOS ---");
            foreach (var d in duenos)
                Console.WriteLine($"{d.ID}. {d.Nombre} {d.Apellido} - {d.Email} (Mascotas: {d.Mascotas.Count})");
        }

        // === VETERINARIOS ===
        public void RegistrarVeterinario()
        {
            Veterinario v = new Veterinario();
            v.ID = contadorVeterinario++;
            Console.Write("Nombre: ");
            v.Nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            v.Apellido = Console.ReadLine();
            Console.Write("DNI: ");
            v.DNI = int.Parse(Console.ReadLine());
            Console.Write("Matrícula: ");
            v.Matricula = Console.ReadLine();
            Console.Write("Email: ");
            v.Email = Console.ReadLine();
            Console.Write("Institución: ");
            v.Institucion = Console.ReadLine();
            Console.Write("Teléfono: ");
            v.Telefono = Console.ReadLine();
            veterinarios.Add(v);
            Console.WriteLine("✅ Veterinario registrado correctamente.");
        }

        // === MASCOTAS ===
        public void RegistrarMascota()
        {
            MostrarDuenos();
            Console.Write("Ingrese ID del dueño: ");
            int id = int.Parse(Console.ReadLine());
            var dueno = duenos.FirstOrDefault(d => d.ID == id);
            if (dueno == null)
            {
                Console.WriteLine("⚠ Dueño no encontrado.");
                return;
            }

            Mascota m = new Mascota();
            m.ID = contadorMascota++;
            Console.Write("Nombre mascota: ");
            m.Nombre = Console.ReadLine();
            Console.Write("Especie: ");
            m.Especie = Console.ReadLine();
            Console.Write("Raza: ");
            m.Raza = Console.ReadLine();
            Console.Write("Sexo: ");
            m.Sexo = Console.ReadLine();
            dueno.Mascotas.Add(m);

            Console.WriteLine("🐾 Mascota registrada correctamente.");
        }

        // === VACUNAS ===
        public void AgregarVacuna()
        {
            MostrarDuenos();
            Console.Write("ID del dueño: ");
            int idDueno = int.Parse(Console.ReadLine());
            var dueno = duenos.FirstOrDefault(d => d.ID == idDueno);
            if (dueno == null)
            {
                Console.WriteLine("⚠ Dueño no encontrado.");
                return;
            }

            if (dueno.Mascotas.Count == 0)
            {
                Console.WriteLine("⚠ Este dueño no tiene mascotas.");
                return;
            }

            Console.WriteLine("\nMascotas del dueño:");
            foreach (var m in dueno.Mascotas)
                Console.WriteLine($"{m.ID}. {m.Nombre}");

            Console.Write("ID de la mascota: ");
            int idMascota = int.Parse(Console.ReadLine());
            var mascota = dueno.Mascotas.FirstOrDefault(m => m.ID == idMascota);
            if (mascota == null)
            {
                Console.WriteLine("⚠ Mascota no encontrada.");
                return;
            }

            Console.WriteLine("\n¿Esta vacuna fue aplicada o está programada?");
            Console.WriteLine("1. Ya aplicada");
            Console.WriteLine("2. Programada (fecha futura)");
            Console.Write("Opción: ");
            int opcion = int.Parse(Console.ReadLine());

            Vacuna v = new Vacuna();
            Console.Write("Nombre vacuna: ");
            v.Nombre = Console.ReadLine();
            Console.Write("Lugar: ");
            v.Lugar = Console.ReadLine();

            if (opcion == 1)
            {
                Console.Write("Fecha de aplicación (dd/mm/aaaa): ");
                v.Fecha = DateTime.Parse(Console.ReadLine());
                Console.Write("Tipo: ");
                v.Tipo = Console.ReadLine();
                Console.Write("Dosis: ");
                v.Dosis = int.Parse(Console.ReadLine());
                Console.WriteLine("💉 Vacuna registrada como aplicada.");
            }
            else
            {
                Console.Write("Fecha programada (dd/mm/aaaa): ");
                v.Fecha = DateTime.Parse(Console.ReadLine());
                if (v.Fecha < DateTime.Now)
                {
                    Console.WriteLine("⚠ No se puede programar una vacuna en una fecha pasada.");
                    return;
                }
                Console.Write("Tipo: ");
                v.Tipo = Console.ReadLine();
                Console.Write("Dosis: ");
                v.Dosis = int.Parse(Console.ReadLine());
                Console.WriteLine("📅 Vacuna programada correctamente.");
            }

            mascota.Historial.Vacunas.Add(v);
        }


        // === RECORDATORIOS ===
        public void MostrarRecordatorios()
        {
            Console.WriteLine("\n🔔 Recordatorios de vacunas próximas (7 días):");
            bool hay = false;

            foreach (var d in duenos)
            {
                foreach (var m in d.Mascotas)
                {
                    var prox = m.Historial.VacunasProximas(7);
                    if (prox.Count > 0)
                    {
                        hay = true;
                        Console.WriteLine($"\n🐾 {m.Nombre} ({d.Nombre}):");
                        foreach (var v in prox)
                            Console.WriteLine($"⚠ {v.Nombre} programada para {v.Fecha.ToShortDateString()} en {v.Lugar}");
                    }
                }
            }

            if (!hay)
                Console.WriteLine("No hay recordatorios próximos.");
        }

        // === ESTADÍSTICAS ===
        public void MostrarEstadisticas()
        {
            int totalDuenos = duenos.Count;
            int totalMascotas = duenos.Sum(d => d.Mascotas.Count);
            int totalVacunas = duenos.Sum(d => d.Mascotas.Sum(m => m.Historial.Vacunas.Count));

            Console.WriteLine("\n📊 ESTADÍSTICAS:");
            Console.WriteLine($"Dueños: {totalDuenos}");
            Console.WriteLine($"Mascotas: {totalMascotas}");
            Console.WriteLine($"Vacunas registradas: {totalVacunas}");
        }
    }
}


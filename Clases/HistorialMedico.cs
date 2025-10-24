using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibretaSanitaria
{
    public class HistorialMedico
    {
        public List<Vacuna> Vacunas { get; set; } = new List<Vacuna>();
        public List<string> Observaciones { get; set; } = new List<string>();

        public List<Vacuna> VacunasProximas(int dias)
        {
            var hoy = DateTime.Now;
            return Vacunas
                .Where(v => v.Fecha >= hoy && (v.Fecha - hoy).TotalDays <= dias)
                .ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibretaSanitaria
{
    public class Turno
    {
        public int ID { get; set; }
        public DateTime FechaTurno { get; set; }
        public string Motivo { get; set; }
        public int ID_Veterinario { get; set; }
        public int ID_Mascota { get; set; }
    }
}

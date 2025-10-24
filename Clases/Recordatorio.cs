using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibretaSanitaria
{
    public class Recordatorio
    {
        public int ID { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaProgramada { get; set; }
        public string Estado { get; set; }
        public int ID_Mascota { get; set; }
    }
}

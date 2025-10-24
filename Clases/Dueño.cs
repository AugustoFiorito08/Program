using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibretaSanitaria
{
    public class Dueño
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public List<Mascota> Mascotas { get; set; } = new List<Mascota>();
    }
}

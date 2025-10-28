using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoteles.Back
{
    public class Reserva
    {
        public int Id { get; set; }
        public string NombrePersona { get; set; }
        public int Dni { get; set; }
        public int IdHotel { get; set; }

        public void Agregar(string aNombrePersona,
                             int aDni,
                             int aIdHotel
                             )
        {
            NombrePersona = aNombrePersona;
            Dni = aDni;
            IdHotel = aIdHotel;
        }

    }
}

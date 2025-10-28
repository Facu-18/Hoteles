using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Hoteles.Back
{
    public class Hotel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public int Estrellas { get; set; }
        public void Agregar(string aNombre,
                            string aDireccion,
                            int aEstrellas
                            )
        {
            Nombre = aNombre;
            Direccion = aDireccion;
            Estrellas = aEstrellas;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoteles.Back
{
    public class Reservas
    {
        public DataTable ListaDT { get; set; } = new DataTable();

        public Reservas()
        {
            ListaDT.TableName = "Reservas";
            ListaDT.Columns.Add("Id", typeof(int));
            ListaDT.Columns.Add("NombrePersona");
            ListaDT.Columns.Add("Dni", typeof(int));
            ListaDT.Columns.Add("IdHotel", typeof(int));
            LeerArchivo();
        }

        public void LeerArchivo()
        {
            if (System.IO.File.Exists("Reservas.xml"))
            {
                ListaDT.ReadXml("Reservas.xml");
            }
        }

        public void InsertReserva(Reserva aReserva)
        {
            Random random = new Random();
            int id = random.Next(1, 100);

            ListaDT.Rows.Add();
            int NuevoRenglon = ListaDT.Rows.Count - 1;
            ListaDT.Rows[NuevoRenglon]["Id"] = id;
            ListaDT.Rows[NuevoRenglon]["NombrePersona"] = aReserva.NombrePersona;
            ListaDT.Rows[NuevoRenglon]["Dni"] = aReserva.Dni;
            ListaDT.Rows[NuevoRenglon]["IdHotel"] = aReserva.IdHotel;

            ListaDT.WriteXml("Reservas.xml");
        }

        public Reserva Buscar(string aId)
        {
            try
            {
                int id = Convert.ToInt32(aId);

                Reserva res = new Reserva();


                foreach (DataRow fila in ListaDT.Rows)
                {
                    if (Convert.ToInt32(fila["Id"]) == id)
                    {
                        res.Id = Convert.ToInt32(fila["Id"]);
                        res.NombrePersona = Convert.ToString(fila["NombrePersona"]);
                        res.Dni = Convert.ToInt32(fila["Dni"]);
                        res.IdHotel = Convert.ToInt32(fila["IdHotel"]);
                        break;
                    }
                }
                return res;
            }
            catch (Exception)
            {
                Reserva res = new Reserva();
                return res; 
            }
            
        }



        public Reserva Borrar(string aId)
        {
            try
            {
                int id = Convert.ToInt32(aId);
                Reserva res = new Reserva();
                foreach (DataRow fila in ListaDT.Rows)
                {
                    if (Convert.ToInt32(fila["Id"]) == id)
                    {
                        res.Id = Convert.ToInt32(fila["Id"]);
                        res.NombrePersona = Convert.ToString(fila["NombrePersona"]);
                        res.Dni = Convert.ToInt32(fila["Dni"]);
                        res.IdHotel = Convert.ToInt32(fila["IdHotel"]);
                        fila.Delete();
                        ListaDT.WriteXml("Reservas.xml");
                        break;

                    }
                }
                return res;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

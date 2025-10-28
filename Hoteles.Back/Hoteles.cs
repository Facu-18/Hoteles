using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoteles.Back
{
    public class Hoteles
    {
        public DataTable ListaDT { get; set; } = new DataTable();
    
        public Hoteles() { 
            ListaDT.TableName = "Hoteles";
            ListaDT.Columns.Add("Id", typeof(int));
            ListaDT.Columns.Add("Nombre");
            ListaDT.Columns.Add("Direccion");
            ListaDT.Columns.Add("Estrellas", typeof(int));
            CargarHoteles();
        }

        private void CargarHoteles()
        {
            if (System.IO.File.Exists("Hoteles.xml"))
            {
                ListaDT.ReadXml("Hoteles.xml");
                return;
            }
            
            ListaDT.Rows.Add(1, "Hotel Central", "Av. Siempre Viva 742", 3);
            ListaDT.Rows.Add(2, "Gran Palace", "Calle Corrientes 1200", 5);
            ListaDT.Rows.Add(3, "Costa Azul", "Boulevard del Mar 101", 4);
            ListaDT.Rows.Add(4, "Patagonia Lodge", "Ruta 40 Km 223", 4);
            ListaDT.Rows.Add(5, "Norte Business", "Mitre 555", 3);

           ListaDT.WriteXml("Hoteles.xml", XmlWriteMode.WriteSchema);
        }

        public void InsertHotel(Hotel aHotel)
        {
            Random random = new Random();
            int id = random.Next(1, 100);

            ListaDT.Rows.Add();
            int NuevoRenglon = ListaDT.Rows.Count - 1;
            ListaDT.Rows[NuevoRenglon]["Id"] = id;
            ListaDT.Rows[NuevoRenglon]["Nombre"] = aHotel.Nombre;
            ListaDT.Rows[NuevoRenglon]["Direccion"] = aHotel.Direccion;
            ListaDT.Rows[NuevoRenglon]["Estrellas"] = aHotel.Estrellas;

            ListaDT.WriteXml("Hoteles.xml");
        }

        public Hotel Buscar(string aId)
        {
            try
            {
                int id = Convert.ToInt32(aId);

                Hotel hotel = new Hotel();


                foreach (DataRow fila in ListaDT.Rows)
                {
                    if (Convert.ToInt32(fila["Id"]) == id)
                    {
                        hotel.Id = Convert.ToInt32(fila["Id"]);
                        hotel.Nombre = Convert.ToString(fila["Nombre"]);
                        hotel.Direccion = Convert.ToString(fila["Direccion"]);
                        hotel.Estrellas = Convert.ToInt32(fila["Estrellas"]);
                        break;
                    }
                }
                return hotel;
            }
            catch (Exception)
            {
                Hotel hotel = new Hotel();
                return hotel;
            }

        }



        public Hotel Borrar(string aId)
        {
            try
            {
                int id = Convert.ToInt32(aId);
                Hotel hotel = new Hotel();
                foreach (DataRow fila in ListaDT.Rows)
                {
                    if (Convert.ToInt32(fila["Id"]) == id)
                    {
                        hotel.Id = Convert.ToInt32(fila["Id"]);
                        hotel.Nombre = Convert.ToString(fila["Nombre"]);
                        hotel.Direccion = Convert.ToString(fila["Direccion"]);
                        hotel.Estrellas = Convert.ToInt32(fila["Estrellas"]);
                        fila.Delete();
                        ListaDT.WriteXml("Hoteles.xml");
                        break;

                    }
                }
                return hotel;
            }
            catch (Exception)
            {
                return null;
            }
        }

    }
}

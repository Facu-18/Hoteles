using Hoteles.Back;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hoteles.Front
{
    public partial class Form3 : Form
    {
        Hoteles.Back.Hoteles ListaHoteles = new Hoteles.Back.Hoteles();

        public Form3()
        {
            InitializeComponent();
            dgHoteles.DataSource = ListaHoteles.ListaDT;
            dgListaDeReservas.DataSource = new Reservas().ListaDT;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Hotel hotel = new Hotel();
                int estrellas = Convert.ToInt32(txtEstrellas.Text);
                if (estrellas < 1 || estrellas > 5)
                {
                    lblEstrellas.Text = "La cantidad de estrellas debe ser entre 1 y 5";
                }
                else {

                    hotel.Agregar(txtNombre.Text,
                                txtDireccion.Text,
                                estrellas);

                    ListaHoteles.InsertHotel(hotel);
                }
                
            }
            catch (Exception)
            {
                lblGenerico.Text = "ERROR EN LOS DATOS DE LOS HOTELES";
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Hotel hotel = ListaHoteles.Buscar(txtIdHotel.Text);

            try
            {
                if (hotel.Id != 0)
                {
                    txtNombre.Text = hotel.Nombre;
                    txtDireccion.Text = hotel.Direccion.ToString();
                    txtEstrellas.Text = hotel.Estrellas.ToString();
                    txtNombre.Focus();
                }
                else
                {
                    MessageBox.Show("NO EXISTE UN HOTEL CON ESE ID");
                    txtIdHotel.SelectAll();
                    txtIdHotel.Focus();
                }
            }
            catch (Exception)
            {
                lblGenerico.Text = "ID INVALIDO";
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            Hotel hotel = ListaHoteles.Borrar(txtIdHotel.Text);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}

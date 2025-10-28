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
    public partial class Form1 : Form
    {
        Hoteles.Back.Hoteles ListaHoteles = new Hoteles.Back.Hoteles();
        Reservas ListaReservas = new Reservas();

        public Form1()
        {
            InitializeComponent();
            selectHoteles.DisplayMember = "Nombre";
            selectHoteles.ValueMember = "Id";

            selectHoteles.DataSource = ListaHoteles.ListaDT;   
            dg.DataSource = ListaReservas.ListaDT;

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try {
                Reserva res = new Reserva();
                int dni = Convert.ToInt32(txtDni.Text);
                int idHotel = (int)selectHoteles.SelectedValue;
                res.Agregar(txtNombre.Text,
                            dni,
                            idHotel);

                ListaReservas.InsertReserva(res);
            }
            catch(Exception)
            {
                lblErrorGenerico.Text = "ERROR EN LOS DATOS DE LA RESERVA";
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Reserva res = ListaReservas.Buscar(txtId.Text);

            try {
                if (res.Id != 0)
                {
                    txtNombre.Text = res.NombrePersona;
                    txtDni.Text = res.Dni.ToString();
                    txtId.Text = res.Id.ToString();
                    selectHoteles.SelectedValue = res.IdHotel;


                    txtNombre.Focus();
                }
                else
                {
                    MessageBox.Show("NO EXISTE UNA RESERVA CON ESE ID");
                    txtId.SelectAll();
                    txtId.Focus();
                }
            } catch(Exception) { 
                lblErrorId.Text = "ID INVALIDO";
            }
            
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            Reserva res = ListaReservas.Borrar(txtId.Text);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}

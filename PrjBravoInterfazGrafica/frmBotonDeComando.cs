using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PrjBravoInterfazGrafica
{
    public partial class frmBotonDeComando : Form
    {
        public frmBotonDeComando()
        {
            InitializeComponent();
        }

        private void btnPresentar_Click(object sender, EventArgs e)
        {
            //VARIABLES
            string Nombre = txtNombre.Text;
            string Apellido = txtApellido.Text;
            string Edad = txtEdad.Text;
            string Carrera = txtCarrera.Text;

            //CONCATERNAR
            string cadena = Nombre + Apellido + Edad + Carrera;

            //MSJ

            lblMensaje.Text = $"Hola soy {Nombre} {Apellido}, tengo {Edad} añós u estudio {Carrera}";

            //LIMPIAR CAJA DE DATOS
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtCarrera.Clear();

            txtNombre.Focus();

            
            lstListas.Items.Add(cadena);


            


        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

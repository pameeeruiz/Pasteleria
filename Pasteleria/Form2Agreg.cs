using Pasteleria.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pasteleria
{
    public partial class Form2Agreg : Form
    {
        /// <summary>
        /// Gutierrez Ruiz Evelyn Pamela
        /// Esta clase permite agregar nuevos productos. 
        /// </summary>

        Form1 objFormulario1 = new Form1();
        int idmodifica = 0;
        public Form2Agreg(Form1 formulario1)
        {
            InitializeComponent();
            objFormulario1 = formulario1;
            
        }

        private void InicializarCjaras()
        {
            Producto registroseleccionado =
               objFormulario1.ObtenerProductoSeleccionado();

            textBox1.Text = registroseleccionado.NombrePastel;
            textBox2.Text = registroseleccionado.Sabor;
            textBox3.Text = registroseleccionado.Tamaño;

            idmodifica = registroseleccionado.Id;
        }

        private void btnAg_Click(object sender, EventArgs e)
        {
            int nuevoID = objFormulario1.obtenerId();

            Producto nuevo = new Producto(
                nuevoID,
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
            );

            objFormulario1.agregarregistro(nuevo);
            this.Close();

        }


    }
}

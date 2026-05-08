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
    public partial class Form3Edit : Form
    {
        /// <summary>
        /// Gutierrez Ruiz Evelyn Pamela
        /// Esta clase permite editar la información de un producto seleccionado.
        /// </summary>

        Form1 objFormulario1 = new Form1();
        int idproducto = 0;

        public Form3Edit(Form1 formulario1)
        {
            InitializeComponent();
            objFormulario1 = formulario1;
            InicializarCajas();
        }

        private void InicializarCajas()
        {
            Producto seleccionado = objFormulario1.ObtenerProductoSeleccionado();

            textBox1.Text = seleccionado.NombrePastel;
            textBox2.Text = seleccionado.Sabor;
            textBox3.Text = seleccionado.Tamaño;

            idproducto = seleccionado.Id;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Producto actualizado = new Producto(
                idproducto,
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
            );

            objFormulario1.actualizarregistro(actualizado);

            this.Close();

        }
    }
}

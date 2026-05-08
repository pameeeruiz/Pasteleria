using Pasteleria.Clases;
using System;
using System.Collections;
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
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela
    /// Esta clase administra el CRUD de productos y muestra la información en un DataGridView.
    /// </summary>
    public partial class Form1 : Form
    {
        List<Producto> Listproductos = new List<Producto>();
        public Form1()
        {
            InitializeComponent();
            InicializarGrid();
        }

        private void InicializarGrid()
        {
            Listproductos.Add(new Producto(1,"Tres leches", "Vainilla", "Grande"));
            Listproductos.Add(new Producto(2,"Moka","Moka", "Mediano"));
            Listproductos.Add(new Producto(3,"Couco","Coco","Grande"));

            bindingSource1.DataSource = Listproductos;
            dgvVi.DataSource = bindingSource1;

            dgvVi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVi.MultiSelect = false;
            dgvVi.ReadOnly = true;

            dgvVi.Columns["Id"].HeaderText = "ID";
            dgvVi.Columns["NombrePastel"].HeaderText = "Nombre Pastel";
            dgvVi.Columns["Sabor"].HeaderText = "Sabor";
            dgvVi.Columns["Tamaño"].HeaderText = "Tamaño";

        }

        public Producto ObtenerProductoSeleccionado()
        {
            return (Producto)dgvVi.CurrentRow.DataBoundItem;
        }

        public void actualizarregistro(Producto registroactualizado) 
        {
            Producto datomodificado = Listproductos.FirstOrDefault(p => p.Id == registroactualizado.Id);
            
            datomodificado.NombrePastel = registroactualizado.NombrePastel;
            datomodificado.Sabor = registroactualizado.Sabor;
            datomodificado.Tamaño = registroactualizado.Tamaño;

            bindingSource1.ResetBindings(false);
        }

        public int obtener()
        {
            return Listproductos.Count();
        }

        public void agregarregistro(Producto nuevoproducto)
        {
            Listproductos.Add(nuevoproducto);
            bindingSource1.ResetBindings(false);
        }

        public int obtenerId() 
        {
            if (Listproductos.Count == 0)
                return 1;
            return Listproductos.Max(x => x.Id) + 1;
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            Form2Agreg formulario3 = new Form2Agreg(this);
            formulario3.ShowDialog();
        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
            Producto datoseliminar =
               (Producto)dgvVi.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "¿Desea eliminar el producto?",
                "Eliminar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Listproductos.Remove(datoseliminar);
                bindingSource1.ResetBindings(false);
            }

        }

        private void Editar_Click(object sender, EventArgs e)
        {
            Form3Edit formulario2 = new Form3Edit(this);
            formulario2.ShowDialog();
        }
    }
}

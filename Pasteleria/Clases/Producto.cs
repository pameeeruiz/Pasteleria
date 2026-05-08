using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 
    /// Esta clase representa un producto de la pastelería.
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }
        public string NombrePastel { get; set; }
        public string Sabor { get; set; }
        public string Tamaño { get; set; }

        public Producto(int id, string nombrePastel, string sabor, string tamaño) 
        {
            this.Id = id;
            this.NombrePastel = nombrePastel;
            this.Sabor = sabor;
            this.Tamaño = tamaño;
        }
    }
}

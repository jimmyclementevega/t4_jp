using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TarT4
{
    internal class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }
        public Producto(string codigo, string nombre, int cantidad, decimal precio)
        {
            Codigo = codigo.ToUpper();
            Nombre = nombre;
            Cantidad = cantidad;
            Precio = precio;
            Total = cantidad * precio;
        }
    }
}

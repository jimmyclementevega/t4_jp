using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TarT4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Producto[] productos = new Producto[5];
        int contador = 0;

        private void btnInser_Click(object sender, EventArgs e)
        {
            if (contador >= productos.Length)
            {
                MessageBox.Show("Límite de productos alcanzado");
                return;
            }
            string codigo = txtCodigo.Text.Trim().ToUpper();
            string nombre = txtNombre.Text.Trim();
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido");
                return;
            }
            productos[contador] = new Producto(codigo, nombre, cantidad, precio);
            contador++;
            MostrarProductos();
            LimpiarCampos();
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim().ToUpper();
            for (int i = 0; i < contador; i++)
            {
                if (productos[i] != null && productos[i].Codigo == codigo)
                {
                    productos[i].Nombre = txtNombre.Text.Trim();
                    if (int.TryParse(txtCantidad.Text, out int cantidad))
                        productos[i].Cantidad = cantidad;
                    if (decimal.TryParse(txtPrecio.Text, out decimal nuevoPrecio))
                        productos[i].Precio = nuevoPrecio;
                    productos[i].Total = productos[i].Cantidad *
                   productos[i].Precio;
                    MostrarProductos();
                    LimpiarCampos();
                    return;
                }
            }
            MessageBox.Show("Producto no encontrado");
        }

        private void btnEli_Click(object sender, EventArgs e)
        {
            if (dgvpr.CurrentRow == null)
            {
                MessageBox.Show("No hay una fila o celda seleccionada.");
                return;
            }
            string codigo = dgvpr.CurrentRow?.Cells[0]?.Value?.ToString() ??
           "";
            bool encontrado = false;
            for (int i = 0; i < contador; i++)
            {
                if (productos[i] != null && productos[i].Codigo == codigo)
                {
                    for (int j = i; j < contador - 1; j++)
                    {
                        productos[j] = productos[j + 1];
                    }
                    productos[contador - 1] = null;
                    contador--;
                    encontrado = true;
                    break;
                }
            }
            if (encontrado)
            {
                MostrarProductos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }

        private void btnBus_Click(object sender, EventArgs e)
        {
            string criterio = txtCodigo.Text.Trim().ToLower();
            var resultado = productos
            .Where(p => p != null &&
            (p.Nombre.ToLower().Contains(criterio) ||
           p.Codigo.ToLower().Contains(criterio)))
            .ToArray();
            dgvpr.DataSource = null;
            dgvpr.DataSource = resultado;
        }

        private void btnOrd_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < contador - 1; i++)
            {
                for (int j = 0; j < contador - 1; j++)
                {
                    if (productos[j] != null && productos[j + 1] != null &&
                    string.Compare(productos[j].Nombre, productos[j + 1].Nombre)
                   > 0)
                    {
                        var temp = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = temp;
                    }
                }
            }
            MostrarProductos();
        }
        private void dgvpr_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && productos[e.RowIndex] != null)
            {
                txtCodigo.Text = productos[e.RowIndex].Codigo;
                txtNombre.Text = productos[e.RowIndex].Nombre;
                txtCantidad.Text = productos[e.RowIndex].Cantidad.ToString();
                txtPrecio.Text = productos[e.RowIndex].Precio.ToString();
            }
        }
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
        }

        private void MostrarProductos()
        {
            var datos = productos.Where(p => p != null).ToArray();
            dgvpr.DataSource = null;
            dgvpr.DataSource = datos;
        }
    }
}

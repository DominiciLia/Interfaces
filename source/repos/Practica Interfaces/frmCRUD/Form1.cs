using Entidades;
using LogicaDeNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace frmCRUD
{
    public partial class Form1 : Form
    {

        LogicaNegocioProducto logica = new LogicaNegocioProducto();
        LogicaNegocioCliente logicaCliente = new LogicaNegocioCliente();
        public Form1()
        {
            InitializeComponent();

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CargarDatosProducto();
            CargarDatosCliente();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CargarDatosCliente()
        {
            dataGridView1.DataSource = logicaCliente.Leer();
        }


        private void CargarDatosProducto()
        {
            dataGridView2.DataSource = logica.Leer();
        }

        private void LimpiarCliente()
        {
            txtIDCliente.Clear();
            txtNombreCliente.Clear();
            txtApellidoCliente.Clear();
            txtCiudadCliente.Clear();
        }
        private void LimpiarProd()
        {
            TxtProductoID.Clear();
            txtNomProducto.Clear();
            txtClienteIDProd.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();

        }

        private void RefrescarCliente()
        {
            dataGridView1.DataSource = logicaCliente.Leer();

            LimpiarCliente();
        }

        private void RefrescarProd()
        {
            dataGridView2.DataSource = logica.Leer();

            LimpiarProd();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                txtIDCliente.Text = fila.Cells["ClienteID"].Value.ToString();
                txtNombreCliente.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoCliente.Text = fila.Cells["Apellido"].Value.ToString();
                txtCiudadCliente.Text = fila.Cells["Ciudad"].Value.ToString();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView2.Rows[e.RowIndex];

                TxtProductoID.Text = fila.Cells["ProductoID"].Value.ToString();
                txtNomProducto.Text = fila.Cells["NombreProducto"].Value.ToString();
                txtClienteIDProd.Text = fila.Cells["ClienteID"].Value.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value.ToString();
                txtPrecio.Text = fila.Cells["precio"].Value.ToString();
            }
        }

        private void btnSalvarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                Producto producto = new Producto()
                {
                    NombreProducto = txtNomProducto.Text,
                    ClienteID = Convert.ToInt32(txtClienteIDProd.Text),
                    Cantidad = Convert.ToInt32(txtCantidad.Text),
                    precio = Convert.ToDecimal(txtPrecio.Text)
                };

                logica.Insertar(producto);

                MessageBox.Show("Producto agregado correctamente");

                RefrescarProd();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateProducto_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(TxtProductoID.Text))
                    {
                        MessageBox.Show("Seleccione un producto");
                        return;
                    }

                    Producto producto = new Producto()
                    {
                        ProductoID = Convert.ToInt32(TxtProductoID.Text),
                        NombreProducto = txtNomProducto.Text,
                        ClienteID = Convert.ToInt32(txtClienteIDProd.Text),
                        Cantidad = Convert.ToInt32(txtCantidad.Text),
                        precio = Convert.ToDecimal(txtPrecio.Text)
                    };

                    logica.Actualizar(producto);

                    MessageBox.Show("Producto actualizado correctamente");

                    RefrescarProd();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnDeleteProducto_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtProductoID.Text))
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }

                DialogResult respuesta = MessageBox.Show("¿Desea eliminar este producto?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    logica.Eliminar(Convert.ToInt32(TxtProductoID.Text));

                    MessageBox.Show("Producto eliminado correctamente");

                    RefrescarProd();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefrescarProducto_Click(object sender, EventArgs e)
        {
            RefrescarProd();
        }

        private void btnSalvarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente()
                {
                    Nombre = txtNombreCliente.Text,
                    Apellido = txtApellidoCliente.Text,
                    Ciudad = txtCiudadCliente.Text
                };

                logicaCliente.Insertar(cliente);

                MessageBox.Show("Cliente agregado correctamente");

                RefrescarCliente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateCliente_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtIDCliente.Text))
                    {
                        MessageBox.Show("Seleccione un cliente");
                        return;
                    }

                    Cliente cliente = new Cliente()
                    {
                        ClienteID = Convert.ToInt32(txtIDCliente.Text),
                        Nombre = txtNombreCliente.Text,
                        Apellido = txtApellidoCliente.Text,
                        Ciudad = txtCiudadCliente.Text
                    };

                    logicaCliente.Actualizar(cliente);

                    MessageBox.Show("Cliente actualizado correctamente");

                    RefrescarCliente();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnRefrescarCliente_Click(object sender, EventArgs e)
        {
            RefrescarCliente();
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIDCliente.Text))
                {
                    MessageBox.Show("Seleccione un cliente");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este cliente?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    logicaCliente.Eliminar(Convert.ToInt32(txtIDCliente.Text));

                    MessageBox.Show("Cliente eliminado correctamente");

                    RefrescarCliente();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
 
    

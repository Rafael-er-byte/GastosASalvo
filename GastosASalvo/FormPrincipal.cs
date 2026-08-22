using System;
using System.Linq;
using System.Windows.Forms;
using GastosASalvo.Business;

namespace GastosASalvo
{
    public partial class FormPrincipal : Form
    {
        private ServicioConsultaGastos _servicioConsulta;

        public FormPrincipal()
        {
            InitializeComponent();
            _servicioConsulta = new ServicioConsultaGastos(BaseDatosMemoria.Gastos);
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            ConfigurarColumnasDataGridView();
            CargarCategorias();
            CargarHistorial();
        }

        private void ConfigurarColumnasDataGridView()
        {
            dgvGastos.AutoGenerateColumns = false;
            dgvGastos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvGastos.Columns.Clear();

            dgvGastos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvGastos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvGastos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvGastos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Descripción",
                DataPropertyName = "Descripcion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // Add Categorias column (will be populated manually)
            dgvGastos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categorias",
                HeaderText = "Categorías",
                DataPropertyName = "Categorias",
                Width = 150,
                Visible = false
            });
        }

        private void CargarCategorias()
        {
            var categorias = _servicioConsulta.verCategorias();
            cmbCategoria.Items.Clear();
            foreach (var cat in categorias)
            {
                cmbCategoria.Items.Add(cat.ToString());
            }
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;

            cmbFiltroCategoria.Items.Clear();
            cmbFiltroCategoria.Items.Add("Todas");
            foreach (var cat in categorias)
            {
                cmbFiltroCategoria.Items.Add(cat.ToString());
            }
            cmbFiltroCategoria.SelectedIndex = 0;
        }

        private void CargarHistorial()
        {
            try
            {
                string[] categoriasFiltro = null;
                if (cmbFiltroCategoria.SelectedIndex > 0)
                {
                    categoriasFiltro = new[] { cmbFiltroCategoria.SelectedItem.ToString() };
                }

                var gastos = _servicioConsulta.verGastosPorFiltro(
                    null,
                    null,
                    categoriasFiltro,
                    "DES");

                dgvGastos.DataSource = null;
                dgvGastos.DataSource = gastos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("Debe ingresar una descripción", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtCantidad.Text, out double cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser un número mayor a cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int nuevoId = BaseDatosMemoria.Gastos.Any() 
                    ? BaseDatosMemoria.Gastos.Max(g => g.Id) + 1 
                    : 1;

                var categoria = (Categoria)Enum.Parse(typeof(Categoria), cmbCategoria.SelectedItem.ToString());
                var nuevoGasto = new Gasto(
                    nuevoId,
                    dtpFecha.Value,
                    cantidad,
                    txtDescripcion.Text,
                    new[] { categoria });

                BaseDatosMemoria.AgregarGasto(nuevoGasto);

                _servicioConsulta = new ServicioConsultaGastos(BaseDatosMemoria.Gastos);

                CargarHistorial();

                txtDescripcion.Clear();
                txtCantidad.Clear();
                dtpFecha.Value = DateTime.Now;

                MessageBox.Show("Gasto agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar gasto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            var formReportes = new FormReportes();
            formReportes.ShowDialog();
        }

        private void btnAnaliticas_Click(object sender, EventArgs e)
        {
            var formAnaliticas = new FormAnaliticas();
            formAnaliticas.ShowDialog();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            _servicioConsulta = new ServicioConsultaGastos(BaseDatosMemoria.Gastos);
            CargarHistorial();
        }
    }
}

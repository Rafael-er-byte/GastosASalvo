using System;
using System.Linq;
using System.Windows.Forms;
using GastosASalvo.Business;

namespace GastosASalvo
{
    public partial class FormReportes : Form
    {
        private ServicioReportes _servicioReportes;

        public FormReportes()
        {
            InitializeComponent();
            _servicioReportes = new ServicioReportes(BaseDatosMemoria.Gastos);
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            ConfigurarColumnasDataGridView();
            CargarCategorias();
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
        }

        private void ConfigurarColumnasDataGridView()
        {
            dgvReporte.AutoGenerateColumns = false;
            dgvReporte.Columns.Clear();

            dgvReporte.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvReporte.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvReporte.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvReporte.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Descripción",
                DataPropertyName = "Descripcion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // Add Categorias column (will be populated manually)
            dgvReporte.Columns.Add(new DataGridViewTextBoxColumn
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
            var categorias = Enum.GetValues<Categoria>();
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Todas");
            foreach (var cat in categorias)
            {
                cmbCategoria.Items.Add(cat.ToString());
            }
            cmbCategoria.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                string[] categoriasFiltro = null;
                if (cmbCategoria.SelectedIndex > 0)
                {
                    categoriasFiltro = new[] { cmbCategoria.SelectedItem.ToString() };
                }
                else
                {
                    categoriasFiltro = new[] { "Todas" };
                }

                _servicioReportes = new ServicioReportes(BaseDatosMemoria.Gastos);

                var reporte = _servicioReportes.generarReporte(
                    dtpFechaInicio.Value,
                    dtpFechaFin.Value,
                    categoriasFiltro);

                dgvReporte.DataSource = null;
                dgvReporte.DataSource = reporte.Historial;

                lblTotalValor.Text = $"${reporte.Total:N2}";
                lblPromedioValor.Text = $"${reporte.PromedioPorDia:N2}";
                lblCantidadValor.Text = reporte.Historial.Length.ToString();
                lblPeriodoValor.Text = $"{reporte.FechaInicio:dd/MM/yyyy} - {reporte.FechaFin:dd/MM/yyyy}";

                MessageBox.Show("Reporte generado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

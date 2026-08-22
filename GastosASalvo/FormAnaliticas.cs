using System;
using System.Linq;
using System.Windows.Forms;
using GastosASalvo.Business;

namespace GastosASalvo
{
    public partial class FormAnaliticas : Form
    {
        public FormAnaliticas()
        {
            InitializeComponent();
        }

        private void FormAnaliticas_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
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

        private void btnTop10_Click(object sender, EventArgs e)
        {
            try
            {
                var top10 = Analiticas.ObtenerTop10Gastos();
                dgvResultados.DataSource = null;
                dgvResultados.DataSource = top10.ToArray();

                if (dgvResultados.Columns.Count > 0)
                {
                    dgvResultados.Columns["Categorias"].Visible = false;
                }

                lblResultado.Text = $"Top 10 Gastos más Grandes ({top10.Count()} gastos)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener Top 10: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGastoMasGrande_Click(object sender, EventArgs e)
        {
            try
            {
                var gastoMasGrande = Analiticas.ObtenerGastoMasGrande(
                    dtpFechaInicio.Value,
                    dtpFechaFin.Value);

                if (gastoMasGrande != null)
                {
                    dgvResultados.DataSource = null;
                    dgvResultados.DataSource = new[] { gastoMasGrande };

                    if (dgvResultados.Columns.Count > 0)
                    {
                        dgvResultados.Columns["Categorias"].Visible = false;
                    }

                    lblResultado.Text = $"Gasto más Grande del Período: ${gastoMasGrande.Cantidad:N2}";
                }
                else
                {
                    dgvResultados.DataSource = null;
                    lblResultado.Text = "No hay gastos en el período seleccionado";
                    MessageBox.Show("No hay gastos en el período seleccionado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener gasto más grande: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            try
            {
                Categoria? categoriaSeleccionada = null;
                if (cmbCategoria.SelectedIndex > 0)
                {
                    categoriaSeleccionada = (Categoria)Enum.Parse(typeof(Categoria), cmbCategoria.SelectedItem.ToString());
                }

                double promedio = Analiticas.Promedio(categoriaSeleccionada);

                dgvResultados.DataSource = null;

                string categoriaTexto = categoriaSeleccionada.HasValue 
                    ? categoriaSeleccionada.Value.ToString() 
                    : "Todas las categorías";

                lblResultado.Text = $"Promedio de {categoriaTexto}: ${promedio:N2}";

                MessageBox.Show($"Promedio de {categoriaTexto}: ${promedio:N2}", "Promedio", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular promedio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

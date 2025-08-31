using System;
using System.Drawing;
using System.Windows.Forms;

namespace _3MLIDTS_AlexisDavid_03cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DiseñarFormulario(); // Aplicamos estilos modernos
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido al Conversor de Temperaturas 🌡️",
                "Conversor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtcelsius.Text))
                {
                    MessageBox.Show("Por favor ingresa un valor en Celsius.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double celsius = Convert.ToDouble(txtcelsius.Text);
                double fahrenheit = (celsius * 9 / 5) + 32;
                double kelvin = celsius + 273.15;

                txtFahrenheit.Text = fahrenheit.ToString("F2");
                txtkelvin.Text = kelvin.ToString("F2");

                MessageBox.Show($"✅ Conversión realizada:\n\n" +
                                $"Celsius: {celsius}°C\n" +
                                $"Fahrenheit: {fahrenheit:F2}°F\n" +
                                $"Kelvin: {kelvin:F2}K",
                                "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Seguro que deseas borrar los datos?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                txtcelsius.Clear();
                txtFahrenheit.Clear();
                txtkelvin.Clear();

                MessageBox.Show("Los campos fueron borrados exitosamente 🗑️",
                    "Limpieza", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 🎨 Método para aplicar estilos visuales modernos
        private void DiseñarFormulario()
        {
            // Fondo general
            this.BackColor = Color.White;
            this.Text = "🌡️ Conversor de Temperaturas - Profesional";
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Estilo TextBox
            txtcelsius.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            txtFahrenheit.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            txtkelvin.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            txtcelsius.BackColor = Color.AliceBlue;
            txtFahrenheit.BackColor = Color.Honeydew;
            txtkelvin.BackColor = Color.Lavender;

            // Labels
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
                    lbl.ForeColor = Color.DimGray;
                }
            }

            // Botón aceptar (verde)
            btnaceptar.BackColor = Color.MediumSeaGreen;
            btnaceptar.ForeColor = Color.White;
            btnaceptar.FlatStyle = FlatStyle.Flat;
            btnaceptar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnaceptar.FlatAppearance.BorderSize = 0;

            // Botón cancelar (rojo)
            btncancelar.BackColor = Color.IndianRed;
            btncancelar.ForeColor = Color.White;
            btncancelar.FlatStyle = FlatStyle.Flat;
            btncancelar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btncancelar.FlatAppearance.BorderSize = 0;
        }
    }
}

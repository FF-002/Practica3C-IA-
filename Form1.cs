using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Practica3C__IA_
{
    public partial class Form1 : Form
    {
        TextBox txtCelsius;
        TextBox txtFahrenheit;
        TextBox txtKelvin;

        RadioButton rbCelsius;
        RadioButton rbFahrenheit;
        RadioButton rbKelvin;

        Button btnCalcular;
        Button btnLimpiar;

        public Form1()
        {
            InitializeComponent();
            BloquearTextos();
        }

        private void InitializeComponent()
        {
            this.Text = "Conversor de Temperatura";
            this.Size = new Size(520, 320);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblC = new Label { Text = "Celsius", Location = new Point(40, 30) };
            Label lblF = new Label { Text = "Fahrenheit", Location = new Point(40, 70) };
            Label lblK = new Label { Text = "Kelvin", Location = new Point(40, 110) };

            txtCelsius = new TextBox { Name = "txtCelsius", Location = new Point(150, 30), Width = 150 };
            txtFahrenheit = new TextBox { Name = "txtFahrenheit", Location = new Point(150, 70), Width = 150 };
            txtKelvin = new TextBox { Name = "txtKelvin", Location = new Point(150, 110), Width = 150 };

            GroupBox grupo = new GroupBox
            {
                Text = "Temperatura de entrada",
                Location = new Point(40, 150),
                Size = new Size(330, 70)
            };

            rbCelsius = new RadioButton { Text = "Celsius", Location = new Point(10, 30) };
            rbFahrenheit = new RadioButton { Text = "Fahrenheit", Location = new Point(110, 30) };
            rbKelvin = new RadioButton { Text = "Kelvin", Location = new Point(220, 30) };

            rbCelsius.CheckedChanged += rbCelsius_CheckedChanged;
            rbFahrenheit.CheckedChanged += rbFahrenheit_CheckedChanged;
            rbKelvin.CheckedChanged += rbKelvin_CheckedChanged;

            grupo.Controls.AddRange(new Control[] { rbCelsius, rbFahrenheit, rbKelvin });

            btnCalcular = new Button
            {
                Text = "Calcular",
                Name = "btnCalcular",
                Location = new Point(400, 50),
                BackColor = Color.Red,
                ForeColor = Color.White
            };

            btnLimpiar = new Button
            {
                Text = "Limpiar",
                Name = "btnLimpiar",
                Location = new Point(400, 100),
                BackColor = Color.LimeGreen,
                ForeColor = Color.White
            };

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            this.Controls.AddRange(new Control[]
            {
                lblC,lblF,lblK,
                txtCelsius,txtFahrenheit,txtKelvin,
                grupo,btnCalcular,btnLimpiar
            });
        }

        void BloquearTextos()
        {
            txtCelsius.Enabled = false;
            txtFahrenheit.Enabled = false;
            txtKelvin.Enabled = false;
        }

        private void rbCelsius_CheckedChanged(object sender, EventArgs e)
        {
            BloquearTextos();
            txtCelsius.Enabled = true;
        }

        private void rbFahrenheit_CheckedChanged(object sender, EventArgs e)
        {
            BloquearTextos();
            txtFahrenheit.Enabled = true;
        }

        private void rbKelvin_CheckedChanged(object sender, EventArgs e)
        {
            BloquearTextos();
            txtKelvin.Enabled = true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (rbCelsius.Checked)
                {
                    double c = Convert.ToDouble(txtCelsius.Text);
                    txtFahrenheit.Text = ((c * 9 / 5) + 32).ToString("0.00");
                    txtKelvin.Text = (c + 273.15).ToString("0.00");
                }
                else if (rbFahrenheit.Checked)
                {
                    double f = Convert.ToDouble(txtFahrenheit.Text);
                    txtCelsius.Text = ((f - 32) * 5 / 9).ToString("0.00");
                    txtKelvin.Text = (((f - 32) * 5 / 9) + 273.15).ToString("0.00");
                }
                else if (rbKelvin.Checked)
                {
                    double k = Convert.ToDouble(txtKelvin.Text);
                    txtCelsius.Text = (k - 273.15).ToString("0.00");
                    txtFahrenheit.Text = (((k - 273.15) * 9 / 5) + 32).ToString("0.00");
                }
            }
            catch
            {
                MessageBox.Show("Ingrese un valor numérico válido");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }
    }
}

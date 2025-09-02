using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorProjectlol
{
    public partial class Form1 : Form
    {
        private double valor1 = 0;
        private string operacion = string.Empty;
        private bool iniciandoNumero = true;
        private double memoria = 0; // 🔹 memoria de calculadora

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            txtPantalla.Text = "0";
        }

        private void EscribirNumero(string digito)
        {
            if (iniciandoNumero || txtPantalla.Text == "0")
            {
                txtPantalla.Text = digito;
                iniciandoNumero = false;
            }
            else
            {
                txtPantalla.Text += digito;
            }
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            EscribirNumero(boton.Text);
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            var sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (!txtPantalla.Text.Contains(sep))
            {
                if (iniciandoNumero)
                {
                    txtPantalla.Text = "0" + sep;
                    iniciandoNumero = false;
                }
                else
                {
                    txtPantalla.Text += sep;
                }
            }
        }

        private void btnOperacion_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valorActual))
            {
                valor1 = valorActual;
                var boton = (Button)sender;
                operacion = boton.Text;
                iniciandoNumero = true;
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPantalla.Text, out double valor2)) return;

            double resultado = 0;
            try
            {
                switch (operacion)
                {
                    case "+": resultado = valor1 + valor2; break;
                    case "−":
                    case "-": resultado = valor1 - valor2; break;
                    case "×":
                    case "*": resultado = valor1 * valor2; break;
                    case "÷":
                    case "/":
                        if (valor2 == 0)
                        {
                            MessageBox.Show("No se puede dividir entre 0");
                            return;
                        }
                        resultado = valor1 / valor2;
                        break;
                    case "^":
                        resultado = Math.Pow(valor1, valor2);
                        break;
                    default:
                        resultado = valor2;
                        break;
                }

                txtPantalla.Text = resultado.ToString(CultureInfo.CurrentCulture);
                iniciandoNumero = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            valor1 = 0;
            operacion = string.Empty;
            txtPantalla.Text = "0";
            iniciandoNumero = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (!iniciandoNumero && txtPantalla.Text.Length > 0)
            {
                txtPantalla.Text = txtPantalla.Text.Substring(0, txtPantalla.Text.Length - 1);
                if (txtPantalla.Text.Length == 0)
                {
                    txtPantalla.Text = "0";
                    iniciandoNumero = true;
                }
            }
        }

        // 🔹 Funciones científicas
        private void btnSqrt_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Sqrt(valor).ToString(CultureInfo.CurrentCulture);
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = Math.PI.ToString(CultureInfo.CurrentCulture);
            iniciandoNumero = true;
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Log10(valor).ToString(CultureInfo.CurrentCulture);
        }

        // 🔹 Botones de memoria
        private void btnMC_Click(object sender, EventArgs e) { memoria = 0; }
        private void btnMR_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = memoria.ToString(CultureInfo.CurrentCulture);
            iniciandoNumero = true;
        }
        private void btnMPlus_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                memoria += valor;
        }
        private void btnMMinus_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                memoria -= valor;
        }

        // 🔹 4 botones extra
        private void btnSin_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Sin(valor).ToString(CultureInfo.CurrentCulture);
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Cos(valor).ToString(CultureInfo.CurrentCulture);
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Tan(valor).ToString(CultureInfo.CurrentCulture);
        }

        private void btnAbs_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out double valor))
                txtPantalla.Text = Math.Abs(valor).ToString(CultureInfo.CurrentCulture);
        }

        // 🔹 soporte teclado (igual que antes, se mantiene)
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // ... el código de teclado que ya tienes ...
        }
    }
}

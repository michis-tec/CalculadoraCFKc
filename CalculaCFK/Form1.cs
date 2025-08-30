using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculaCFK
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void BnCalcular_Click(object sender, EventArgs e)
        {
            if (TbCelsius.Text !="" || TbFahrenheit.Text !="" || TbKelvin.Text != "")
            {
                MessageBox.Show("Inicio");
                if (!string.IsNullOrEmpty(TbCelsius.Text))
                {
                    MessageBox.Show("Celsius");
                    float Ce = float.Parse(TbCelsius.Text);
                    float Fa2 = (Ce * 9f / 5F) + 32;
                    TbFahrenheit.Text = Fa2.ToString();
                    float Ke = Ce + 273;
                    TbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(TbFahrenheit.Text))
                {
                    MessageBox.Show("Fahrenhait");
                    float Fa = float.Parse(TbFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    TbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    TbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(TbKelvin.Text))
                {
                    MessageBox.Show("kelvin");
                    float Ke = float.Parse(TbKelvin.Text);
                    float Ce = Ke - 273;
                    TbCelsius.Text = Ce.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese los valores en los TextBoxs para el calculo de temperatura");
            }

                
        }  
       

        private void TbCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void LbCelsius_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TbFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void TbKelvin_TextChanged(object sender, EventArgs e)
        {

        }

        private void BnLimpiar_Click(object sender, EventArgs e)
        {
            TbCelsius.Clear();
            TbFahrenheit.Clear();
            TbKelvin.Clear();
        }

        private void LbTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}

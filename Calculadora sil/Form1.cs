using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_sil
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int Num1 = int.Parse(Num1.Text);
            int Num2 = int.Parse(Num2.Text);
            int suma = Num1 + Num2;
            MessageBox.Show("El Resultado de la suma es" + suma);
        }

        private void Num2_TextChanged(object sender, EventArgs e)
        {
            int Num1 = int.Parse(Num1.Text);
            int Num2 = int.Parse(Num2.Text);
            int resta = Num1 - Num2;
            MessageBox.Show("El Resultado de la resta es" - resta);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            float Num1 = float.Parse(Num1.Text);
            float Num2 = float.Parse(Num2.Text);
            if (Num2 > 0)
            {
                float division = Num1 / Num2;

                MessageBox.Show(int Num1 = int.Parse(Num1.Text);
                int Num2 = int.Parse(Num2.Text);
                int resta = Num1 - Num2;
                MessageBox.Show("El Resultado es" + division);
            }
            else
            {
                MessageBox.Show("La division es indefinida");
            }
        }

    }
   

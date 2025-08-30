using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3O_LIDTS_RodrigoNandayapa_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcularTemps_Click(object sender, EventArgs e)
        {
            /*El casi total de nuestro código esta accionado al objeto boton
              que se le nombro boton Calcular temperaturas */
            if (TbCelcius.Text !="" || TbFahrenhait.Text != ""|| TbKelvin.Text!= "")
            { 
                /* En este bloque se estructura el procedimiento y las formulas
                 para calcular los grados celcius*/
                MessageBox.Show("Inicio");
                if (!string.IsNullOrEmpty (TbCelcius.Text)) {

                    MessageBox.Show("Celcius");
                    float Ce = float.Parse(TbCelcius.Text);
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    TbFahrenhait.Text = Fa.ToString();
                    float Ke = Ce + 273;
                    TbKelvin.Text = Ke.ToString();
                    /* En este bloque se estructura el procedimiento y las formulas
                 para calcular los grados Fahrenheit*/
                }
                else if(!string.IsNullOrEmpty(TbFahrenhait.Text)) {
                    MessageBox.Show("Fahrenhait");
                    float Fa= float.Parse(TbFahrenhait.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    TbCelcius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    TbKelvin.Text = Ke.ToString();

                    /* En este bloque se estructura el procedimiento y las formulas
                 para calcular los grados Kelvin*/
                }
                else if(!string.IsNullOrEmpty(TbKelvin.Text)) {
                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(TbKelvin.Text);
                    float Ce = Ke - 273;
                    TbCelcius.Text = Ce.ToString();
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    TbFahrenhait.Text = Fa.ToString();

                }
            }
            else
            {
                MessageBox.Show("Ingrese los valorers en los TextBox para el calculo de temperatura");
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            /*Por ultimo nuestro boton limpiar que al accionarlo
             limpia los Textbox con carcateres*/

           /* TbCelcius.Text ="0.0";
            TbFahrenhait.Text =" 0.0";
            TbKelvin.Text = "0.0";*/

            TbCelcius.Clear();
            TbFahrenhait.Clear();
            TbKelvin.Clear(); 

        }
    }
}

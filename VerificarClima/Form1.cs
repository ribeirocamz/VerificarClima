using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VerificarClima
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblData.Text = ($"Data: {DateTime.Now.ToString()}");
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            //TRATAMENTO DE ERROS:

            //Verificar se o campo TEMPERATURA está vazio:
            if (txbTemperatura.Text == "")
            {
                MessageBox.Show("Insira a temperatura!", "ERRO!",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //INICIAR O PROGRAMA:
            else
            {
                //Pegar os valores do Form:
                double temperatura = double.Parse(txbTemperatura.Text);

                

                //Verificar a temperatura:
                if (temperatura < 15)
                {
                    lblClima.Text = ("Clima: Frio");
                    pibImagem.Image = Properties.Resources.frio;
                }
                else if (temperatura >= 15 && temperatura <= 30)
                {
                    lblClima.Text = ("Clima: Agradável");
                    pibImagem.Image = Properties.Resources.sol;
                }
                else if (temperatura > 30)
                {
                    lblClima.Text = ("Clima: Calor");
                    pibImagem.Image = Properties.Resources.calor;
                }
            }
        }

        private void txbTemperatura_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnVerificar.PerformClick();
            }
        }

    }
}
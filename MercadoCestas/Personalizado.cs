using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MercadoCestas
{
    public partial class Personalizado : Form
    {

        double arroz = 15.00;
        double feijao = 7.00;
        double macarrao = 5.00;
        double oleo = 8.00;
        double sal = 3.00;
        double acucar = 10.00;
        double cafe = 25.00;
        double farinhadetrigo = 8.00;
        double pastadedente = 4.00;
        double biscoitodesal = 6.00;
        double bolacherecheada = 5.00;
        double farofatemperada = 4.00;
        int valor;
        double valorArroz, valorFeijao, valorMacarrao, valorOleo, valorSal, valorAcucar, valorCafe, valorFarinhadetrigo,
            valorPastadedente, valorBiscoitodesal, valorBolacherecheada, valorFarofatemperada;
        public Personalizado()
        {
            InitializeComponent();
        }

        private void Personalizado_Load(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();
        }





       

        private void button2_Click(object sender, EventArgs e)
        {
            // Zere as variáveis antes de calcular
            valorArroz = 0;
            valorFeijao = 0;
            valorMacarrao = 0;
            valorOleo = 0;
            valorSal = 0;
            valorAcucar = 0;
            valorCafe = 0;
            valorFarinhadetrigo = 0;
            valorPastadedente = 0;
            valorBiscoitodesal = 0;
            valorBolacherecheada = 0;
            valorFarofatemperada = 0;

            // Monta a mensagem dos itens adicionados
            StringBuilder mensagem = new StringBuilder();

            if (nmcArroz.Value > 0)
            {
                valorArroz = (int)nmcArroz.Value * arroz;
                mensagem.AppendLine($"{nmcArroz.Value} - Arroz");
                nmcArroz.Value = 0;

            }
            if (nmcFeijao.Value > 0)
            {
                valorFeijao = (int)nmcFeijao.Value * feijao;
                mensagem.AppendLine($"{nmcFeijao.Value} - Feijão");
                nmcFeijao.Value = 0;
            }
            if (nmcMacarrao.Value > 0)
            {
                valorMacarrao = (int)nmcMacarrao.Value * macarrao;
                mensagem.AppendLine($"{nmcMacarrao.Value} - Macarrão");
                nmcMacarrao.Value = 0;
            }
            if (nmcOleo.Value > 0)
            {
                valorOleo = (int)nmcOleo.Value * oleo;
                mensagem.AppendLine($"{nmcOleo.Value} - Óleo");
                nmcOleo.Value = 0;
            }
            if (nmcSal.Value > 0)
            {
                valorSal = (int)nmcSal.Value * sal;
                mensagem.AppendLine($"{nmcSal.Value} - Sal");
                nmcSal.Value = 0;
            }
            if (nmcAcucar.Value > 0)
            {
                valorAcucar = (int)nmcAcucar.Value * acucar;
                mensagem.AppendLine($"{nmcAcucar.Value} - Açúcar");
                nmcAcucar.Value = 0;
            }
            if (nmcCafe.Value > 0)
            {
                valorCafe = (int)nmcCafe.Value * cafe;
                mensagem.AppendLine($"{nmcCafe.Value} - Café");
                nmcCafe.Value = 0;
            }
            if (nmcFarinha.Value > 0)
            {
                valorFarinhadetrigo = (int)nmcFarinha.Value * farinhadetrigo;
                mensagem.AppendLine($"{nmcFarinha.Value} - Farinha de trigo");
                nmcFarinha.Value = 0;
            }
            if (nmcPasta.Value > 0)
            {
                valorPastadedente = (int)nmcPasta.Value * pastadedente;
                mensagem.AppendLine($"{nmcPasta.Value} - Pasta de dente");
                nmcPasta.Value = 0;
            }
            if (nmcBiscoitoSal.Value > 0)
            {
                valorBiscoitodesal = (int)nmcBiscoitoSal.Value * biscoitodesal;
                mensagem.AppendLine($"{nmcBiscoitoSal.Value} - Biscoito de sal");
                nmcBiscoitoSal.Value = 0;
            }
            if (nmcBolachaRecheada.Value > 0)
            {
                valorBolacherecheada = (int)nmcBolachaRecheada.Value * bolacherecheada;
                mensagem.AppendLine($"{nmcBolachaRecheada.Value} - Bolacha recheada");
                nmcBolachaRecheada.Value = 0;
            }
            if (nmcFarofa.Value > 0)
            {
                valorFarofatemperada = (int)nmcFarofa.Value * farofatemperada;
                mensagem.AppendLine($"{nmcFarofa.Value} - Farofa temperada");
                nmcFarofa.Value = 0;
            }

            // Exibe a mensagem se algum item foi adicionado
            if (mensagem.Length > 0)
                MessageBox.Show("Itens adicionados:\n" + mensagem.ToString(), "Adicionado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Calcula o total e atualiza o txtTotal1.Text
            double total = valorArroz + valorFeijao + valorMacarrao + valorOleo + valorSal + valorAcucar + valorCafe +
                           valorFarinhadetrigo + valorPastadedente + valorBiscoitodesal + valorBolacherecheada + valorFarofatemperada;

            if (txtTotal1.Text == "")
            {
                txtTotal1.Text = total.ToString("C");
            }
            else
            {
                string texto = txtTotal1.Text.Replace("R$", "").Replace(" ", "").Replace(".", "").Replace(",", ".");
                double valorAtual = 0;
                double.TryParse(texto, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valorAtual);

                total += valorAtual;
                txtTotal1.Text = total.ToString("C");
            }

            // Zere as variáveis dos itens para evitar soma acumulada
            valorArroz = 0;
            valorFeijao = 0;
            valorMacarrao = 0;
            valorOleo = 0;
            valorSal = 0;
            valorAcucar = 0;
            valorCafe = 0;
            valorFarinhadetrigo = 0;
            valorPastadedente = 0;
            valorBiscoitodesal = 0;
            valorBolacherecheada = 0;
            valorFarofatemperada = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void nmcOleo_ValueChanged(object sender, EventArgs e)
        {
            lblValorOleo.Text = ((int)nmcOleo.Value * oleo).ToString("C");

            if (nmcOleo.Value == 0)
            {
                lblValorOleo.Text = "R$ 8,00";
            }
        }

        private void lblValorArroz_Click(object sender, EventArgs e)
        {

        }

        private void lblValorFeijao_Click(object sender, EventArgs e)
        {

        }

        private void nmcFeijao_ValueChanged(object sender, EventArgs e)
        {
            lblValorFeijao.Text = ((int)nmcFeijao.Value * feijao).ToString("C");

            if (nmcFeijao.Value == 0)
            {
                lblValorFeijao.Text = "R$ 7,00";
            }
        }
        private void lblValorOleo_Click(object sender, EventArgs e)
        {

        }


        private void nmcFarinha_ValueChanged(object sender, EventArgs e)
        {
            lblValorFarinha.Text = ((int)nmcFarinha.Value * farinhadetrigo).ToString("C");

            if (nmcFarinha.Value == 0)
            {
                lblValorFarinha.Text = "R$ 8,00";
            }
        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            lblValorArroz.Text = ((int)nmcArroz.Value * arroz).ToString("C");

            if (nmcArroz.Value == 0)
            {
                lblValorArroz.Text = "R$ 15,00";
            }
        }

        private void nmcCafe_ValueChanged(object sender, EventArgs e)
        {
            lblValorCafe.Text = ((int)nmcCafe.Value * cafe).ToString("C");

            if (nmcCafe.Value == 0)
            {
                lblValorCafe.Text = "R$ 25,00";
            }

        }

        private void nmcAcucar_ValueChanged(object sender, EventArgs e)
        {
            lblValorAcucar.Text = ((int)nmcAcucar.Value * acucar).ToString("C");

            if (nmcAcucar.Value == 0)
            {
                lblValorAcucar.Text = "R$ 10,00";
            }
        }
        private void numericUpDown7_ValueChanged(object sender, EventArgs e)
        {
            lblValorSal.Text = ((int)nmcSal.Value * sal).ToString("C");

            if (nmcSal.Value == 0)
            {
                lblValorSal.Text = "R$ 3,00";
            }
        }

        private void nmcPasta_ValueChanged(object sender, EventArgs e)
        {
            lblValorPasta.Text = ((int)nmcPasta.Value * pastadedente).ToString("C");

            if (nmcPasta.Value == 0)
            {
                lblValorPasta.Text = "R$ 4,00";
            }
        }

        private void nmcAcucar_ValueChanged_1(object sender, EventArgs e)
        {
            lblValorAcucar.Text = ((int)nmcAcucar.Value * acucar).ToString("C");

            if (nmcAcucar.Value == 0)
            {
                lblValorAcucar.Text = "R$ 10,00";
            }
        }

        private void nmcMacarrao_ValueChanged(object sender, EventArgs e)
        {
            lblValorMacarrao.Text = ((int)nmcMacarrao.Value * macarrao).ToString("C");

            if (nmcMacarrao.Value == 0)
            {
                lblValorMacarrao.Text = "R$ 5,00";
            }
        }

        private void nmcBiscoitoSal_ValueChanged(object sender, EventArgs e)
        {
            lblValorBiscoito.Text = ((int)nmcBiscoitoSal.Value * biscoitodesal).ToString("C");

            if (nmcBiscoitoSal.Value == 0)
            {
                lblValorBiscoito.Text = "R$ 6,00";
            }
        }

        private void nmcFarofa_ValueChanged(object sender, EventArgs e)
        {
            lblValorFarofa.Text = ((int)nmcFarofa.Value * farofatemperada).ToString("C");

            if (nmcFarofa.Value == 0)
            {
                lblValorFarofa.Text = "R$ 4,00";
            }
        }
        private void numericUpDown12_ValueChanged(object sender, EventArgs e)
        {
            lblValorBolacha.Text = ((int)nmcBolachaRecheada.Value * bolacherecheada).ToString("C");

            if (nmcBolachaRecheada.Value == 0)
            {
                lblValorBolacha.Text = "R$ 5,00";
            }
        }

        public string TotalPersonalizado => txtTotal1.Text;
    }
}

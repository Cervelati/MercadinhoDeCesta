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

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown7_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown12_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double total;
            if (nmcArroz.Value > 0)
            {
                valor = (int)nmcArroz.Value;
                valorArroz = valor * arroz;
                nmcArroz.Value = 0;
                valor = 0;
            }
            if (nmcFeijao.Value > 0)
            {
                valor = (int)nmcFeijao.Value;
                valorFeijao = valor * feijao;
                nmcFeijao.Value = 0;
                valor = 0;
            }
            if (nmcMacarrao.Value > 0)
            {
                valor = (int)nmcMacarrao.Value;
                valorMacarrao = valor * macarrao;
                nmcMacarrao.Value = 0;
                valor = 0;
            }
            if (nmcOleo.Value > 0)
            {
                valor = (int)nmcOleo.Value;
                valorOleo = valor * oleo;
                nmcOleo.Value = 0;
                valor = 0;
            }
            if (nmcSal.Value > 0)
            {
                valor = (int)nmcSal.Value;
                valorSal = valor * sal;
                nmcSal.Value = 0;
                valor = 0;
            }
            if (nmcAcucar.Value > 0)
            {
                valor = (int)nmcAcucar.Value;
                valorAcucar = valor * acucar;
                nmcAcucar.Value = 0;
                valor = 0;
            }
            if (nmcCafe.Value > 0)
            {
                valor = (int)nmcCafe.Value;
                valorCafe = valor * cafe;
                nmcCafe.Value = 0;
                valor = 0;
            }
            if (nmcFarinha.Value > 0)
            {
                valor = (int)nmcFarinha.Value;
                valorFarinhadetrigo = valor * farinhadetrigo;
                nmcFarinha.Value = 0;
                valor = 0;
            }
            if (nmcPasta.Value > 0)
            {
                valor = (int)nmcPasta.Value;
                valorPastadedente = valor * pastadedente;
                nmcPasta.Value = 0;
                valor = 0;
            }
            if (nmcBiscoitoSal.Value > 0)
            {
                valor = (int)nmcBiscoitoSal.Value;
                valorBiscoitodesal = valor * biscoitodesal;
                nmcBiscoitoSal.Value = 0;
                valor = 0;
            }
            if (nmcBolachaRecheada.Value > 0)
            {
                valor = (int)nmcBolachaRecheada.Value;
                valorBolacherecheada = valor * bolacherecheada;
                nmcBolachaRecheada.Value = 0;
                valor = 0;
            }
            if (nmcFarofa.Value > 0)
            {
                valor = (int)nmcFarofa.Value;
                valorFarofatemperada = valor * farofatemperada;
                nmcFarofa.Value = 0;
                valor = 0;
            }
            if (txtTotal1.Text == "")
            {
                total = valorArroz + valorFeijao + valorMacarrao + valorOleo + valorSal + valorAcucar + valorCafe +
                    valorFarinhadetrigo + valorPastadedente + valorBiscoitodesal + valorBolacherecheada + valorFarofatemperada;
                txtTotal1.Text = total.ToString("C");

            }
            else
            {
                string texto = txtTotal1.Text.Replace("R$", "").Replace(" ", "").Replace(".", "").Replace(",", ".");
                double valorAtual = 0;
                double.TryParse(texto, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valorAtual);

                total = valorArroz + valorFeijao + valorMacarrao + valorOleo + valorSal + valorAcucar + valorCafe +
                    valorFarinhadetrigo + valorPastadedente + valorBiscoitodesal + valorBolacherecheada + valorFarofatemperada
                + valorAtual;
                txtTotal1.Text = total.ToString("C");
            }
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

        public string TotalPersonalizado => txtTotal1.Text;
    }
}

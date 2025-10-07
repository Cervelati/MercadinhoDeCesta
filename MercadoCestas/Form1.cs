namespace MercadoCestas
{
    public partial class Form1 : Form
    {


        double valorCesta1;
        double valorCesta2;
        double valorCesta3;
        double valorCesta4;
        int valor;
        double valor2;


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double total;
            if (nmcCesta1.Value > 0)
            {
                valor = (int)nmcCesta1.Value;
                valorCesta1 = valor * 95;
                nmcCesta1.Value = 0;
                valor = 0;

            }

            if (nmcCesta2.Value > 0)
            {
                valor = (int)nmcCesta2.Value;
                valorCesta2 = valor * 105;
                nmcCesta2.Value = 0;
                valor = 0;

            }

            if (nmcCesta3.Value > 0)
            {
                valor = (int)nmcCesta3.Value;
                valorCesta3 = valor * 182;
                nmcCesta3.Value = 0;
                valor = 0;

            }
            if (numericUpDown4.Value > 0)
            {
                string texto = lblCestaPersonalizada.Text.Replace("R$", "").Replace(" ", "").Replace(".", "").Replace(",", ".");
                valor2 = 0;
                double.TryParse(texto, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valor2);

                valor = (int)numericUpDown4.Value;
                valorCesta4 = valor * valor2;
                numericUpDown4.Value = 0;
                valor = 0;
            }
            /*total = valorCesta1 + valorCesta2 + valorCesta3;
            txtTotal.Text = total.ToString("C");*/

            if (txtTotal.Text == "")
            {
                total = valorCesta1 + valorCesta2 + valorCesta3 + valorCesta4;
                txtTotal.Text = total.ToString("C");
            }
            else // ou else if (txtTotal.Text != "") , else if é para colocar uma condição
            {
                string texto = txtTotal.Text.Replace("R$", "").Replace(" ", "").Replace(".", "").Replace(",", ".");
                double valorAtual = 0;
                double.TryParse(texto, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valorAtual);

                total = valorCesta1 + valorCesta2 + valorCesta3 + valorCesta4 + valorAtual;
                txtTotal.Text = total.ToString("C");
                valorAtual = 0;
            }
            valorCesta1 = 0;
            valorCesta2 = 0;
            valorCesta3 = 0;
            valorCesta4 = 0;

        }

        private void nmcCesta2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPersonalizar_Click(object sender, EventArgs e)
        {
            this.Hide();
            var personalizado = new Personalizado();
            personalizado.ShowDialog();
            lblCestaPersonalizada.Text = personalizado.TotalPersonalizado;
            this.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void nmcCesta1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDown4.Value > 0)
            {

            }
        }

        private void lblCestaPersonalizada_Click(object sender, EventArgs e)
        {

        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "" || txtTotal.Text == "R$ 0,00")
            {
                MessageBox.Show("Escolha pelo menos uma cesta e adicione para ir ao checkout",
                                "Informação",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            else
            {
                this.Hide();
                
                var checkout = new Checkout();
                checkout.lblValorTotal.Text = txtTotal.Text; // envia o valor
                checkout.ShowDialog();
                txtTotal.Text = "";
                this.Show();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que deseja limpar o carrinho?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {


                nmcCesta1.Value = 0;
                nmcCesta2.Value = 0;
                nmcCesta3.Value = 0;
                numericUpDown4.Value = 0;
                txtTotal.Text = "";
                lblCestaPersonalizada.Text = "";
            }
           
            
        }
    }
}

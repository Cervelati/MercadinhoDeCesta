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
    public partial class Cartao : Form
    {
        public Cartao()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        public Cartao(string valorPagamento)
        {
            InitializeComponent();
            lblPagamento.Text = valorPagamento;
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtNumero.Text) ||
                string.IsNullOrWhiteSpace(txtValidade.Text) ||
                string.IsNullOrWhiteSpace(txtCVV.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.",
                                "Atenção",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
                this.Close();
            MessageBox.Show("Pagamento realizado com sucesso!",
                            "Informação",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}

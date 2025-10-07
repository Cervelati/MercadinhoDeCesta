namespace MercadoCestas
{
    partial class Cartao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNome = new Label();
            lblNumero = new Label();
            lblValidade = new Label();
            lblCVV = new Label();
            txtNome = new TextBox();
            txtNumero = new TextBox();
            txtValidade = new TextBox();
            txtCVV = new TextBox();
            btnPagar = new Button();
            lblPagamento = new Label();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.BackColor = SystemColors.ActiveCaption;
            lblNome.BorderStyle = BorderStyle.FixedSingle;
            lblNome.Location = new Point(11, 23);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(153, 24);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            lblNome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNumero
            // 
            lblNumero.BackColor = SystemColors.ActiveCaption;
            lblNumero.BorderStyle = BorderStyle.FixedSingle;
            lblNumero.Location = new Point(11, 47);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(153, 24);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número do cartão:";
            lblNumero.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValidade
            // 
            lblValidade.BackColor = SystemColors.ActiveCaption;
            lblValidade.BorderStyle = BorderStyle.FixedSingle;
            lblValidade.Location = new Point(11, 71);
            lblValidade.Name = "lblValidade";
            lblValidade.Size = new Size(153, 24);
            lblValidade.TabIndex = 2;
            lblValidade.Text = "Data de Validade:";
            lblValidade.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCVV
            // 
            lblCVV.BackColor = SystemColors.ActiveCaption;
            lblCVV.BorderStyle = BorderStyle.FixedSingle;
            lblCVV.Location = new Point(11, 95);
            lblCVV.Name = "lblCVV";
            lblCVV.Size = new Size(153, 24);
            lblCVV.TabIndex = 3;
            lblCVV.Text = "CVV:";
            lblCVV.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(169, 24);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(367, 23);
            txtNome.TabIndex = 4;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(169, 48);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(367, 23);
            txtNumero.TabIndex = 5;
            // 
            // txtValidade
            // 
            txtValidade.Location = new Point(169, 72);
            txtValidade.Name = "txtValidade";
            txtValidade.Size = new Size(367, 23);
            txtValidade.TabIndex = 6;
            // 
            // txtCVV
            // 
            txtCVV.Location = new Point(169, 96);
            txtCVV.Name = "txtCVV";
            txtCVV.Size = new Size(367, 23);
            txtCVV.TabIndex = 7;
            txtCVV.TextChanged += textBox4_TextChanged;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = Color.DarkGreen;
            btnPagar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPagar.ForeColor = SystemColors.ButtonHighlight;
            btnPagar.Location = new Point(139, 213);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(258, 112);
            btnPagar.TabIndex = 8;
            btnPagar.Text = "PAGAR";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // lblPagamento
            // 
            lblPagamento.BackColor = Color.Cornsilk;
            lblPagamento.BorderStyle = BorderStyle.FixedSingle;
            lblPagamento.Location = new Point(142, 134);
            lblPagamento.Name = "lblPagamento";
            lblPagamento.Size = new Size(253, 74);
            lblPagamento.TabIndex = 9;
            lblPagamento.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Cartao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(606, 472);
            Controls.Add(lblPagamento);
            Controls.Add(btnPagar);
            Controls.Add(txtCVV);
            Controls.Add(txtValidade);
            Controls.Add(txtNumero);
            Controls.Add(txtNome);
            Controls.Add(lblCVV);
            Controls.Add(lblValidade);
            Controls.Add(lblNumero);
            Controls.Add(lblNome);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Cartao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mercado de Cestas 2025";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblNumero;
        private Label lblValidade;
        private Label lblCVV;
        private TextBox txtNome;
        private TextBox txtNumero;
        private TextBox txtValidade;
        private TextBox txtCVV;
        private Button btnPagar;
        private Label lblPagamento;
    }
}
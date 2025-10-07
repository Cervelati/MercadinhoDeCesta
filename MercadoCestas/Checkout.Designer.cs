namespace MercadoCestas
{
    partial class Checkout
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
            lblTotall = new Label();
            lblValorTotal = new Label();
            label2 = new Label();
            btnCredito = new Button();
            btnDebito = new Button();
            SuspendLayout();
            // 
            // lblTotall
            // 
            lblTotall.BackColor = SystemColors.ControlLightLight;
            lblTotall.BorderStyle = BorderStyle.FixedSingle;
            lblTotall.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotall.Location = new Point(34, 126);
            lblTotall.Name = "lblTotall";
            lblTotall.Size = new Size(196, 73);
            lblTotall.TabIndex = 0;
            lblTotall.Text = "Valor total:";
            lblTotall.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorTotal
            // 
            lblValorTotal.BackColor = SystemColors.Window;
            lblValorTotal.BorderStyle = BorderStyle.FixedSingle;
            lblValorTotal.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorTotal.Location = new Point(236, 126);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(359, 73);
            lblValorTotal.TabIndex = 1;
            lblValorTotal.TextAlign = ContentAlignment.MiddleCenter;
            lblValorTotal.Click += lblValorTotal_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.MediumSeaGreen;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Cascadia Code", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(607, 88);
            label2.TabIndex = 2;
            label2.Text = "Carrinho:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCredito
            // 
            btnCredito.BackColor = Color.DodgerBlue;
            btnCredito.Font = new Font("Cascadia Code", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCredito.ForeColor = SystemColors.ControlLightLight;
            btnCredito.Location = new Point(34, 212);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(197, 76);
            btnCredito.TabIndex = 3;
            btnCredito.Text = "Cartão de Crédito";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.BackColor = Color.DodgerBlue;
            btnDebito.Font = new Font("Cascadia Code", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDebito.ForeColor = SystemColors.ControlLightLight;
            btnDebito.Location = new Point(328, 212);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(197, 76);
            btnDebito.TabIndex = 4;
            btnDebito.Text = "Cartão de Débito";
            btnDebito.UseVisualStyleBackColor = false;
            btnDebito.Click += btnDebito_Click;
            // 
            // Checkout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(607, 478);
            Controls.Add(btnDebito);
            Controls.Add(btnCredito);
            Controls.Add(label2);
            Controls.Add(lblValorTotal);
            Controls.Add(lblTotall);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Checkout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Checkout";
            Load += Checkout_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label lblTotall;
        public Label lblValorTotal;
        private Label label2;
        private Button btnCredito;
        private Button btnDebito;
    }
}
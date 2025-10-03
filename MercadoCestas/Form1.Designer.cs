namespace MercadoCestas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            nmcCesta1 = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            lblPersonalizada = new Label();
            nmcCesta2 = new NumericUpDown();
            nmcCesta3 = new NumericUpDown();
            numericUpDown4 = new NumericUpDown();
            btnAdicionar = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtTotal = new TextBox();
            btnPersonalizar = new Button();
            lblCesta1 = new Label();
            lblCestaPersonalizada = new Label();
            lblCesta2 = new Label();
            lblCesta3 = new Label();
            btnCheckout = new Button();
            lblRodaPe = new Label();
            button1 = new Button();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)nmcCesta1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmcCesta2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmcCesta3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(11, 136);
            label1.Name = "label1";
            label1.Size = new Size(194, 218);
            label1.TabIndex = 0;
            label1.Text = "Qtde     Nome:\r\n\r\n2-        Arroz\r\n2-        Feijão\r\n2-        Oléo de Soja\r\n2-        Farinha de trigo\r\n1-        Açúcar\r\n1-        Sal\r\n1-        Macarrão\r\n\r\n\r\n\r\n\r\n\r\n";
            // 
            // nmcCesta1
            // 
            nmcCesta1.Location = new Point(11, 418);
            nmcCesta1.Margin = new Padding(3, 2, 3, 2);
            nmcCesta1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nmcCesta1.Name = "nmcCesta1";
            nmcCesta1.Size = new Size(194, 23);
            nmcCesta1.TabIndex = 1;
            nmcCesta1.ValueChanged += nmcCesta1_ValueChanged;
            // 
            // label2
            // 
            label2.BackColor = Color.Black;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(220, 136);
            label2.Name = "label2";
            label2.Size = new Size(194, 218);
            label2.TabIndex = 2;
            label2.Text = resources.GetString("label2.Text");
            // 
            // label3
            // 
            label3.BackColor = Color.Black;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(429, 136);
            label3.Name = "label3";
            label3.Size = new Size(194, 218);
            label3.TabIndex = 3;
            label3.Text = resources.GetString("label3.Text");
            // 
            // lblPersonalizada
            // 
            lblPersonalizada.BackColor = Color.Black;
            lblPersonalizada.BorderStyle = BorderStyle.FixedSingle;
            lblPersonalizada.ForeColor = SystemColors.ControlLightLight;
            lblPersonalizada.Location = new Point(640, 136);
            lblPersonalizada.Name = "lblPersonalizada";
            lblPersonalizada.Size = new Size(194, 139);
            lblPersonalizada.TabIndex = 4;
            lblPersonalizada.Text = "Personalizada";
            // 
            // nmcCesta2
            // 
            nmcCesta2.Location = new Point(220, 418);
            nmcCesta2.Margin = new Padding(3, 2, 3, 2);
            nmcCesta2.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nmcCesta2.Name = "nmcCesta2";
            nmcCesta2.Size = new Size(194, 23);
            nmcCesta2.TabIndex = 5;
            nmcCesta2.ValueChanged += nmcCesta2_ValueChanged;
            // 
            // nmcCesta3
            // 
            nmcCesta3.Location = new Point(429, 418);
            nmcCesta3.Margin = new Padding(3, 2, 3, 2);
            nmcCesta3.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nmcCesta3.Name = "nmcCesta3";
            nmcCesta3.Size = new Size(194, 23);
            nmcCesta3.TabIndex = 6;
            // 
            // numericUpDown4
            // 
            numericUpDown4.Location = new Point(640, 418);
            numericUpDown4.Margin = new Padding(3, 2, 3, 2);
            numericUpDown4.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(194, 23);
            numericUpDown4.TabIndex = 7;
            numericUpDown4.ValueChanged += numericUpDown4_ValueChanged;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.Navy;
            btnAdicionar.FlatAppearance.MouseDownBackColor = Color.Green;
            btnAdicionar.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 255, 128);
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Cascadia Code", 15F, FontStyle.Bold);
            btnAdicionar.ForeColor = SystemColors.ButtonHighlight;
            btnAdicionar.Location = new Point(840, 358);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(176, 58);
            btnAdicionar.TabIndex = 8;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += button1_Click;
            // 
            // label5
            // 
            label5.BackColor = Color.Navy;
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Cascadia Code SemiBold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(1028, 73);
            label5.TabIndex = 10;
            label5.Text = "Escolha sua cesta e quantidade";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = SystemColors.ControlLightLight;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(11, 366);
            label6.Name = "label6";
            label6.Size = new Size(194, 40);
            label6.TabIndex = 11;
            label6.Text = "R$  95,00";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.BackColor = SystemColors.ControlLightLight;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(220, 366);
            label7.Name = "label7";
            label7.Size = new Size(194, 40);
            label7.TabIndex = 12;
            label7.Text = "R$  105,00";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.BackColor = SystemColors.ControlLightLight;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(429, 366);
            label8.Name = "label8";
            label8.Size = new Size(194, 40);
            label8.TabIndex = 13;
            label8.Text = "R$  182,00";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(840, 418);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(176, 23);
            txtTotal.TabIndex = 14;
            txtTotal.TextChanged += txtTotal_TextChanged;
            // 
            // btnPersonalizar
            // 
            btnPersonalizar.BackColor = SystemColors.ControlLightLight;
            btnPersonalizar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPersonalizar.Location = new Point(640, 366);
            btnPersonalizar.Name = "btnPersonalizar";
            btnPersonalizar.Size = new Size(194, 40);
            btnPersonalizar.TabIndex = 15;
            btnPersonalizar.Text = "Personalizar";
            btnPersonalizar.UseVisualStyleBackColor = false;
            btnPersonalizar.Click += btnPersonalizar_Click;
            // 
            // lblCesta1
            // 
            lblCesta1.BackColor = Color.LightSeaGreen;
            lblCesta1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCesta1.ForeColor = SystemColors.ControlLightLight;
            lblCesta1.Location = new Point(11, 89);
            lblCesta1.Name = "lblCesta1";
            lblCesta1.Size = new Size(194, 41);
            lblCesta1.TabIndex = 16;
            lblCesta1.Text = "Cesta Bronze";
            lblCesta1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCestaPersonalizada
            // 
            lblCestaPersonalizada.BackColor = SystemColors.ControlLightLight;
            lblCestaPersonalizada.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCestaPersonalizada.Location = new Point(640, 299);
            lblCestaPersonalizada.Name = "lblCestaPersonalizada";
            lblCestaPersonalizada.Size = new Size(194, 40);
            lblCestaPersonalizada.TabIndex = 17;
            lblCestaPersonalizada.Text = "--";
            lblCestaPersonalizada.TextAlign = ContentAlignment.MiddleCenter;
            lblCestaPersonalizada.Click += lblCestaPersonalizada_Click;
            // 
            // lblCesta2
            // 
            lblCesta2.BackColor = Color.LightSeaGreen;
            lblCesta2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCesta2.ForeColor = SystemColors.ControlLightLight;
            lblCesta2.Location = new Point(220, 89);
            lblCesta2.Name = "lblCesta2";
            lblCesta2.Size = new Size(194, 41);
            lblCesta2.TabIndex = 18;
            lblCesta2.Text = "Cesta Prata";
            lblCesta2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCesta3
            // 
            lblCesta3.BackColor = Color.LightSeaGreen;
            lblCesta3.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCesta3.ForeColor = SystemColors.ControlLightLight;
            lblCesta3.Location = new Point(429, 89);
            lblCesta3.Name = "lblCesta3";
            lblCesta3.Size = new Size(194, 41);
            lblCesta3.TabIndex = 19;
            lblCesta3.Text = "Cesta Ouro";
            lblCesta3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.Navy;
            btnCheckout.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 64, 0);
            btnCheckout.FlatAppearance.MouseOverBackColor = Color.Lime;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckout.ForeColor = SystemColors.ControlLightLight;
            btnCheckout.Location = new Point(840, 138);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(176, 83);
            btnCheckout.TabIndex = 20;
            btnCheckout.Text = "Ir para pagamento";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // lblRodaPe
            // 
            lblRodaPe.BackColor = Color.Navy;
            lblRodaPe.Dock = DockStyle.Bottom;
            lblRodaPe.Font = new Font("Cascadia Code", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRodaPe.ForeColor = SystemColors.ControlLightLight;
            lblRodaPe.Location = new Point(0, 467);
            lblRodaPe.Name = "lblRodaPe";
            lblRodaPe.Size = new Size(1028, 24);
            lblRodaPe.TabIndex = 21;
            lblRodaPe.Text = "Powered by Luiz";
            lblRodaPe.TextAlign = ContentAlignment.MiddleRight;
            // 
            // button1
            // 
            button1.BackColor = Color.Navy;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 64, 0);
            button1.FlatAppearance.MouseOverBackColor = Color.Lime;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(840, 227);
            button1.Name = "button1";
            button1.Size = new Size(176, 83);
            button1.TabIndex = 22;
            button1.Text = "LIMPAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // label4
            // 
            label4.BackColor = Color.LightSeaGreen;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(640, 89);
            label4.Name = "label4";
            label4.Size = new Size(194, 41);
            label4.TabIndex = 23;
            label4.Text = "C. Personalizada";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1028, 491);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(lblRodaPe);
            Controls.Add(btnCheckout);
            Controls.Add(lblCesta3);
            Controls.Add(lblCesta2);
            Controls.Add(lblCestaPersonalizada);
            Controls.Add(lblCesta1);
            Controls.Add(btnPersonalizar);
            Controls.Add(txtTotal);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnAdicionar);
            Controls.Add(numericUpDown4);
            Controls.Add(nmcCesta3);
            Controls.Add(nmcCesta2);
            Controls.Add(lblPersonalizada);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nmcCesta1);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mercado de Cestas 2025";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nmcCesta1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmcCesta2).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmcCesta3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown nmcCesta1;
        private Label label2;
        private Label label3;
        private Label lblPersonalizada;
        private NumericUpDown nmcCesta2;
        private NumericUpDown nmcCesta3;
        private NumericUpDown numericUpDown4;
        private Button btnAdicionar;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtTotal;
        private Button btnPersonalizar;
        private Label lblCesta1;
        private Label lblCestaPersonalizada;
        private Label lblCesta2;
        private Label lblCesta3;
        private Button btnCheckout;
        private Label lblRodaPe;
        private Button button1;
        private Label label4;
    }
}

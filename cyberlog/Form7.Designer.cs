namespace cyberlog
{
    partial class Form7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form7));
            panel1 = new Panel();
            txtMotorista = new TextBox();
            txtOrigem = new TextBox();
            txtCarga = new TextBox();
            txtDestino = new TextBox();
            txtDestinoFinal = new TextBox();
            label8 = new Label();
            mskPlaca = new MaskedTextBox();
            label7 = new Label();
            label6 = new Label();
            txtVeiculo = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(txtMotorista);
            panel1.Controls.Add(txtOrigem);
            panel1.Controls.Add(txtCarga);
            panel1.Controls.Add(txtDestino);
            panel1.Controls.Add(txtDestinoFinal);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(mskPlaca);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtVeiculo);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(24, 108);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 399);
            panel1.TabIndex = 19;
            // 
            // txtMotorista
            // 
            txtMotorista.BackColor = Color.DarkGray;
            txtMotorista.Location = new Point(119, 339);
            txtMotorista.Name = "txtMotorista";
            txtMotorista.Size = new Size(138, 23);
            txtMotorista.TabIndex = 18;
            // 
            // txtOrigem
            // 
            txtOrigem.BackColor = Color.DarkGray;
            txtOrigem.Location = new Point(119, 164);
            txtOrigem.Name = "txtOrigem";
            txtOrigem.Size = new Size(138, 23);
            txtOrigem.TabIndex = 17;
            // 
            // txtCarga
            // 
            txtCarga.BackColor = Color.DarkGray;
            txtCarga.Location = new Point(119, 115);
            txtCarga.Name = "txtCarga";
            txtCarga.Size = new Size(138, 23);
            txtCarga.TabIndex = 16;
            // 
            // txtDestino
            // 
            txtDestino.BackColor = Color.DarkGray;
            txtDestino.Location = new Point(119, 59);
            txtDestino.Name = "txtDestino";
            txtDestino.Size = new Size(138, 23);
            txtDestino.TabIndex = 15;
            // 
            // txtDestinoFinal
            // 
            txtDestinoFinal.BackColor = Color.DarkGray;
            txtDestinoFinal.Location = new Point(119, 223);
            txtDestinoFinal.Name = "txtDestinoFinal";
            txtDestinoFinal.Size = new Size(138, 23);
            txtDestinoFinal.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(5, 344);
            label8.Name = "label8";
            label8.Size = new Size(92, 18);
            label8.TabIndex = 14;
            label8.Text = "Motorista:";
            // 
            // mskPlaca
            // 
            mskPlaca.BackColor = Color.DarkGray;
            mskPlaca.Location = new Point(119, 279);
            mskPlaca.Mask = "000-000";
            mskPlaca.Name = "mskPlaca";
            mskPlaca.Size = new Size(138, 23);
            mskPlaca.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(5, 284);
            label7.Name = "label7";
            label7.Size = new Size(57, 18);
            label7.TabIndex = 13;
            label7.Text = "Placa:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 228);
            label6.Name = "label6";
            label6.Size = new Size(115, 18);
            label6.TabIndex = 11;
            label6.Text = "Destino final:";
            // 
            // txtVeiculo
            // 
            txtVeiculo.BackColor = Color.DarkGray;
            txtVeiculo.Location = new Point(119, 11);
            txtVeiculo.Name = "txtVeiculo";
            txtVeiculo.Size = new Size(138, 23);
            txtVeiculo.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(5, 164);
            label5.Name = "label5";
            label5.Size = new Size(98, 36);
            label5.TabIndex = 9;
            label5.Text = "Origem da \r\nentrega:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(5, 115);
            label4.Name = "label4";
            label4.Size = new Size(62, 18);
            label4.TabIndex = 7;
            label4.Text = "Carga:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 64);
            label3.Name = "label3";
            label3.Size = new Size(76, 18);
            label3.TabIndex = 5;
            label3.Text = "Destino:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(5, 16);
            label2.Name = "label2";
            label2.Size = new Size(72, 18);
            label2.TabIndex = 3;
            label2.Text = "Veículo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Cursor = Cursors.No;
            label1.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 27);
            label1.Name = "label1";
            label1.Size = new Size(211, 29);
            label1.TabIndex = 20;
            label1.Text = "Cadastro de Veículo:";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDarkDark;
            button1.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(336, 114);
            button1.Name = "button1";
            button1.Size = new Size(129, 28);
            button1.TabIndex = 21;
            button1.Text = "Cadastrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlDarkDark;
            button2.Font = new Font("Verdana", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(366, 488);
            button2.Name = "button2";
            button2.Size = new Size(161, 30);
            button2.TabIndex = 22;
            button2.Text = "Voltar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-8, 311);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(912, 392);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(884, 561);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Name = "Form7";
            Text = "Form7";
            Load += Form7_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtCarga;
        private TextBox txtDestino;
        private TextBox txtDestinoFinal;
        private Label label8;
        private Label label7;
        private Label label6;
        private TextBox txtVeiculo;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private MaskedTextBox mskPlaca;
        private TextBox txtMotorista;
        private TextBox txtOrigem;
        private Label label1;
        private Button button1;
        private Button button2;
        private PictureBox pictureBox2;
    }
}
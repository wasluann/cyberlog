namespace cyberlog
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            label2 = new Label();
            txtNome = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtEmail = new TextBox();
            panel1 = new Panel();
            mskCNH = new MaskedTextBox();
            mskTelefone = new MaskedTextBox();
            mskCEP = new MaskedTextBox();
            mskData = new MaskedTextBox();
            mskCPF = new MaskedTextBox();
            pictureBox1 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(364, 473);
            button1.Name = "button1";
            button1.Size = new Size(157, 28);
            button1.TabIndex = 9;
            button1.Text = "Voltar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Cursor = Cursors.No;
            label1.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(232, 29);
            label1.TabIndex = 1;
            label1.Text = "Cadastro do motorista ";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(298, 100);
            button2.Name = "button2";
            button2.Size = new Size(135, 26);
            button2.TabIndex = 8;
            button2.Text = "Cadastrar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(5, 16);
            label2.Name = "label2";
            label2.Size = new Size(62, 18);
            label2.TabIndex = 3;
            label2.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.BackColor = Color.DarkGray;
            txtNome.Location = new Point(119, 11);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(138, 23);
            txtNome.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 64);
            label3.Name = "label3";
            label3.Size = new Size(45, 18);
            label3.TabIndex = 5;
            label3.Text = "CPF:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(5, 115);
            label4.Name = "label4";
            label4.Size = new Size(85, 18);
            label4.TabIndex = 7;
            label4.Text = "Telefone:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(5, 164);
            label5.Name = "label5";
            label5.Size = new Size(50, 18);
            label5.TabIndex = 9;
            label5.Text = "CNH:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(5, 211);
            label6.Name = "label6";
            label6.Size = new Size(45, 18);
            label6.TabIndex = 11;
            label6.Text = "CEP:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(5, 254);
            label7.Name = "label7";
            label7.Size = new Size(58, 18);
            label7.TabIndex = 13;
            label7.Text = "Email:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(5, 298);
            label8.Name = "label8";
            label8.Size = new Size(111, 36);
            label8.TabIndex = 14;
            label8.Text = "Ano de\r\nNascimento:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.DarkGray;
            txtEmail.Location = new Point(119, 254);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(138, 23);
            txtEmail.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(mskCNH);
            panel1.Controls.Add(mskTelefone);
            panel1.Controls.Add(mskCEP);
            panel1.Controls.Add(mskData);
            panel1.Controls.Add(mskCPF);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(14, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 364);
            panel1.TabIndex = 18;
            panel1.Paint += panel1_Paint;
            // 
            // mskCNH
            // 
            mskCNH.BackColor = Color.DarkGray;
            mskCNH.Location = new Point(119, 159);
            mskCNH.Mask = "00000000000";
            mskCNH.Name = "mskCNH";
            mskCNH.Size = new Size(138, 23);
            mskCNH.TabIndex = 4;
            // 
            // mskTelefone
            // 
            mskTelefone.BackColor = Color.DarkGray;
            mskTelefone.Location = new Point(119, 115);
            mskTelefone.Mask = "(00) 00000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(138, 23);
            mskTelefone.TabIndex = 3;
            // 
            // mskCEP
            // 
            mskCEP.BackColor = Color.DarkGray;
            mskCEP.Location = new Point(119, 206);
            mskCEP.Mask = "00000-000";
            mskCEP.Name = "mskCEP";
            mskCEP.Size = new Size(138, 23);
            mskCEP.TabIndex = 5;
            // 
            // mskData
            // 
            mskData.BackColor = Color.DarkGray;
            mskData.Location = new Point(119, 298);
            mskData.Mask = "00/00/0000";
            mskData.Name = "mskData";
            mskData.Size = new Size(138, 23);
            mskData.TabIndex = 7;
            // 
            // mskCPF
            // 
            mskCPF.BackColor = Color.DarkGray;
            mskCPF.Location = new Point(119, 59);
            mskCPF.Mask = "000.000.000-00";
            mskCPF.Name = "mskCPF";
            mskCPF.Size = new Size(138, 23);
            mskCPF.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(700, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(185, 92);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-22, 316);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(962, 404);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 22;
            pictureBox3.TabStop = false;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox3);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Button button2;
        private Label label2;
        private TextBox txtNome;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtEmail;
        private Panel panel1;
        private PictureBox pictureBox1;
        private MaskedTextBox mskCPF;
        private MaskedTextBox mskCNH;
        private MaskedTextBox mskTelefone;
        private MaskedTextBox mskCEP;
        private MaskedTextBox mskData;
        private PictureBox pictureBox3;
    }
}
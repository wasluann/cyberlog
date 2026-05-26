using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cyberlog
{
    public partial class Form2 : Form
    {
        public static string usuarioLogado;
        bool executando = false;


        public string nomeUsuario;
        public string senhaUsuario;
        public Form2()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.nomeUsuario = nomeUsuario;
            f3.senhaUsuario = senhaUsuario;
            f3.Owner = this;
            f3.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = nomeUsuario;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Form4 f4 = new Form4();
            f4.nomeUsuario = nomeUsuario;
            f4.senhaUsuario = senhaUsuario;
            f4.Owner = this;
            f4.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Form5 f5 = new Form5();
            f5.nomeUsuario = nomeUsuario;
            f5.senhaUsuario = senhaUsuario;
            f5.Owner = this;
            f5.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (executando) return;

            executando = true;

            // Pede a senha uma única vez antes de abrir a tela
            string senhaDigitada = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite sua senha:",
                "Verificação"
            );

            if (senhaDigitada != senhaUsuario)
            {
                MessageBox.Show("Senha incorreta!");
                executando = false;
                return;
            }

            // Senha correta, avança para o Form6
            Form6 f6 = new Form6();
            f6.nomeUsuario = nomeUsuario;
            f6.senhaUsuario = senhaUsuario;

            this.Hide();
            f6.Show();

            executando = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form7 f7 = new Form7();
            f7.nomeUsuario = nomeUsuario;
            f7.senhaUsuario = senhaUsuario;
            f7.Owner = this;
            f7.Show();
            this.Hide();
        }

        private void lblUsuario_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.nomeUsuario = nomeUsuario;
            f8.senhaUsuario = senhaUsuario;
            f8.Owner = this;
            f8.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form9 f9 = new Form9();
            f9.nomeUsuario = nomeUsuario;
            f9.senhaUsuario = senhaUsuario;
            f9.Owner = this;
            f9.Show();
            this.Hide();
        }
    }
}

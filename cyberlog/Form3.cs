using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace cyberlog
{
    public partial class  Form3 : Form
    {
        public string nomeUsuario;
        public static string usuarioLogado;
        public string senhaUsuario;

        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.nomeUsuario = nomeUsuario;
            f2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            // se TODOS estiverem vazios

            if (txtNome.Text == "" &&
                mskCPF.Text == "" &&
                mskTelefone.Text == "" &&
                mskCNH.Text == "" &&
                mskCEP.Text == "" &&
                txtEmail.Text == "" &&
                mskData.Text == "")
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha todos os campos para cadastrar o motorista!", "ERRO");

                return;
            }

            // verificar campo por campo

            if (txtNome.Text == "")
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo Nome!", "ERRO");

                return;
            }

            if (!mskCPF.MaskCompleted)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo CPF!", "ERRO");

                return;
            }

            if (!mskTelefone.MaskCompleted)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo Telefone!", "ERRO");

                return;
            }

            if (!mskCNH.MaskCompleted)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo CNH!", "ERRO");

                return;
            }

            if (!mskCEP.MaskCompleted)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo CEP!", "ERRO");

                return;
            }

            if (txtEmail.Text == "")
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo Email!", "ERRO");

                return;
            }

            if (!mskData.MaskCompleted)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Preencha o campo Data de Nascimento!", "ERRO");

                return;
            }

            // verificar idade

            DateTime dataNascimento = Convert.ToDateTime(mskData.Text);

            int idade = DateTime.Now.Year - dataNascimento.Year;

            if (DateTime.Now.DayOfYear < dataNascimento.DayOfYear)
            {
                idade--;
            }

            if (idade < 18)
            {
                Console.Beep(300, 400);

                MessageBox.Show("Você não pode cadastrar pois o motorista é menor de idade!", "ERRO");

                return;
            }

            // salvar cadastro

            StreamWriter writer = new StreamWriter("motoristas.txt", true);

            writer.WriteLine("Nome: " + txtNome.Text);
            writer.WriteLine("CPF: " + mskCPF.Text);
            writer.WriteLine("Telefone: " + mskTelefone.Text);
            writer.WriteLine("CNH: " + mskCNH.Text);
            writer.WriteLine("CEP: " + mskCEP.Text);
            writer.WriteLine("Email: " + txtEmail.Text);
            writer.WriteLine("Data de Nascimento: " + mskData.Text);

            writer.WriteLine("--------------------------------");

            writer.Close();

            // tocar som

            SoundPlayer player = new SoundPlayer(@"C:\Users\luanv\Downloads\audio\Sound-Effect-Car-Horn-Sound-_No-Copyright_-ASV-Music-_youtube_.wav");

            player.Play();

            // mensagem

            MessageBox.Show("Motorista cadastrado!", "AVISO");

            // limpar campos

            txtNome.Clear();
            mskCPF.Clear();
            mskTelefone.Clear();
            mskCNH.Clear();
            mskCEP.Clear();
            txtEmail.Clear();
            mskData.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}

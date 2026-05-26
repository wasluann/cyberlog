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
    public partial class Form7 : Form
    {
        public string nomeUsuario;
        public string senhaUsuario;
        public Form7()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.nomeUsuario = nomeUsuario;
            f2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtVeiculo.Text == "" &&
                            mskPlaca.Text == "" &&
                            txtMotorista.Text == "" &&
                            txtCarga.Text == "" &&
                            txtOrigem.Text == "" &&
                            txtDestino.Text == "" &&
                            txtDestinoFinal.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha todos os campos para cadastrar o veículo!", "ERRO");
                return;
            }

            // validações campo por campo
            if (txtVeiculo.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Veículo!", "ERRO");
                return;
            }

            if (!mskPlaca.MaskCompleted)
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Placa!", "ERRO");
                return;
            }

            if (txtMotorista.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Motorista!", "ERRO");
                return;
            }

            if (txtCarga.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Carga!", "ERRO");
                return;
            }

            if (txtOrigem.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Origem!", "ERRO");
                return;
            }

            if (txtDestino.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Destino!", "ERRO");
                return;
            }

            if (txtDestinoFinal.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Preencha o campo Destino Final!", "ERRO");
                return;
            }

            // salvar cadastro
            StreamWriter writer = new StreamWriter("veiculos.txt", true);

            writer.WriteLine("Veículo: " + txtVeiculo.Text);
            writer.WriteLine("Placa: " + mskPlaca.Text);
            writer.WriteLine("Motorista: " + txtMotorista.Text);
            writer.WriteLine("Carga: " + txtCarga.Text);
            writer.WriteLine("Origem: " + txtOrigem.Text);
            writer.WriteLine("Destino: " + txtDestino.Text);
            writer.WriteLine("Destino Final: " + txtDestinoFinal.Text);
            writer.WriteLine("--------------------------------");

            writer.Close();

            // som
            SoundPlayer player = new SoundPlayer(@"C:\Users\luanv\Downloads\audio\Sound-Effect-Car-Horn-Sound-_No-Copyright_-ASV-Music-_youtube_.wav");
            player.Play();

            MessageBox.Show("Veículo cadastrado com sucesso!", "AVISO");

            // limpar campos
            txtVeiculo.Clear();
            mskPlaca.Clear();
            txtMotorista.Clear();
            txtCarga.Clear();
            txtOrigem.Clear();
            txtDestino.Clear();
            txtDestinoFinal.Clear();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }
    }
}

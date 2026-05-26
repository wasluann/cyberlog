using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace cyberlog
{
    public partial class Form6 : Form
    {
        public string senhaUsuario;
        public string nomeUsuario;
        
        SoundPlayer player;

        bool tocando = false;

        string[] musicas =
 {
    @"C:\Users\luanv\Downloads\audio\Tim-Maia-–-Ela-Partiu-_Official-Audio_-Luaka-Bop-_youtube_.wav",

    @"C:\Users\luanv\Downloads\audio\Roberto-Carlos-Caminhoneiro-Musicalidade-_youtube_.wav",

    @"C:\Users\luanv\Downloads\audio\Nelson-Gonçalves-Naquela-Mesa-_Pseudo-Video_-_Pseudo-Video_-NelsonGoncalvesVEVO-_youtube_.wav",

    @"C:\Users\luanv\Downloads\audio\MEU-SONHO-Tarcísio-do-Acordeon-_DVD-Meu-Sonho_-Tarcisio-do-Acordeon-_youtube_.wav"
};

        Random random = new Random();
        int ultimaMusica = -1;
        public Form6()
        {
            InitializeComponent();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (player != null)
            {
                player.Stop();
            }

            this.Hide();
            Form2 f2 = new Form2();
            f2.nomeUsuario = nomeUsuario;
            f2.senhaUsuario = senhaUsuario; // Mantém a senha salva ao voltar para o Form2
            f2.Show();
        }


        private void Form6_Load(object sender, EventArgs e)
        {
            

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // parar música se já estiver tocando

            if (tocando == true)
            {
                player.Stop();

                tocando = false;

                return;
            }

            int numero;

            // evita repetir a mesma música

            do
            {
                numero = random.Next(musicas.Length);

            } while (numero == ultimaMusica);

            ultimaMusica = numero;

            player = new SoundPlayer(musicas[numero]);

            player.Play();

            tocando = true;
        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

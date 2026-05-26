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
    public partial class Form4 : Form
    {
        public string nomeUsuario;
        public string senhaUsuario;
        SoundPlayer player = new SoundPlayer(@"C:\Users\luanv\Downloads\audio\SOM-DE-oficina_-barulho-de-oficina-Marble-Rush-_youtube_.wav");
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            player.PlayLooping();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            player.Stop();

            this.Hide();
            Form2 f2 = new Form2();
            f2.nomeUsuario = nomeUsuario;
            f2.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

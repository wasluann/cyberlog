using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace cyberlog
{
    public partial class Form8 : Form
    {
        public string nomeUsuario;
        public string senhaUsuario;
        public Form8()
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
    }
}

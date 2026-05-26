using System.Media;

namespace cyberlog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            
            InitializeComponent();
            txtSenha.UseSystemPasswordChar = true;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txtLogin.Text == "" && txtSenha.Text == "")
            {

                Console.Beep(300, 400);
                MessageBox.Show("Digite login e senha!", "ERRO");

                return;
            }

            if (txtLogin.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Digite login!", "ERRO");

                return;
            }

            if (txtSenha.Text == "")
            {
                Console.Beep(300, 400);
                MessageBox.Show("Digite senha!", "ERRO");

                return;
            }




            StreamWriter writer = new StreamWriter("usuarios.txt", true);

            writer.WriteLine("Login: " + txtLogin.Text);
            writer.WriteLine("Senha: " + txtSenha.Text);
            writer.WriteLine("---------------------");

            writer.Close();


            SoundPlayer player = new SoundPlayer(@"C:\Users\luanv\Downloads\audio\EU-SOU-OPTIMUS-PRIME-Gustavo-Freecss-_youtube_-_mp3cut.net_.wav");

            player.Play();


            MessageBox.Show("Usuário cadastrado!", "AVISO");




            Form2 f2 = new Form2();
            f2.nomeUsuario = txtLogin.Text;
            
            f2.senhaUsuario = txtSenha.Text;

            f2.Show();
            this.Hide();
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

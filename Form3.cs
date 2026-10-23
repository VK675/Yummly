using System.IO;
using System;
using MySql.Data.MySqlClient;
namespace Yummly
{
    public partial class Form3 : Form
    {
        private string filePath = "DataDocument.txt";


        public Form3()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            txtBox_1.Text = "Digite nome";
            txtBox_2.Text = "Digite senha";
            txtBox_3.Text = "Confirme senha";
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void UserName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
           
            string username = txtBox_1.Text.Trim();
            string password = txtBox_2.Text;
            string confirmPassword = txtBox_3.Text;


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Preenche todos espaços");
                return;
            }


            if (password != confirmPassword)
            {
                MessageBox.Show("As senhas não coincidem!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


           



            DataBase db = new DataBase();
            db.OpenConnection(); // Ensure the connection is open

            MySqlCommand command = new MySqlCommand("INSERT INTO users (login, password) VALUES (@login, @password)", db.GetConnection());

            command.Parameters.AddWithValue("@login", txtBox_1.Text);
            command.Parameters.AddWithValue("@password", txtBox_2.Text);

            
             if(command.ExecuteNonQuery() == 1)
            {
                Salvar(username, password);

                MessageBox.Show($"User {username} registrado!");
                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new DataBaseList());
            }
            else
            {
                MessageBox.Show("Acc não foi criado");
            }

                db.ClosedConnection();



            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool show = ChBox_1.Checked;
            txtBox_2.UseSystemPasswordChar = !show;
            txtBox_3.UseSystemPasswordChar = !show;
        }

        private void txtBox_1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBox_1_Enter(object sender, EventArgs e)
        {
            if (txtBox_1.Text == "Digite nome")
            {
                txtBox_1.Text = "";
                txtBox_1.ForeColor = Color.Black;
            }
        }

        private void txtBox_1_Leave(object sender, EventArgs e)
        {
            if (txtBox_1.Text == "")
            {
                txtBox_1.Text = "Digite nome";
                txtBox_1.ForeColor = Color.Gray;
            }
        }

        private void txtBox_2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBox_2_Enter(object sender, EventArgs e)
        {
            if (txtBox_2.Text == "Digite senha")
            {
                txtBox_2.Text = "";
                txtBox_2.ForeColor = Color.Black;
                txtBox_2.UseSystemPasswordChar = true;
            }
        }

        private void txtBox_2_Leave(object sender, EventArgs e)
        {
            if (txtBox_2.Text == "")
            {
                txtBox_2.Text = "Digite senha";
                txtBox_2.ForeColor = Color.Gray;
                txtBox_2.UseSystemPasswordChar = false;
            }
        }

        private void txtBox_3_Enter(object sender, EventArgs e)
        {
            if (txtBox_3.Text == "Confirme senha")
            {
                txtBox_3.Text = "";
                txtBox_3.ForeColor = Color.Gray;
                txtBox_3.UseSystemPasswordChar = true;

            }
        }

        private void txtBox_3_Leave(object sender, EventArgs e)
        {
            if (txtBox_3.Text == "")
            {
                txtBox_3.Text = "Confirme senha";
                txtBox_3.ForeColor = Color.Gray;
                txtBox_3.UseSystemPasswordChar = false;

            }

        }

        private void Salvar(string username, string password)
        {
            string file = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "DataDocument");

           
            if (!Directory.Exists(file))       
                Directory.CreateDirectory(file);
            string filepath = Path.Combine(file, "DataDocument.txt");

            string data = $"Username: {username}, Password: {password}  {DateTime.Now}";

            File.AppendAllText(filepath, data + Environment.NewLine);
            MessageBox.Show("Ficheiro guardado em:\n" + filepath);
        }
    }
}

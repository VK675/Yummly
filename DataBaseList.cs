using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   

namespace Yummly
{
    public partial class DataBaseList : Form
    {
        public DataBaseList()
        {
            InitializeComponent();
            CarregarLista();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void listBox_Ficheiro_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void CarregarLista()
        {
            listBox_Ficheiro.Items.Clear();
            string filepath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "DataDocument", "DataDocument.txt");

            if (!File.Exists(filepath)) return;

            foreach (string linha in File.ReadAllLines(filepath))
                if (!string.IsNullOrWhiteSpace(linha))
                    listBox_Ficheiro.Items.Add(linha);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (listBox_Ficheiro.SelectedIndex < 0) return;

            string filepath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "DataDocument", "DataDocument.txt");

            List<string> linhas = new List<string>(File.ReadAllLines(filepath));
            linhas.RemoveAt(listBox_Ficheiro.SelectedIndex);
            File.WriteAllLines(filepath, linhas);
            CarregarLista();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            string pesquisa = txtPesquisa.Text.Trim().ToLower();

            // ← adiciona esta verificação
            if (string.IsNullOrEmpty(pesquisa))
            {
                MessageBox.Show("Escreve um nome para procurar!", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBox_Ficheiro.Items.Clear();
            string filepath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "DataDocument", "DataDocument.txt");

            if (!File.Exists(filepath)) return;

            foreach (string linha in File.ReadAllLines(filepath))
                if (linha.ToLower().Contains(pesquisa))
                    listBox_Ficheiro.Items.Add(linha);

            // ← avisa se não encontrou nada
            if (listBox_Ficheiro.Items.Count == 0)
                MessageBox.Show("Nenhum registo encontrado!", "Procurar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtBox_UserName_TextChanged(object sender, EventArgs e)
        {



        }

        private void txtBox_UserName_Enter(object sender, EventArgs e)
        {

        }

        private void txtBox_UserName_Leave(object sender, EventArgs e)
        {




        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Form1());
        }
    }
}

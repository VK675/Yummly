using Yummly.Controller;

namespace Yummly
{
    public partial class RecipeForm : Form
    {

        private string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=YummlyDB.accdb";
        private Query query;

        public RecipeForm()
        {
            InitializeComponent();
            query = new Query(connString);

            this.Load += (s, e) =>
            {
                panelMain.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - panelTopBar.Height);
            };
            MessageBox.Show(connString);
            LoadList();
        }


        private void RecipeForm_Load(object sender, EventArgs e)
        {
            LoadList();



        }


        private void LoadList()
        {
            lstRecipes.Items.Clear();
            var table = query.UpdateInformation();
            foreach (System.Data.DataRow row in table.Rows)
            {
                lstRecipes.Items.Add(row["TITTLE"].ToString());
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTittle.Text == "" || txtRecipe.Text == "")
            {
                MessageBox.Show("Preenche o título e a receita!", "Yummly",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            query.AddInformation(txtTittle.Text, txtRecipe.Text);
            MessageBox.Show("Receita adicionada!", "Yummly",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtTittle.Clear();
            txtRecipe.Clear();
            LoadList();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTittle.Clear();
            txtRecipe.Clear();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem == null)
            {
                MessageBox.Show("Seleciona uma receita para eliminar!", "Yummly",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string titulo = lstRecipes.SelectedItem.ToString();
            var confirm = MessageBox.Show($"Eliminar \"{titulo}\"?", "Yummly",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                query.DeleteInformation(titulo);
                txtPreview.Clear();
                LoadList();
            }
        }


        private void lstRecipes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem == null) return;

            string titulo = lstRecipes.SelectedItem.ToString();
            var table = query.UpdateInformation();

            foreach (System.Data.DataRow row in table.Rows)
            {
                if (row["TITTLE"].ToString() == titulo)
                {
                    txtPreview.Text = row["RECIPE"].ToString();

                    txtTittle.Text = row["TITTLE"].ToString();
                    txtRecipe.Text = row["RECIPE"].ToString();
                    break;
                }
            }
        }

        private void panelTopBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelTopBar_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblSectionList_Click(object sender, EventArgs e)
        {

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem == null)
            {
                MessageBox.Show("Seleciona uma receita para editar!", "Yummly",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            string titulo = lstRecipes.SelectedItem.ToString();
            var confirm = MessageBox.Show($"Editar \"{titulo}\"?", "Yummly",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                query.EditInformation(titulo, txtTittle.Text, txtRecipe.Text);
                txtPreview.Clear();
                LoadList();
            }

        }
    }
}
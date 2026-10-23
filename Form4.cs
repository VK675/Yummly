using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yummly
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadForm(new Form2());
        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        public void LoadForm(Form form)
        {
            MainPanel.Controls.Clear();

            form.TopLevel = false;
            form.Dock = DockStyle.Fill;

            MainPanel.Controls.Add(form);
            form.Show();
        }
    }
}

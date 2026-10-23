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
    public partial class Italy_Form : Form
    {
        public Italy_Form()
        {
            InitializeComponent();
        }

        private void lbl_Carbonara_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Carbonara_Form());
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Form1());
        }

        private void lbl_Tiramisu_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Tiramisu_Form());
        }

        private void lbl_Pizza_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Pizza_Form());
        }
    }
}

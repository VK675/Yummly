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
    public partial class Russia_Form : Form
    {
        public Russia_Form()
        {
            InitializeComponent();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {

            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Form1());
        }

        private void borscht_img_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Borscht_Form());
        }

        private void label1_Click(object sender, EventArgs e)
        {

            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Pelmeni_Form());

        }

        private void label3_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Olivie_Form());
        }
    }
}

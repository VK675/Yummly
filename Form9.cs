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
    public partial class Caldo_Form : Form
    {
        public Caldo_Form()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.ParentForm;
            main.LoadForm(new Portugal_Form());
        }

        private void Caldo_Form_Load(object sender, EventArgs e)
        {

        }
    }
}

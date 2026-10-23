namespace Yummly
{
    public partial class Form1 : Form
    {
        private bool sidebarOpen = false;
        private System.Windows.Forms.Timer sidebarTimer = new System.Windows.Forms.Timer();
        private int sidebarTarget = -200;

        public Form1()
        {
            InitializeComponent();

            sidebarTimer.Interval = 10;
            sidebarTimer.Tick += SidebarTimer_Tick;

            panelOverlay.Click += (s, e) => CloseSidebar();

            panelOverlay.BringToFront();
            panelSidebar.BringToFront();

            btnMenuProfile.Click += (s, e) => {
                CloseSidebar();

                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new UserProfile());

            };

            btnMenuSettings.Click += (s, e) => {
                CloseSidebar();

                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new Settings());

            };

            btnMenuFavorites.Click += (s, e) => {
                CloseSidebar();
                
            };

            btnMenuAdicionar.Click += (s, e) => {
                CloseSidebar();

                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new RecipeForm());
            };
        }

        private void SidebarTimer_Tick(object sender, EventArgs e)
        {
            int current = panelSidebar.Left;
            int step = 18;

            if (current < sidebarTarget)
                panelSidebar.Left = Math.Min(current + step, sidebarTarget);
            else if (current > sidebarTarget)
                panelSidebar.Left = Math.Max(current - step, sidebarTarget);

            if (panelSidebar.Left == sidebarTarget)
            {
                sidebarTimer.Stop();
                if (!sidebarOpen)
                    panelOverlay.Visible = false;
            }
        }

        private void OpenSidebar()
        {
            sidebarOpen = true;
            sidebarTarget = 0;
            panelOverlay.Visible = true;
            panelOverlay.BringToFront();
            panelSidebar.BringToFront();
            sidebarTimer.Start();
        }

        private void CloseSidebar()
        {
            sidebarOpen = false;
            sidebarTarget = -200;
            sidebarTimer.Start();
        }

        private void btnHamburger_Click(object sender, EventArgs e)
        {
            if (sidebarOpen) CloseSidebar();
            else OpenSidebar();
        }

        private void btnMenuClose_Click(object sender, EventArgs e)
        {
            CloseSidebar();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            Cbo_Countries.Items.Add("Portugal");
            Cbo_Countries.Items.Add("Italia");
            Cbo_Countries.Items.Add("Russia");
            Cbo_Countries.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Cbo_Countries.SelectedItem.ToString() == "Portugal")
            {
                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new Portugal_Form());
            }
            if (Cbo_Countries.SelectedItem.ToString() == "Italia")
            {
                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new Italy_Form());
            }
            if (Cbo_Countries.SelectedItem.ToString() == "Russia")
            {
                MainForm main = (MainForm)this.ParentForm;
                main.LoadForm(new Russia_Form());
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}

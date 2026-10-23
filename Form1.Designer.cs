namespace Yummly
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btn_ToForm2 = new Button();
            Cbo_Countries = new ComboBox();
            button1 = new Button();
            btnHamburger = new Button();
            panelSidebar = new Panel();
            btnMenuClose = new Button();
            lblMenuAppName = new Label();
            panelMenuDivider = new Panel();
            btnMenuProfile = new Button();
            btnMenuSettings = new Button();
            btnMenuFavorites = new Button();
            btnMenuAdicionar = new Button();
            panelTopBar = new Panel();
            lblTitle = new Label();
            lblCountryLabel = new Label();
            panelOverlay = new Panel();
            panelSidebar.SuspendLayout();
            panelTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // btn_ToForm2
            // 
            btn_ToForm2.Anchor = AnchorStyles.None;
            btn_ToForm2.BackColor = Color.FromArgb(230, 160, 60);
            btn_ToForm2.FlatAppearance.BorderSize = 0;
            btn_ToForm2.FlatStyle = FlatStyle.Flat;
            btn_ToForm2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_ToForm2.ForeColor = Color.White;
            btn_ToForm2.Location = new Point(399, 380);
            btn_ToForm2.Name = "btn_ToForm2";
            btn_ToForm2.Size = new Size(180, 52);
            btn_ToForm2.TabIndex = 0;
            btn_ToForm2.Text = "Próximo →";
            btn_ToForm2.UseVisualStyleBackColor = false;
            btn_ToForm2.Click += button1_Click;
            // 
            // Cbo_Countries
            // 
            Cbo_Countries.Anchor = AnchorStyles.None;
            Cbo_Countries.BackColor = Color.FromArgb(35, 35, 35);
            Cbo_Countries.FlatStyle = FlatStyle.Flat;
            Cbo_Countries.Font = new Font("Segoe UI", 11F);
            Cbo_Countries.ForeColor = Color.White;
            Cbo_Countries.FormattingEnabled = true;
            Cbo_Countries.Location = new Point(280, 250);
            Cbo_Countries.Name = "Cbo_Countries";
            Cbo_Countries.Size = new Size(420, 38);
            Cbo_Countries.TabIndex = 1;
            Cbo_Countries.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(-100, -100);
            button1.Name = "button1";
            button1.Size = new Size(1, 1);
            button1.TabIndex = 2;
            button1.UseVisualStyleBackColor = true;
            // 
            // btnHamburger
            // 
            btnHamburger.BackColor = Color.Transparent;
            btnHamburger.FlatAppearance.BorderSize = 0;
            btnHamburger.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnHamburger.FlatStyle = FlatStyle.Flat;
            btnHamburger.Font = new Font("Segoe UI", 16F);
            btnHamburger.ForeColor = Color.White;
            btnHamburger.Location = new Point(10, 8);
            btnHamburger.Name = "btnHamburger";
            btnHamburger.Size = new Size(44, 40);
            btnHamburger.TabIndex = 0;
            btnHamburger.Text = "☰";
            btnHamburger.UseVisualStyleBackColor = false;
            btnHamburger.Click += btnHamburger_Click;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(22, 22, 22);
            panelSidebar.Controls.Add(btnMenuClose);
            panelSidebar.Controls.Add(lblMenuAppName);
            panelSidebar.Controls.Add(panelMenuDivider);
            panelSidebar.Controls.Add(btnMenuProfile);
            panelSidebar.Controls.Add(btnMenuSettings);
            panelSidebar.Controls.Add(btnMenuFavorites);
            panelSidebar.Controls.Add(btnMenuAdicionar);
            panelSidebar.Location = new Point(-260, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(260, 594);
            panelSidebar.TabIndex = 5;
            // 
            // btnMenuClose
            // 
            btnMenuClose.BackColor = Color.Transparent;
            btnMenuClose.FlatAppearance.BorderSize = 0;
            btnMenuClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnMenuClose.FlatStyle = FlatStyle.Flat;
            btnMenuClose.Font = new Font("Segoe UI", 13F);
            btnMenuClose.ForeColor = Color.FromArgb(180, 180, 180);
            btnMenuClose.Location = new Point(214, 10);
            btnMenuClose.Name = "btnMenuClose";
            btnMenuClose.Size = new Size(36, 36);
            btnMenuClose.TabIndex = 0;
            btnMenuClose.Text = "✕";
            btnMenuClose.UseVisualStyleBackColor = false;
            btnMenuClose.Click += btnMenuClose_Click;
            // 
            // lblMenuAppName
            // 
            lblMenuAppName.Font = new Font("Georgia", 18F, FontStyle.Bold);
            lblMenuAppName.ForeColor = Color.FromArgb(230, 160, 60);
            lblMenuAppName.Location = new Point(16, 14);
            lblMenuAppName.Name = "lblMenuAppName";
            lblMenuAppName.Size = new Size(180, 36);
            lblMenuAppName.TabIndex = 1;
            lblMenuAppName.Text = "🍴 Yummly";
            // 
            // panelMenuDivider
            // 
            panelMenuDivider.BackColor = Color.FromArgb(45, 45, 45);
            panelMenuDivider.Location = new Point(16, 62);
            panelMenuDivider.Name = "panelMenuDivider";
            panelMenuDivider.Size = new Size(228, 1);
            panelMenuDivider.TabIndex = 2;
            // 
            // btnMenuProfile
            // 
            btnMenuProfile.BackColor = Color.Transparent;
            btnMenuProfile.FlatAppearance.BorderSize = 0;
            btnMenuProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnMenuProfile.FlatStyle = FlatStyle.Flat;
            btnMenuProfile.Font = new Font("Segoe UI", 10F);
            btnMenuProfile.ForeColor = Color.FromArgb(210, 210, 210);
            btnMenuProfile.Location = new Point(10, 78);
            btnMenuProfile.Name = "btnMenuProfile";
            btnMenuProfile.Padding = new Padding(10, 0, 0, 0);
            btnMenuProfile.Size = new Size(240, 44);
            btnMenuProfile.TabIndex = 1;
            btnMenuProfile.Text = "👤   Perfil";
            btnMenuProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuProfile.UseVisualStyleBackColor = false;
            // 
            // btnMenuSettings
            // 
            btnMenuSettings.BackColor = Color.Transparent;
            btnMenuSettings.FlatAppearance.BorderSize = 0;
            btnMenuSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnMenuSettings.FlatStyle = FlatStyle.Flat;
            btnMenuSettings.Font = new Font("Segoe UI", 10F);
            btnMenuSettings.ForeColor = Color.FromArgb(210, 210, 210);
            btnMenuSettings.Location = new Point(10, 174);
            btnMenuSettings.Name = "btnMenuSettings";
            btnMenuSettings.Padding = new Padding(10, 0, 0, 0);
            btnMenuSettings.Size = new Size(240, 44);
            btnMenuSettings.TabIndex = 3;
            btnMenuSettings.Text = "⚙️   Definições";
            btnMenuSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuSettings.UseVisualStyleBackColor = false;
            // 
            // btnMenuFavorites
            // 
            btnMenuFavorites.BackColor = Color.Transparent;
            btnMenuFavorites.FlatAppearance.BorderSize = 0;
            btnMenuFavorites.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnMenuFavorites.FlatStyle = FlatStyle.Flat;
            btnMenuFavorites.Font = new Font("Segoe UI", 10F);
            btnMenuFavorites.ForeColor = Color.FromArgb(210, 210, 210);
            btnMenuFavorites.Location = new Point(10, 126);
            btnMenuFavorites.Name = "btnMenuFavorites";
            btnMenuFavorites.Padding = new Padding(10, 0, 0, 0);
            btnMenuFavorites.Size = new Size(240, 44);
            btnMenuFavorites.TabIndex = 2;
            btnMenuFavorites.Text = "❤️   Favoritos";
            btnMenuFavorites.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuFavorites.UseVisualStyleBackColor = false;
            // 
            // btnMenuLogout
            // 
            btnMenuAdicionar.BackColor = Color.Transparent;
            btnMenuAdicionar.FlatAppearance.BorderSize = 0;
            btnMenuAdicionar.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btnMenuAdicionar.FlatStyle = FlatStyle.Flat;
            btnMenuAdicionar.Font = new Font("Segoe UI", 10F);
            btnMenuAdicionar.ForeColor = Color.FromArgb(210, 210, 210);
            btnMenuAdicionar.Location = new Point(10, 222);
            btnMenuAdicionar.Name = "btnMenuAdicionar";
            btnMenuAdicionar.Padding = new Padding(10, 0, 0, 0);
            btnMenuAdicionar.Size = new Size(240, 44);
            btnMenuAdicionar.TabIndex = 4;
            btnMenuAdicionar.Text = "🚪   Adicionar";
            btnMenuAdicionar.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuAdicionar.UseVisualStyleBackColor = false;
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.FromArgb(18, 18, 18);
            panelTopBar.Controls.Add(btnHamburger);
            panelTopBar.Controls.Add(lblTitle);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(0, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(978, 56);
            panelTopBar.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(230, 160, 60);
            lblTitle.Location = new Point(64, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 36);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "🍴 Yummly";
            // 
            // lblCountryLabel
            // 
            lblCountryLabel.Anchor = AnchorStyles.None;
            lblCountryLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCountryLabel.ForeColor = Color.FromArgb(200, 200, 200);
            lblCountryLabel.Location = new Point(280, 220);
            lblCountryLabel.Name = "lblCountryLabel";
            lblCountryLabel.Size = new Size(160, 24);
            lblCountryLabel.TabIndex = 0;
            lblCountryLabel.Text = "Seleciona o País";
            // 
            // panelOverlay
            // 
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);
            panelOverlay.Location = new Point(0, 0);
            panelOverlay.Name = "panelOverlay";
            panelOverlay.Size = new Size(978, 594);
            panelOverlay.TabIndex = 4;
            panelOverlay.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 28);
            BackgroundImage = Properties.Resources.watermarked_452cdee4_19e2_4593_8fb5_1dbb29c07d4f;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(lblCountryLabel);
            Controls.Add(Cbo_Countries);
            Controls.Add(btn_ToForm2);
            Controls.Add(button1);
            Controls.Add(panelTopBar);
            Controls.Add(panelOverlay);
            Controls.Add(panelSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Yummly";
            Load += Form1_Load;
            panelSidebar.ResumeLayout(false);
            panelTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btn_ToForm2;
        private System.Windows.Forms.ComboBox Cbo_Countries;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnHamburger;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnMenuClose;
        private System.Windows.Forms.Label lblMenuAppName;
        private System.Windows.Forms.Panel panelMenuDivider;
        private System.Windows.Forms.Button btnMenuProfile;
        private System.Windows.Forms.Button btnMenuSettings;
        private System.Windows.Forms.Button btnMenuFavorites;
        private System.Windows.Forms.Button btnMenuAdicionar;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCountryLabel;
        private System.Windows.Forms.Panel panelOverlay;
    }
}

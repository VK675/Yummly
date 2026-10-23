namespace Yummly
{
    partial class Portugal_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Portugal_Form));
            label1 = new Label();
            Francezinha_img = new PictureBox();
            CaldoVerde_img = new PictureBox();
            bacalhau_img = new PictureBox();
            lbl_Francezinha = new Label();
            lbl_Caldo = new Label();
            lbl_Bacalhau = new Label();
            btn_back = new Button();
            ((System.ComponentModel.ISupportInitialize)Francezinha_img).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CaldoVerde_img).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bacalhau_img).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.DarkGreen;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(315, 29);
            label1.Name = "label1";
            label1.Size = new Size(136, 32);
            label1.TabIndex = 0;
            label1.Text = "PORTUGAL";
            // 
            // Francezinha_img
            // 
            Francezinha_img.Anchor = AnchorStyles.None;
            Francezinha_img.BackgroundImageLayout = ImageLayout.Zoom;
            Francezinha_img.Image = (Image)resources.GetObject("Francezinha_img.Image");
            Francezinha_img.Location = new Point(548, 63);
            Francezinha_img.Name = "Francezinha_img";
            Francezinha_img.Size = new Size(226, 164);
            Francezinha_img.SizeMode = PictureBoxSizeMode.StretchImage;
            Francezinha_img.TabIndex = 1;
            Francezinha_img.TabStop = false;
            // 
            // CaldoVerde_img
            // 
            CaldoVerde_img.Anchor = AnchorStyles.None;
            CaldoVerde_img.Image = (Image)resources.GetObject("CaldoVerde_img.Image");
            CaldoVerde_img.Location = new Point(302, 288);
            CaldoVerde_img.Name = "CaldoVerde_img";
            CaldoVerde_img.Size = new Size(236, 150);
            CaldoVerde_img.SizeMode = PictureBoxSizeMode.StretchImage;
            CaldoVerde_img.TabIndex = 2;
            CaldoVerde_img.TabStop = false;
            // 
            // bacalhau_img
            // 
            bacalhau_img.Anchor = AnchorStyles.None;
            bacalhau_img.BackgroundImage = (Image)resources.GetObject("bacalhau_img.BackgroundImage");
            bacalhau_img.BackgroundImageLayout = ImageLayout.Center;
            bacalhau_img.ErrorImage = (Image)resources.GetObject("bacalhau_img.ErrorImage");
            bacalhau_img.Image = (Image)resources.GetObject("bacalhau_img.Image");
            bacalhau_img.Location = new Point(23, 63);
            bacalhau_img.Name = "bacalhau_img";
            bacalhau_img.Size = new Size(231, 152);
            bacalhau_img.SizeMode = PictureBoxSizeMode.StretchImage;
            bacalhau_img.TabIndex = 3;
            bacalhau_img.TabStop = false;
            // 
            // lbl_Francezinha
            // 
            lbl_Francezinha.Anchor = AnchorStyles.None;
            lbl_Francezinha.AutoSize = true;
            lbl_Francezinha.BackColor = Color.GreenYellow;
            lbl_Francezinha.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Francezinha.Location = new Point(610, 246);
            lbl_Francezinha.Name = "lbl_Francezinha";
            lbl_Francezinha.Size = new Size(127, 30);
            lbl_Francezinha.TabIndex = 4;
            lbl_Francezinha.Text = "Francezinha";
            lbl_Francezinha.Click += lbl_Francezinha_Click;
            // 
            // lbl_Caldo
            // 
            lbl_Caldo.Anchor = AnchorStyles.None;
            lbl_Caldo.AutoSize = true;
            lbl_Caldo.BackColor = Color.GreenYellow;
            lbl_Caldo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Caldo.Location = new Point(357, 246);
            lbl_Caldo.Name = "lbl_Caldo";
            lbl_Caldo.Size = new Size(133, 30);
            lbl_Caldo.TabIndex = 5;
            lbl_Caldo.Text = "Caldo Verde";
            lbl_Caldo.Click += lbl_Caldo_Click;
            // 
            // lbl_Bacalhau
            // 
            lbl_Bacalhau.Anchor = AnchorStyles.None;
            lbl_Bacalhau.AutoSize = true;
            lbl_Bacalhau.BackColor = Color.GreenYellow;
            lbl_Bacalhau.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Bacalhau.Location = new Point(43, 236);
            lbl_Bacalhau.Name = "lbl_Bacalhau";
            lbl_Bacalhau.Size = new Size(162, 30);
            lbl_Bacalhau.TabIndex = 6;
            lbl_Bacalhau.Text = "Bacalhau à Brás";
            lbl_Bacalhau.Click += lbl_Bacalhau_Click;
            // 
            // btn_back
            // 
            btn_back.BackColor = Color.FromArgb(192, 0, 0);
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(74, 34);
            btn_back.TabIndex = 7;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // Portugal_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_back);
            Controls.Add(lbl_Bacalhau);
            Controls.Add(lbl_Caldo);
            Controls.Add(lbl_Francezinha);
            Controls.Add(bacalhau_img);
            Controls.Add(CaldoVerde_img);
            Controls.Add(Francezinha_img);
            Controls.Add(label1);
            Name = "Portugal_Form";
            Text = "Portugal";
            ((System.ComponentModel.ISupportInitialize)Francezinha_img).EndInit();
            ((System.ComponentModel.ISupportInitialize)CaldoVerde_img).EndInit();
            ((System.ComponentModel.ISupportInitialize)bacalhau_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox Francezinha_img;
        private PictureBox CaldoVerde_img;
        private PictureBox bacalhau_img;
        private Label lbl_Francezinha;
        private Label lbl_Caldo;
        private Label lbl_Bacalhau;
        private Button btn_back;
    }
}
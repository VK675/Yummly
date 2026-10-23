namespace Yummly
{
    partial class Italy_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Italy_Form));
            Tiramisu_pict = new PictureBox();
            pizza_pict = new PictureBox();
            Pasta_pict = new PictureBox();
            lbl_1 = new Label();
            lbl_Tiramisu = new Label();
            lbl_Pizza = new Label();
            lbl_Carbonara = new Label();
            btn_back = new Button();
            ((System.ComponentModel.ISupportInitialize)Tiramisu_pict).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pizza_pict).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Pasta_pict).BeginInit();
            SuspendLayout();
            // 
            // Tiramisu_pict
            // 
            Tiramisu_pict.Anchor = AnchorStyles.None;
            Tiramisu_pict.Image = (Image)resources.GetObject("Tiramisu_pict.Image");
            Tiramisu_pict.Location = new Point(23, 64);
            Tiramisu_pict.Name = "Tiramisu_pict";
            Tiramisu_pict.Size = new Size(250, 250);
            Tiramisu_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            Tiramisu_pict.TabIndex = 0;
            Tiramisu_pict.TabStop = false;
            // 
            // pizza_pict
            // 
            pizza_pict.Anchor = AnchorStyles.None;
            pizza_pict.Image = (Image)resources.GetObject("pizza_pict.Image");
            pizza_pict.Location = new Point(383, 317);
            pizza_pict.Name = "pizza_pict";
            pizza_pict.Size = new Size(250, 250);
            pizza_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            pizza_pict.TabIndex = 1;
            pizza_pict.TabStop = false;
            // 
            // Pasta_pict
            // 
            Pasta_pict.Anchor = AnchorStyles.None;
            Pasta_pict.Image = (Image)resources.GetObject("Pasta_pict.Image");
            Pasta_pict.Location = new Point(718, 64);
            Pasta_pict.Name = "Pasta_pict";
            Pasta_pict.Size = new Size(250, 250);
            Pasta_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            Pasta_pict.TabIndex = 2;
            Pasta_pict.TabStop = false;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.BackColor = Color.PaleGreen;
            lbl_1.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_1.ForeColor = SystemColors.ActiveCaptionText;
            lbl_1.Location = new Point(449, 64);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(111, 54);
            lbl_1.TabIndex = 3;
            lbl_1.Text = "Italy";
            // 
            // lbl_Tiramisu
            // 
            lbl_Tiramisu.Anchor = AnchorStyles.None;
            lbl_Tiramisu.AutoSize = true;
            lbl_Tiramisu.BackColor = Color.FromArgb(192, 255, 192);
            lbl_Tiramisu.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Tiramisu.Location = new Point(85, 335);
            lbl_Tiramisu.Name = "lbl_Tiramisu";
            lbl_Tiramisu.Size = new Size(122, 38);
            lbl_Tiramisu.TabIndex = 4;
            lbl_Tiramisu.Text = "Tiramisu";
            lbl_Tiramisu.Click += lbl_Tiramisu_Click;
            // 
            // lbl_Pizza
            // 
            lbl_Pizza.Anchor = AnchorStyles.None;
            lbl_Pizza.AutoSize = true;
            lbl_Pizza.BackColor = Color.FromArgb(192, 255, 192);
            lbl_Pizza.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Pizza.Location = new Point(405, 260);
            lbl_Pizza.Name = "lbl_Pizza";
            lbl_Pizza.Size = new Size(207, 38);
            lbl_Pizza.TabIndex = 5;
            lbl_Pizza.Text = "Pizza Margarita";
            lbl_Pizza.Click += lbl_Pizza_Click;
            // 
            // lbl_Carbonara
            // 
            lbl_Carbonara.Anchor = AnchorStyles.None;
            lbl_Carbonara.AutoSize = true;
            lbl_Carbonara.BackColor = Color.FromArgb(192, 255, 192);
            lbl_Carbonara.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Carbonara.Location = new Point(707, 335);
            lbl_Carbonara.Name = "lbl_Carbonara";
            lbl_Carbonara.Size = new Size(216, 38);
            lbl_Carbonara.TabIndex = 6;
            lbl_Carbonara.Text = "Pasta Carbonara";
            lbl_Carbonara.Click += lbl_Carbonara_Click;
            // 
            // btn_back
            // 
            btn_back.Anchor = AnchorStyles.None;
            btn_back.BackColor = Color.Brown;
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(73, 34);
            btn_back.TabIndex = 7;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // Italy_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(980, 594);
            Controls.Add(btn_back);
            Controls.Add(lbl_Carbonara);
            Controls.Add(lbl_Pizza);
            Controls.Add(lbl_Tiramisu);
            Controls.Add(lbl_1);
            Controls.Add(Pasta_pict);
            Controls.Add(pizza_pict);
            Controls.Add(Tiramisu_pict);
            Name = "Italy_Form";
            Text = "Form6";
            ((System.ComponentModel.ISupportInitialize)Tiramisu_pict).EndInit();
            ((System.ComponentModel.ISupportInitialize)pizza_pict).EndInit();
            ((System.ComponentModel.ISupportInitialize)Pasta_pict).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Tiramisu_pict;
        private PictureBox pizza_pict;
        private PictureBox Pasta_pict;
        private Label lbl_1;
        private Label lbl_Tiramisu;
        private Label lbl_Pizza;
        private Label lbl_Carbonara;
        private Button btn_back;
    }
}
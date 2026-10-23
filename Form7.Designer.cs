namespace Yummly
{
    partial class Russia_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Russia_Form));
            btn_exit = new Button();
            Pelmeni_img = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            olivie_img = new PictureBox();
            borscht_img = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)Pelmeni_img).BeginInit();
            ((System.ComponentModel.ISupportInitialize)olivie_img).BeginInit();
            ((System.ComponentModel.ISupportInitialize)borscht_img).BeginInit();
            SuspendLayout();
            // 
            // btn_exit
            // 
            btn_exit.BackColor = Color.Firebrick;
            btn_exit.ForeColor = SystemColors.ControlText;
            btn_exit.Location = new Point(12, 24);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(88, 38);
            btn_exit.TabIndex = 0;
            btn_exit.Text = "<-";
            btn_exit.UseVisualStyleBackColor = false;
            btn_exit.Click += btn_exit_Click;
            // 
            // Pelmeni_img
            // 
            Pelmeni_img.Anchor = AnchorStyles.None;
            Pelmeni_img.BackgroundImageLayout = ImageLayout.Stretch;
            Pelmeni_img.Image = (Image)resources.GetObject("Pelmeni_img.Image");
            Pelmeni_img.Location = new Point(53, 92);
            Pelmeni_img.Name = "Pelmeni_img";
            Pelmeni_img.Size = new Size(223, 217);
            Pelmeni_img.SizeMode = PictureBoxSizeMode.StretchImage;
            Pelmeni_img.TabIndex = 1;
            Pelmeni_img.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(192, 255, 192);
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(109, 331);
            label1.Name = "label1";
            label1.Size = new Size(116, 38);
            label1.TabIndex = 4;
            label1.Text = "Pelmeni";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.MediumTurquoise;
            label2.Font = new Font("Segoe UI Black", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(418, 37);
            label2.Name = "label2";
            label2.Size = new Size(164, 60);
            label2.TabIndex = 5;
            label2.Text = "Russia";
            // 
            // olivie_img
            // 
            olivie_img.Anchor = AnchorStyles.None;
            olivie_img.BackgroundImageLayout = ImageLayout.Stretch;
            olivie_img.Image = (Image)resources.GetObject("olivie_img.Image");
            olivie_img.Location = new Point(391, 317);
            olivie_img.Name = "olivie_img";
            olivie_img.Size = new Size(226, 214);
            olivie_img.SizeMode = PictureBoxSizeMode.StretchImage;
            olivie_img.TabIndex = 8;
            olivie_img.TabStop = false;
            // 
            // borscht_img
            // 
            borscht_img.Anchor = AnchorStyles.None;
            borscht_img.BackgroundImageLayout = ImageLayout.Stretch;
            borscht_img.Image = (Image)resources.GetObject("borscht_img.Image");
            borscht_img.Location = new Point(670, 86);
            borscht_img.Name = "borscht_img";
            borscht_img.Size = new Size(221, 210);
            borscht_img.SizeMode = PictureBoxSizeMode.StretchImage;
            borscht_img.TabIndex = 9;
            borscht_img.TabStop = false;
            borscht_img.Click += borscht_img_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(192, 255, 192);
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(457, 260);
            label3.Name = "label3";
            label3.Size = new Size(87, 38);
            label3.TabIndex = 10;
            label3.Text = "Olivie";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(192, 255, 192);
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(732, 317);
            label4.Name = "label4";
            label4.Size = new Size(109, 38);
            label4.TabIndex = 11;
            label4.Text = "Borscht";
            label4.Click += label4_Click;
            // 
            // Russia_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(942, 557);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(borscht_img);
            Controls.Add(olivie_img);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Pelmeni_img);
            Controls.Add(btn_exit);
            Name = "Russia_Form";
            Text = "Form7";
            ((System.ComponentModel.ISupportInitialize)Pelmeni_img).EndInit();
            ((System.ComponentModel.ISupportInitialize)olivie_img).EndInit();
            ((System.ComponentModel.ISupportInitialize)borscht_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_exit;
        private PictureBox Pelmeni_img;
        private Label label1;
        private Label label2;
        private PictureBox olivie_img;
        private PictureBox borscht_img;
        private Label label3;
        private Label label4;
    }
}
namespace Yummly
{
    partial class Borscht_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Borscht_Form));
            btn_back = new Button();
            label1 = new Label();
            lbl_1 = new Label();
            borscht_img = new PictureBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)borscht_img).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.Anchor = AnchorStyles.None;
            btn_back.BackColor = Color.Brown;
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(89, 37);
            btn_back.TabIndex = 9;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(12, 396);
            label1.Name = "label1";
            label1.Size = new Size(638, 189);
            label1.TabIndex = 14;
            label1.Text = resources.GetString("label1.Text");
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 6F);
            lbl_1.Location = new Point(34, 61);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(256, 315);
            lbl_1.TabIndex = 15;
            lbl_1.Text = resources.GetString("lbl_1.Text");
            // 
            // borscht_img
            // 
            borscht_img.Anchor = AnchorStyles.None;
            borscht_img.BackgroundImageLayout = ImageLayout.Stretch;
            borscht_img.Image = (Image)resources.GetObject("borscht_img.Image");
            borscht_img.Location = new Point(642, 61);
            borscht_img.Name = "borscht_img";
            borscht_img.Size = new Size(324, 315);
            borscht_img.SizeMode = PictureBoxSizeMode.StretchImage;
            borscht_img.TabIndex = 16;
            borscht_img.TabStop = false;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(192, 255, 192);
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(409, 26);
            label4.Name = "label4";
            label4.Size = new Size(155, 54);
            label4.TabIndex = 17;
            label4.Text = "Borscht";
            // 
            // Borscht_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label4);
            Controls.Add(borscht_img);
            Controls.Add(lbl_1);
            Controls.Add(label1);
            Controls.Add(btn_back);
            ForeColor = Color.Black;
            Name = "Borscht_Form";
            Text = "Yummly";
            ((System.ComponentModel.ISupportInitialize)borscht_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_back;
        private Label label1;
        private Label lbl_1;
        private PictureBox borscht_img;
        private Label label4;
    }
}
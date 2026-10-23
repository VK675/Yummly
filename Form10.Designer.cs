namespace Yummly
{
    partial class Francezinha_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Francezinha_Form));
            btn_back = new Button();
            Francezinha_img = new PictureBox();
            lbl_Francezinha = new Label();
            lbl_3 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)Francezinha_img).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.BackColor = Color.FromArgb(192, 0, 0);
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(74, 34);
            btn_back.TabIndex = 8;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // Francezinha_img
            // 
            Francezinha_img.Anchor = AnchorStyles.None;
            Francezinha_img.BackgroundImageLayout = ImageLayout.Zoom;
            Francezinha_img.Image = (Image)resources.GetObject("Francezinha_img.Image");
            Francezinha_img.Location = new Point(25, 104);
            Francezinha_img.Name = "Francezinha_img";
            Francezinha_img.Size = new Size(291, 243);
            Francezinha_img.SizeMode = PictureBoxSizeMode.StretchImage;
            Francezinha_img.TabIndex = 9;
            Francezinha_img.TabStop = false;
            // 
            // lbl_Francezinha
            // 
            lbl_Francezinha.Anchor = AnchorStyles.None;
            lbl_Francezinha.AutoSize = true;
            lbl_Francezinha.BackColor = Color.GreenYellow;
            lbl_Francezinha.Font = new Font("Segoe UI", 17F);
            lbl_Francezinha.Location = new Point(317, 28);
            lbl_Francezinha.Name = "lbl_Francezinha";
            lbl_Francezinha.Size = new Size(197, 46);
            lbl_Francezinha.TabIndex = 10;
            lbl_Francezinha.Text = "Francezinha";
            // 
            // lbl_3
            // 
            lbl_3.Anchor = AnchorStyles.None;
            lbl_3.AutoSize = true;
            lbl_3.Font = new Font("Segoe UI", 7F);
            lbl_3.Location = new Point(12, 376);
            lbl_3.Name = "lbl_3";
            lbl_3.Size = new Size(705, 209);
            lbl_3.TabIndex = 13;
            lbl_3.Text = resources.GetString("lbl_3.Text");
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7F);
            label1.Location = new Point(532, 72);
            label1.Name = "label1";
            label1.Size = new Size(434, 247);
            label1.TabIndex = 14;
            label1.Text = resources.GetString("label1.Text");
            // 
            // Francezinha_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label1);
            Controls.Add(lbl_3);
            Controls.Add(lbl_Francezinha);
            Controls.Add(Francezinha_img);
            Controls.Add(btn_back);
            Name = "Francezinha_Form";
            Text = "Yummly";
            ((System.ComponentModel.ISupportInitialize)Francezinha_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_back;
        private PictureBox Francezinha_img;
        private Label lbl_Francezinha;
        private Label lbl_3;
        private Label label1;
    }
}
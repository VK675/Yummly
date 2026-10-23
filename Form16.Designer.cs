namespace Yummly
{
    partial class Olivie_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Olivie_Form));
            btn_exit = new Button();
            lbl_1 = new Label();
            label1 = new Label();
            olivie_img = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)olivie_img).BeginInit();
            SuspendLayout();
            // 
            // btn_exit
            // 
            btn_exit.BackColor = Color.Firebrick;
            btn_exit.ForeColor = SystemColors.ControlText;
            btn_exit.Location = new Point(12, 12);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(88, 38);
            btn_exit.TabIndex = 1;
            btn_exit.Text = "<-";
            btn_exit.UseVisualStyleBackColor = false;
            btn_exit.Click += btn_exit_Click;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 8F);
            lbl_1.Location = new Point(12, 354);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(621, 231);
            lbl_1.TabIndex = 17;
            lbl_1.Text = resources.GetString("lbl_1.Text");
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(648, 39);
            label1.Name = "label1";
            label1.Size = new Size(318, 357);
            label1.TabIndex = 18;
            label1.Text = resources.GetString("label1.Text");
            // 
            // olivie_img
            // 
            olivie_img.Anchor = AnchorStyles.None;
            olivie_img.BackgroundImageLayout = ImageLayout.Stretch;
            olivie_img.Image = (Image)resources.GetObject("olivie_img.Image");
            olivie_img.Location = new Point(12, 71);
            olivie_img.Name = "olivie_img";
            olivie_img.Size = new Size(295, 262);
            olivie_img.SizeMode = PictureBoxSizeMode.StretchImage;
            olivie_img.TabIndex = 19;
            olivie_img.TabStop = false;
            // 
            // Olivie_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(olivie_img);
            Controls.Add(label1);
            Controls.Add(lbl_1);
            Controls.Add(btn_exit);
            Name = "Olivie_Form";
            Text = "Form16";
            ((System.ComponentModel.ISupportInitialize)olivie_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_exit;
        private Label lbl_1;
        private Label label1;
        private PictureBox olivie_img;
    }
}
namespace Yummly
{
    partial class Pelmeni_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pelmeni_Form));
            btn_exit = new Button();
            Pelmeni_img = new PictureBox();
            lbl_1 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)Pelmeni_img).BeginInit();
            SuspendLayout();
            // 
            // btn_exit
            // 
            btn_exit.BackColor = Color.Firebrick;
            btn_exit.ForeColor = SystemColors.ControlText;
            btn_exit.Location = new Point(22, 12);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(88, 38);
            btn_exit.TabIndex = 1;
            btn_exit.Text = "<-";
            btn_exit.UseVisualStyleBackColor = false;
            btn_exit.Click += btn_exit_Click;
            // 
            // Pelmeni_img
            // 
            Pelmeni_img.Anchor = AnchorStyles.None;
            Pelmeni_img.BackgroundImageLayout = ImageLayout.Stretch;
            Pelmeni_img.Image = (Image)resources.GetObject("Pelmeni_img.Image");
            Pelmeni_img.Location = new Point(31, 76);
            Pelmeni_img.Name = "Pelmeni_img";
            Pelmeni_img.Size = new Size(326, 274);
            Pelmeni_img.SizeMode = PictureBoxSizeMode.StretchImage;
            Pelmeni_img.TabIndex = 2;
            Pelmeni_img.TabStop = false;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 7F);
            lbl_1.Location = new Point(633, 27);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(357, 323);
            lbl_1.TabIndex = 16;
            lbl_1.Text = "Massa:\r\n\r\n500 g de farinha de trigo\r\n\r\n1 ovo\r\n\r\n200 ml de água\r\n\r\nSal a gosto\r\n\r\nRecheio:\r\n\r\n300 g de carne moída (mistura de carne de vaca e porco)\r\n\r\n1 cebola picada\r\n\r\nSal e pimenta a gosto";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7F);
            label1.Location = new Point(12, 399);
            label1.Name = "label1";
            label1.Size = new Size(868, 171);
            label1.TabIndex = 17;
            label1.Text = resources.GetString("label1.Text");
            // 
            // Pelmeni_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label1);
            Controls.Add(lbl_1);
            Controls.Add(Pelmeni_img);
            Controls.Add(btn_exit);
            Name = "Pelmeni_Form";
            Text = "Yummly";
            ((System.ComponentModel.ISupportInitialize)Pelmeni_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_exit;
        private PictureBox Pelmeni_img;
        private Label lbl_1;
        private Label label1;
    }
}
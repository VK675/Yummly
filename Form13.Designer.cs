namespace Yummly
{
    partial class Carbonara_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Carbonara_Form));
            lbl_Carbonara = new Label();
            btn_back = new Button();
            Pasta_pict = new PictureBox();
            lbl_1 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)Pasta_pict).BeginInit();
            SuspendLayout();
            // 
            // lbl_Carbonara
            // 
            lbl_Carbonara.Anchor = AnchorStyles.None;
            lbl_Carbonara.AutoSize = true;
            lbl_Carbonara.BackColor = Color.FromArgb(192, 255, 192);
            lbl_Carbonara.Font = new Font("Segoe UI", 19F);
            lbl_Carbonara.Location = new Point(329, 9);
            lbl_Carbonara.Name = "lbl_Carbonara";
            lbl_Carbonara.Size = new Size(292, 51);
            lbl_Carbonara.TabIndex = 7;
            lbl_Carbonara.Text = "Pasta Carbonara";
            // 
            // btn_back
            // 
            btn_back.Anchor = AnchorStyles.None;
            btn_back.BackColor = Color.Brown;
            btn_back.Location = new Point(12, 9);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(89, 37);
            btn_back.TabIndex = 8;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // Pasta_pict
            // 
            Pasta_pict.Anchor = AnchorStyles.None;
            Pasta_pict.Image = (Image)resources.GetObject("Pasta_pict.Image");
            Pasta_pict.Location = new Point(670, 41);
            Pasta_pict.Name = "Pasta_pict";
            Pasta_pict.Size = new Size(296, 280);
            Pasta_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            Pasta_pict.TabIndex = 9;
            Pasta_pict.TabStop = false;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 8F);
            lbl_1.Location = new Point(12, 333);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(903, 252);
            lbl_1.TabIndex = 12;
            lbl_1.Text = resources.GetString("lbl_1.Text");
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(12, 60);
            label1.Name = "label1";
            label1.Size = new Size(337, 231);
            label1.TabIndex = 13;
            label1.Text = "Ingredientes:\r\n\r\n400 g de espaguete\r\n\r\n150 g de pancetta ou guanciale (bacon italiano)\r\n\r\n3 ovos\r\n\r\n50 g de queijo parmesão ralado\r\n\r\nSal e pimenta-do-reino a gosto";
            // 
            // Carbonara_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label1);
            Controls.Add(lbl_1);
            Controls.Add(Pasta_pict);
            Controls.Add(btn_back);
            Controls.Add(lbl_Carbonara);
            Name = "Carbonara_Form";
            Text = "Form13";
            ((System.ComponentModel.ISupportInitialize)Pasta_pict).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Carbonara;
        private Button btn_back;
        private PictureBox Pasta_pict;
        private Label lbl_1;
        private Label label1;
    }
}
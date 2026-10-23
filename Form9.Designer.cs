namespace Yummly
{
    partial class Caldo_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Caldo_Form));
            btn_back = new Button();
            CaldoVerde_img = new PictureBox();
            lbl_Caldo = new Label();
            lbl_1 = new Label();
            lbl_2 = new Label();
            ((System.ComponentModel.ISupportInitialize)CaldoVerde_img).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.BackColor = Color.FromArgb(192, 0, 0);
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(87, 39);
            btn_back.TabIndex = 8;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // CaldoVerde_img
            // 
            CaldoVerde_img.Anchor = AnchorStyles.None;
            CaldoVerde_img.Image = (Image)resources.GetObject("CaldoVerde_img.Image");
            CaldoVerde_img.Location = new Point(12, 110);
            CaldoVerde_img.Name = "CaldoVerde_img";
            CaldoVerde_img.Size = new Size(303, 208);
            CaldoVerde_img.SizeMode = PictureBoxSizeMode.StretchImage;
            CaldoVerde_img.TabIndex = 9;
            CaldoVerde_img.TabStop = false;
            // 
            // lbl_Caldo
            // 
            lbl_Caldo.Anchor = AnchorStyles.None;
            lbl_Caldo.AutoSize = true;
            lbl_Caldo.BackColor = Color.GreenYellow;
            lbl_Caldo.Font = new Font("Segoe UI", 17F);
            lbl_Caldo.Location = new Point(348, 38);
            lbl_Caldo.Name = "lbl_Caldo";
            lbl_Caldo.Size = new Size(202, 46);
            lbl_Caldo.TabIndex = 10;
            lbl_Caldo.Text = "Caldo Verde";
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 8F);
            lbl_1.Location = new Point(625, 22);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(341, 315);
            lbl_1.TabIndex = 11;
            lbl_1.Text = resources.GetString("lbl_1.Text");
            // 
            // lbl_2
            // 
            lbl_2.Anchor = AnchorStyles.None;
            lbl_2.AutoSize = true;
            lbl_2.Font = new Font("Segoe UI", 7F);
            lbl_2.Location = new Point(12, 349);
            lbl_2.Name = "lbl_2";
            lbl_2.Size = new Size(702, 209);
            lbl_2.TabIndex = 12;
            lbl_2.Text = resources.GetString("lbl_2.Text");
            // 
            // Caldo_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(978, 578);
            Controls.Add(lbl_2);
            Controls.Add(lbl_1);
            Controls.Add(lbl_Caldo);
            Controls.Add(CaldoVerde_img);
            Controls.Add(btn_back);
            Name = "Caldo_Form";
            Text = "Form9";
            Load += Caldo_Form_Load;
            ((System.ComponentModel.ISupportInitialize)CaldoVerde_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_back;
        private PictureBox CaldoVerde_img;
        private Label lbl_Caldo;
        private Label lbl_1;
        private Label lbl_2;
    }
}
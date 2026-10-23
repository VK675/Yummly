namespace Yummly
{
    partial class Bacalhau_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bacalhau_Form));
            btn_back = new Button();
            bacalhau_img = new PictureBox();
            lbl_1 = new Label();
            lbl_2 = new Label();
            lbl_3 = new Label();
            lbl_Caldo = new Label();
            ((System.ComponentModel.ISupportInitialize)bacalhau_img).BeginInit();
            SuspendLayout();
            // 
            // btn_back
            // 
            btn_back.BackColor = Color.FromArgb(192, 0, 0);
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(84, 36);
            btn_back.TabIndex = 8;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // bacalhau_img
            // 
            bacalhau_img.Anchor = AnchorStyles.None;
            bacalhau_img.BackgroundImage = (Image)resources.GetObject("bacalhau_img.BackgroundImage");
            bacalhau_img.BackgroundImageLayout = ImageLayout.Center;
            bacalhau_img.ErrorImage = (Image)resources.GetObject("bacalhau_img.ErrorImage");
            bacalhau_img.Image = (Image)resources.GetObject("bacalhau_img.Image");
            bacalhau_img.Location = new Point(12, 69);
            bacalhau_img.Name = "bacalhau_img";
            bacalhau_img.Size = new Size(307, 289);
            bacalhau_img.SizeMode = PictureBoxSizeMode.StretchImage;
            bacalhau_img.TabIndex = 9;
            bacalhau_img.TabStop = false;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_1.Location = new Point(353, 69);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(163, 273);
            lbl_1.TabIndex = 10;
            lbl_1.Text = "Ingredientes:\r\n\r\n400 g de bacalhau \r\ndessalgado e desfiado\r\n\r\n4 batatas médias\r\n\r\n1 cebola grande\r\n\r\n3 dentes de alho\r\n\r\n6 ovos\r\n\r\n";
            lbl_1.Click += label1_Click;
            // 
            // lbl_2
            // 
            lbl_2.Anchor = AnchorStyles.None;
            lbl_2.AutoSize = true;
            lbl_2.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_2.Location = new Point(12, 361);
            lbl_2.Name = "lbl_2";
            lbl_2.Size = new Size(612, 210);
            lbl_2.TabIndex = 11;
            lbl_2.Text = resources.GetString("lbl_2.Text");
            // 
            // lbl_3
            // 
            lbl_3.Anchor = AnchorStyles.None;
            lbl_3.AutoSize = true;
            lbl_3.Location = new Point(590, 133);
            lbl_3.Name = "lbl_3";
            lbl_3.Size = new Size(248, 175);
            lbl_3.TabIndex = 12;
            lbl_3.Text = "Azeite de oliva\r\n\r\nSalsa picada\r\n\r\nAzeitonas pretas para decorar\r\n\r\nSal e pimenta a gosto";
            // 
            // lbl_Caldo
            // 
            lbl_Caldo.Anchor = AnchorStyles.None;
            lbl_Caldo.AutoSize = true;
            lbl_Caldo.BackColor = Color.GreenYellow;
            lbl_Caldo.Font = new Font("Segoe UI", 17F);
            lbl_Caldo.Location = new Point(580, 29);
            lbl_Caldo.Name = "lbl_Caldo";
            lbl_Caldo.Size = new Size(249, 46);
            lbl_Caldo.TabIndex = 13;
            lbl_Caldo.Text = "Bacalhau à Brás";
            // 
            // Bacalhau_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(850, 580);
            Controls.Add(lbl_Caldo);
            Controls.Add(lbl_3);
            Controls.Add(lbl_2);
            Controls.Add(lbl_1);
            Controls.Add(bacalhau_img);
            Controls.Add(btn_back);
            Name = "Bacalhau_Form";
            Text = "Form8";
            ((System.ComponentModel.ISupportInitialize)bacalhau_img).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_back;
        private PictureBox bacalhau_img;
        private Label lbl_1;
        private Label lbl_2;
        private Label lbl_3;
        private Label lbl_Caldo;
    }
}
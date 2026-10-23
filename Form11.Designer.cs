namespace Yummly
{
    partial class Tiramisu_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tiramisu_Form));
            Tiramisu_pict = new PictureBox();
            label1 = new Label();
            btn_back = new Button();
            lbl_1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)Tiramisu_pict).BeginInit();
            SuspendLayout();
            // 
            // Tiramisu_pict
            // 
            Tiramisu_pict.Anchor = AnchorStyles.None;
            Tiramisu_pict.Image = (Image)resources.GetObject("Tiramisu_pict.Image");
            Tiramisu_pict.Location = new Point(21, 62);
            Tiramisu_pict.Name = "Tiramisu_pict";
            Tiramisu_pict.Size = new Size(265, 257);
            Tiramisu_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            Tiramisu_pict.TabIndex = 1;
            Tiramisu_pict.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(192, 255, 192);
            label1.Font = new Font("Segoe UI", 19F);
            label1.Location = new Point(397, 22);
            label1.Name = "label1";
            label1.Size = new Size(163, 51);
            label1.TabIndex = 5;
            label1.Text = "Tiramisu";
            // 
            // btn_back
            // 
            btn_back.Anchor = AnchorStyles.None;
            btn_back.BackColor = Color.Brown;
            btn_back.Location = new Point(21, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(73, 34);
            btn_back.TabIndex = 8;
            btn_back.Text = "<-";
            btn_back.UseVisualStyleBackColor = false;
            btn_back.Click += btn_back_Click;
            // 
            // lbl_1
            // 
            lbl_1.Anchor = AnchorStyles.None;
            lbl_1.AutoSize = true;
            lbl_1.Font = new Font("Segoe UI", 8F);
            lbl_1.Location = new Point(664, 62);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(260, 273);
            lbl_1.TabIndex = 12;
            lbl_1.Text = "Ingredientes:\r\n\r\n250 g de mascarpone\r\n\r\n3 ovos\r\n\r\n100 g de açúcar\r\n\r\n200 ml de café forte\r\n\r\nBiscoitos tipo savoiardi (ladyfingers)\r\n\r\nCacau em pó para polvilhar";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7F);
            label2.Location = new Point(41, 338);
            label2.Name = "label2";
            label2.Size = new Size(672, 247);
            label2.TabIndex = 13;
            label2.Text = resources.GetString("label2.Text");
            // 
            // Tiramisu_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label2);
            Controls.Add(lbl_1);
            Controls.Add(btn_back);
            Controls.Add(label1);
            Controls.Add(Tiramisu_pict);
            Name = "Tiramisu_Form";
            Text = "Yummly";
            ((System.ComponentModel.ISupportInitialize)Tiramisu_pict).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Tiramisu_pict;
        private Label label1;
        private Button btn_back;
        private Label lbl_1;
        private Label label2;
    }
}
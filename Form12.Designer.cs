namespace Yummly
{
    partial class Pizza_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pizza_Form));
            pizza_pict = new PictureBox();
            lbl_Pizza = new Label();
            btn_back = new Button();
            lbl_1 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pizza_pict).BeginInit();
            SuspendLayout();
            // 
            // pizza_pict
            // 
            pizza_pict.Anchor = AnchorStyles.None;
            pizza_pict.Image = (Image)resources.GetObject("pizza_pict.Image");
            pizza_pict.Location = new Point(12, 76);
            pizza_pict.Name = "pizza_pict";
            pizza_pict.Size = new Size(250, 250);
            pizza_pict.SizeMode = PictureBoxSizeMode.StretchImage;
            pizza_pict.TabIndex = 2;
            pizza_pict.TabStop = false;
            // 
            // lbl_Pizza
            // 
            lbl_Pizza.Anchor = AnchorStyles.None;
            lbl_Pizza.AutoSize = true;
            lbl_Pizza.BackColor = Color.FromArgb(192, 255, 192);
            lbl_Pizza.Font = new Font("Segoe UI", 19F);
            lbl_Pizza.Location = new Point(370, 12);
            lbl_Pizza.Name = "lbl_Pizza";
            lbl_Pizza.Size = new Size(276, 51);
            lbl_Pizza.TabIndex = 6;
            lbl_Pizza.Text = "Pizza Margarita";
            // 
            // btn_back
            // 
            btn_back.Anchor = AnchorStyles.None;
            btn_back.BackColor = Color.Brown;
            btn_back.Location = new Point(12, 12);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(82, 37);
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
            lbl_1.Location = new Point(691, 95);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(265, 231);
            lbl_1.TabIndex = 12;
            lbl_1.Text = "Ingredientes:\r\n\r\n250 g de massa de pizza\r\n\r\n150 g de molho de tomate\r\n\r\n150 g de mussarela fatiada\r\n\r\nAlgumas folhas de manjericão fresco\r\n\r\nAzeite de oliva";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(39, 354);
            label1.Name = "label1";
            label1.Size = new Size(698, 231);
            label1.TabIndex = 13;
            label1.Text = resources.GetString("label1.Text");
            // 
            // Pizza_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(label1);
            Controls.Add(lbl_1);
            Controls.Add(btn_back);
            Controls.Add(lbl_Pizza);
            Controls.Add(pizza_pict);
            Name = "Pizza_Form";
            Text = "Yummly";
            ((System.ComponentModel.ISupportInitialize)pizza_pict).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pizza_pict;
        private Label lbl_Pizza;
        private Button btn_back;
        private Label lbl_1;
        private Label label1;
    }
}
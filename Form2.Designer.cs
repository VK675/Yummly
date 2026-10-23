namespace Yummly
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            Lbl_1 = new Label();
            btn_Form2 = new Button();
            SuspendLayout();
            // 
            // Lbl_1
            // 
            Lbl_1.Anchor = AnchorStyles.None;
            Lbl_1.AutoSize = true;
            Lbl_1.BackColor = Color.MistyRose;
            Lbl_1.Font = new Font("Sylfaen", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_1.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            Lbl_1.Location = new Point(235, 79);
            Lbl_1.Name = "Lbl_1";
            Lbl_1.Padding = new Padding(40);
            Lbl_1.RightToLeft = RightToLeft.Yes;
            Lbl_1.Size = new Size(525, 184);
            Lbl_1.TabIndex = 0;
            Lbl_1.Text = "Bem Vindo ao Yummly!\r\nClick next para autorizar \r\n";
            Lbl_1.TextAlign = ContentAlignment.TopCenter;
            Lbl_1.Click += label1_Click;
            // 
            // btn_Form2
            // 
            btn_Form2.Anchor = AnchorStyles.None;
            btn_Form2.BackColor = Color.FromArgb(0, 192, 0);
            btn_Form2.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Form2.ForeColor = SystemColors.ActiveCaptionText;
            btn_Form2.Location = new Point(388, 454);
            btn_Form2.Name = "btn_Form2";
            btn_Form2.Size = new Size(237, 86);
            btn_Form2.TabIndex = 1;
            btn_Form2.Text = "NEXT";
            btn_Form2.UseVisualStyleBackColor = false;
            btn_Form2.Click += label1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(btn_Form2);
            Controls.Add(Lbl_1);
            Name = "Form2";
            Text = "Yummly";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label Lbl_1;
        private Button btn_Form2;
    }
}
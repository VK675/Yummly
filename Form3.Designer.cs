namespace Yummly
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            sqlDataAdapter1 = new Microsoft.Data.SqlClient.SqlDataAdapter();
            label1 = new Label();
            Lbl_2 = new Label();
            txtBox_1 = new TextBox();
            txtBox_2 = new TextBox();
            btn_1 = new Button();
            btn_2 = new Button();
            Lbl_3 = new Label();
            ChBox_1 = new CheckBox();
            txtBox_3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(97, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(164, 164);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.None;
            pictureBox2.Image = Properties.Resources.lock_10613671;
            pictureBox2.Location = new Point(97, 293);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(164, 164);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(489, 51);
            label1.Name = "label1";
            label1.Size = new Size(147, 38);
            label1.TabIndex = 5;
            label1.Text = "UserName";
            // 
            // Lbl_2
            // 
            Lbl_2.Anchor = AnchorStyles.None;
            Lbl_2.AutoSize = true;
            Lbl_2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_2.Location = new Point(504, 240);
            Lbl_2.Name = "Lbl_2";
            Lbl_2.Size = new Size(132, 38);
            Lbl_2.TabIndex = 6;
            Lbl_2.Text = "Password";
            // 
            // txtBox_1
            // 
            txtBox_1.Anchor = AnchorStyles.None;
            txtBox_1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBox_1.Location = new Point(291, 116);
            txtBox_1.Name = "txtBox_1";
            txtBox_1.Size = new Size(614, 39);
            txtBox_1.TabIndex = 7;
            txtBox_1.TextChanged += txtBox_1_TextChanged;
            txtBox_1.Enter += txtBox_1_Enter;
            txtBox_1.Leave += txtBox_1_Leave;
            // 
            // txtBox_2
            // 
            txtBox_2.Anchor = AnchorStyles.None;
            txtBox_2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBox_2.Location = new Point(274, 310);
            txtBox_2.Name = "txtBox_2";
            txtBox_2.Size = new Size(614, 39);
            txtBox_2.TabIndex = 8;
            txtBox_2.UseSystemPasswordChar = true;
            txtBox_2.TextChanged += txtBox_2_TextChanged;
            txtBox_2.Enter += txtBox_2_Enter;
            txtBox_2.Leave += txtBox_2_Leave;
            // 
            // btn_1
            // 
            btn_1.Anchor = AnchorStyles.None;
            btn_1.BackColor = Color.LimeGreen;
            btn_1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_1.Location = new Point(635, 501);
            btn_1.Name = "btn_1";
            btn_1.Size = new Size(189, 46);
            btn_1.TabIndex = 9;
            btn_1.Text = "Register";
            btn_1.UseVisualStyleBackColor = false;
            btn_1.Click += buttonRegister_Click;
            // 
            // btn_2
            // 
            btn_2.Anchor = AnchorStyles.None;
            btn_2.BackColor = Color.Firebrick;
            btn_2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_2.Location = new Point(274, 501);
            btn_2.Name = "btn_2";
            btn_2.Size = new Size(154, 46);
            btn_2.TabIndex = 10;
            btn_2.Text = "Cancel";
            btn_2.UseVisualStyleBackColor = false;
            btn_2.Click += button1_Click;
            // 
            // Lbl_3
            // 
            Lbl_3.Anchor = AnchorStyles.None;
            Lbl_3.AutoSize = true;
            Lbl_3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_3.Location = new Point(477, 364);
            Lbl_3.Name = "Lbl_3";
            Lbl_3.Size = new Size(204, 32);
            Lbl_3.TabIndex = 11;
            Lbl_3.Text = "Confirm Password";
            // 
            // ChBox_1
            // 
            ChBox_1.Anchor = AnchorStyles.None;
            ChBox_1.AutoSize = true;
            ChBox_1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChBox_1.Location = new Point(771, 375);
            ChBox_1.Margin = new Padding(1);
            ChBox_1.Name = "ChBox_1";
            ChBox_1.Size = new Size(87, 32);
            ChBox_1.TabIndex = 13;
            ChBox_1.Text = "check";
            ChBox_1.UseVisualStyleBackColor = true;
            ChBox_1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // txtBox_3
            // 
            txtBox_3.Anchor = AnchorStyles.None;
            txtBox_3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBox_3.Location = new Point(274, 427);
            txtBox_3.Name = "txtBox_3";
            txtBox_3.Size = new Size(614, 39);
            txtBox_3.TabIndex = 14;
            txtBox_3.UseSystemPasswordChar = true;
            txtBox_3.Enter += txtBox_3_Enter;
            txtBox_3.Leave += txtBox_3_Leave;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(txtBox_3);
            Controls.Add(ChBox_1);
            Controls.Add(Lbl_3);
            Controls.Add(btn_2);
            Controls.Add(btn_1);
            Controls.Add(txtBox_2);
            Controls.Add(txtBox_1);
            Controls.Add(Lbl_2);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form3";
            Text = "Yummly";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Microsoft.Data.SqlClient.SqlDataAdapter sqlDataAdapter1;
        private Label label1;
        private Label Lbl_2;
        private TextBox txtBox_1;
        private TextBox txtBox_2;
        private Button btn_1;
        private Button btn_2;
        private Label Lbl_3;
        private CheckBox ChBox_1;
        private TextBox txtBox_3;
    }
}
namespace Yummly
{
    partial class DataBaseList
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
            listBox_Ficheiro = new ListBox();
            btnDelete = new Button();
            btnFind = new Button();
            txtPesquisa = new TextBox();
            label1 = new Label();
            lbl_2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // listBox_Ficheiro
            // 
            listBox_Ficheiro.Anchor = AnchorStyles.None;
            listBox_Ficheiro.FormattingEnabled = true;
            listBox_Ficheiro.ItemHeight = 25;
            listBox_Ficheiro.Location = new Point(265, 205);
            listBox_Ficheiro.Name = "listBox_Ficheiro";
            listBox_Ficheiro.Size = new Size(460, 254);
            listBox_Ficheiro.TabIndex = 1;
            listBox_Ficheiro.SelectedIndexChanged += listBox_Ficheiro_SelectedIndexChanged;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.None;
            btnDelete.BackColor = Color.RosyBrown;
            btnDelete.Location = new Point(60, 497);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(206, 67);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "CLICK TO DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btn_delete_Click;
            // 
            // btnFind
            // 
            btnFind.Anchor = AnchorStyles.None;
            btnFind.BackColor = Color.GreenYellow;
            btnFind.Location = new Point(691, 497);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(238, 67);
            btnFind.TabIndex = 3;
            btnFind.Text = "CLICK TO FIND";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btn_search_Click;
            // 
            // txtPesquisa
            // 
            txtPesquisa.Anchor = AnchorStyles.None;
            txtPesquisa.Location = new Point(338, 157);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new Size(318, 31);
            txtPesquisa.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(350, 9);
            label1.Name = "label1";
            label1.Size = new Size(306, 54);
            label1.TabIndex = 5;
            label1.Text = "Base de Dados";
            // 
            // lbl_2
            // 
            lbl_2.Anchor = AnchorStyles.None;
            lbl_2.AutoSize = true;
            lbl_2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_2.Location = new Point(366, 110);
            lbl_2.Name = "lbl_2";
            lbl_2.Size = new Size(271, 38);
            lbl_2.TabIndex = 6;
            lbl_2.Text = "Pesquisa o utilizador";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.GreenYellow;
            button1.Location = new Point(820, 23);
            button1.Name = "button1";
            button1.Size = new Size(121, 67);
            button1.TabIndex = 7;
            button1.Text = "Next";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // DataBaseList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(978, 594);
            Controls.Add(button1);
            Controls.Add(lbl_2);
            Controls.Add(label1);
            Controls.Add(txtPesquisa);
            Controls.Add(btnFind);
            Controls.Add(btnDelete);
            Controls.Add(listBox_Ficheiro);
            Name = "DataBaseList";
            Text = "DataBaseList";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox listBox_Ficheiro;
        private Button btnDelete;
        private Button btnFind;
        private TextBox txtPesquisa;
        private Label label1;
        private Label lbl_2;
        private Button button1;
    }
}
namespace Yummly
{
    partial class RecipeForm : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTopBar = new Panel();
            lblTitle = new Label();
            panelMain = new Panel();
            panelLeft = new Panel();
            lblSectionAdd = new Label();
            panelDividerAdd = new Panel();
            lblTittleLabel = new Label();
            txtTittle = new TextBox();
            lblRecipeLabel = new Label();
            txtRecipe = new TextBox();
            btnAdd = new Button();
            btnClear = new Button();
            panelRight = new Panel();
            lblSectionList = new Label();
            panelDividerList = new Panel();
            lstRecipes = new ListBox();
            btnDelete = new Button();
            lblPreviewLabel = new Label();
            txtPreview = new TextBox();
            btnEdit = new Button();
            panelTopBar.SuspendLayout();
            panelMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelTopBar
            // 
            panelTopBar.Anchor = AnchorStyles.None;
            panelTopBar.BackColor = Color.FromArgb(18, 18, 18);
            panelTopBar.Controls.Add(lblTitle);
            panelTopBar.Location = new Point(0, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(1000, 56);
            panelTopBar.TabIndex = 1;
            panelTopBar.Paint += panelTopBar_Paint_1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(230, 160, 60);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = " Adicionar Receita";
            // 
            // panelMain
            // 
            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelMain.BackColor = Color.FromArgb(22, 22, 22);
            panelMain.Controls.Add(panelLeft);
            panelMain.Controls.Add(panelRight);
            panelMain.Location = new Point(0, 62);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1000, 528);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelLeft
            // 
            panelLeft.Anchor = AnchorStyles.None;
            panelLeft.BackColor = Color.FromArgb(30, 30, 30);
            panelLeft.Controls.Add(lblSectionAdd);
            panelLeft.Controls.Add(panelDividerAdd);
            panelLeft.Controls.Add(lblTittleLabel);
            panelLeft.Controls.Add(txtTittle);
            panelLeft.Controls.Add(lblRecipeLabel);
            panelLeft.Controls.Add(txtRecipe);
            panelLeft.Controls.Add(btnAdd);
            panelLeft.Controls.Add(btnClear);
            panelLeft.Location = new Point(10, -21);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(470, 514);
            panelLeft.TabIndex = 0;
            panelLeft.Paint += panelLeft_Paint;
            // 
            // lblSectionAdd
            // 
            lblSectionAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSectionAdd.ForeColor = Color.FromArgb(230, 160, 60);
            lblSectionAdd.Location = new Point(20, 23);
            lblSectionAdd.Name = "lblSectionAdd";
            lblSectionAdd.Size = new Size(300, 20);
            lblSectionAdd.TabIndex = 0;
            lblSectionAdd.Text = "NOVA RECEITA";
            // 
            // panelDividerAdd
            // 
            panelDividerAdd.BackColor = Color.FromArgb(60, 60, 60);
            panelDividerAdd.Location = new Point(20, 42);
            panelDividerAdd.Name = "panelDividerAdd";
            panelDividerAdd.Size = new Size(430, 1);
            panelDividerAdd.TabIndex = 1;
            // 
            // lblTittleLabel
            // 
            lblTittleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTittleLabel.ForeColor = Color.FromArgb(180, 180, 180);
            lblTittleLabel.Location = new Point(20, 58);
            lblTittleLabel.Name = "lblTittleLabel";
            lblTittleLabel.Size = new Size(200, 20);
            lblTittleLabel.TabIndex = 2;
            lblTittleLabel.Text = "Título da Receita";
            // 
            // txtTittle
            // 
            txtTittle.BackColor = Color.FromArgb(45, 45, 45);
            txtTittle.BorderStyle = BorderStyle.FixedSingle;
            txtTittle.Font = new Font("Segoe UI", 11F);
            txtTittle.ForeColor = Color.White;
            txtTittle.Location = new Point(20, 82);
            txtTittle.Name = "txtTittle";
            txtTittle.Size = new Size(430, 37);
            txtTittle.TabIndex = 3;
            // 
            // lblRecipeLabel
            // 
            lblRecipeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecipeLabel.ForeColor = Color.FromArgb(180, 180, 180);
            lblRecipeLabel.Location = new Point(20, 135);
            lblRecipeLabel.Name = "lblRecipeLabel";
            lblRecipeLabel.Size = new Size(200, 20);
            lblRecipeLabel.TabIndex = 4;
            lblRecipeLabel.Text = "Receita";
            // 
            // txtRecipe
            // 
            txtRecipe.BackColor = Color.FromArgb(45, 45, 45);
            txtRecipe.BorderStyle = BorderStyle.FixedSingle;
            txtRecipe.Font = new Font("Segoe UI", 10F);
            txtRecipe.ForeColor = Color.White;
            txtRecipe.Location = new Point(20, 160);
            txtRecipe.Multiline = true;
            txtRecipe.Name = "txtRecipe";
            txtRecipe.ScrollBars = ScrollBars.Vertical;
            txtRecipe.Size = new Size(430, 270);
            txtRecipe.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(230, 160, 60);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 450);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(206, 48);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "  Adicionar";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(55, 55, 55);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 11F);
            btnClear.ForeColor = Color.FromArgb(200, 200, 200);
            btnClear.Location = new Point(244, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(206, 48);
            btnClear.TabIndex = 7;
            btnClear.Text = "  Limpar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panelRight
            // 
            panelRight.Anchor = AnchorStyles.None;
            panelRight.BackColor = Color.FromArgb(30, 30, 30);
            panelRight.Controls.Add(btnEdit);
            panelRight.Controls.Add(lblSectionList);
            panelRight.Controls.Add(panelDividerList);
            panelRight.Controls.Add(lstRecipes);
            panelRight.Controls.Add(btnDelete);
            panelRight.Controls.Add(lblPreviewLabel);
            panelRight.Controls.Add(txtPreview);
            panelRight.Location = new Point(490, -21);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(500, 514);
            panelRight.TabIndex = 1;
            panelRight.Paint += panelRight_Paint;
            // 
            // lblSectionList
            // 
            lblSectionList.Anchor = AnchorStyles.None;
            lblSectionList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSectionList.ForeColor = Color.FromArgb(230, 160, 60);
            lblSectionList.Location = new Point(20, 16);
            lblSectionList.Name = "lblSectionList";
            lblSectionList.Size = new Size(460, 20);
            lblSectionList.TabIndex = 0;
            lblSectionList.Text = "RECEITAS ADICIONADAS";
            lblSectionList.Click += lblSectionList_Click;
            // 
            // panelDividerList
            // 
            panelDividerList.BackColor = Color.FromArgb(60, 60, 60);
            panelDividerList.Location = new Point(20, 42);
            panelDividerList.Name = "panelDividerList";
            panelDividerList.Size = new Size(460, 1);
            panelDividerList.TabIndex = 1;
            // 
            // lstRecipes
            // 
            lstRecipes.Anchor = AnchorStyles.None;
            lstRecipes.BackColor = Color.FromArgb(40, 40, 40);
            lstRecipes.BorderStyle = BorderStyle.None;
            lstRecipes.Font = new Font("Segoe UI", 10F);
            lstRecipes.ForeColor = Color.White;
            lstRecipes.ItemHeight = 28;
            lstRecipes.Location = new Point(20, 50);
            lstRecipes.Name = "lstRecipes";
            lstRecipes.Size = new Size(460, 168);
            lstRecipes.TabIndex = 2;
            lstRecipes.SelectedIndexChanged += lstRecipes_SelectedIndexChanged;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.None;
            btnDelete.BackColor = Color.FromArgb(180, 60, 60);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(20, 224);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(460, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "  Eliminar Selecionado";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblPreviewLabel
            // 
            lblPreviewLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPreviewLabel.ForeColor = Color.FromArgb(180, 180, 180);
            lblPreviewLabel.Location = new Point(20, 277);
            lblPreviewLabel.Name = "lblPreviewLabel";
            lblPreviewLabel.Size = new Size(200, 20);
            lblPreviewLabel.TabIndex = 4;
            lblPreviewLabel.Text = "Pré-visualização";
            // 
            // txtPreview
            // 
            txtPreview.Anchor = AnchorStyles.None;
            txtPreview.BackColor = Color.FromArgb(40, 40, 40);
            txtPreview.BorderStyle = BorderStyle.None;
            txtPreview.Font = new Font("Segoe UI", 10F);
            txtPreview.ForeColor = Color.FromArgb(200, 200, 200);
            txtPreview.Location = new Point(20, 309);
            txtPreview.Multiline = true;
            txtPreview.Name = "txtPreview";
            txtPreview.ReadOnly = true;
            txtPreview.ScrollBars = ScrollBars.Vertical;
            txtPreview.Size = new Size(460, 130);
            txtPreview.TabIndex = 5;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.None;
            btnEdit.BackColor = Color.DarkSalmon;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(20, 454);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(460, 40);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "  Editar Selecionado";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += button1_Click;
            // 
            // RecipeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 22);
            ClientSize = new Size(1000, 590);
            Controls.Add(panelMain);
            Controls.Add(panelTopBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RecipeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yummly — Receitas";
            Load += RecipeForm_Load;
            panelTopBar.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblSectionAdd;
        private System.Windows.Forms.Panel panelDividerAdd;
        private System.Windows.Forms.Label lblTittleLabel;
        private System.Windows.Forms.TextBox txtTittle;
        private System.Windows.Forms.Label lblRecipeLabel;
        private System.Windows.Forms.TextBox txtRecipe;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblSectionList;
        private System.Windows.Forms.Panel panelDividerList;
        private System.Windows.Forms.ListBox lstRecipes;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblPreviewLabel;
        private System.Windows.Forms.TextBox txtPreview;
        private Button btnEdit;
    }
}
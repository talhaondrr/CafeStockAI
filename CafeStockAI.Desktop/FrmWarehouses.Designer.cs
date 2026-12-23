namespace CafeStockAI.Desktop
{
    partial class FrmWarehouses
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            layout = new TableLayoutPanel();
            titleLabel = new Label();
            entry = new Panel();
            nameLabel = new Label();
            nameInput = new TextBox();
            newButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            body = new TableLayoutPanel();
            listCard = new CoffeeCard();
            listLayout = new TableLayoutPanel();
            searchInput = new TextBox();
            grid = new DataGridView();
            detailCard = new CoffeeCard();
            detailLayout = new TableLayoutPanel();
            detailTitle = new Label();
            detailSummary = new Label();
            membersGrid = new DataGridView();
            statusLabel = new Label();
            layout.SuspendLayout();
            entry.SuspendLayout();
            body.SuspendLayout();
            listCard.SuspendLayout();
            listLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            detailCard.SuspendLayout();
            detailLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)membersGrid).BeginInit();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(entry, 0, 1);
            layout.Controls.Add(body, 0, 2);
            layout.Controls.Add(statusLabel, 0, 3);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(22);
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.Size = new Size(1180, 780);
            layout.TabIndex = 0;
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.Location = new Point(25, 22);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(220, 41);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Şube Yönetimi";
            //
            // entry
            //
            entry.Controls.Add(nameLabel);
            entry.Controls.Add(nameInput);
            entry.Controls.Add(newButton);
            entry.Controls.Add(saveButton);
            entry.Controls.Add(deleteButton);
            entry.Dock = DockStyle.Fill;
            entry.Location = new Point(25, 90);
            entry.Name = "entry";
            entry.Size = new Size(1130, 110);
            entry.TabIndex = 1;
            //
            // nameLabel
            //
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(0, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(61, 19);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Şube adı";
            //
            // nameInput
            //
            nameInput.Location = new Point(0, 28);
            nameInput.MaxLength = 100;
            nameInput.Name = "nameInput";
            nameInput.PlaceholderText = "Yeni şubenin adını yazın";
            nameInput.Size = new Size(350, 25);
            nameInput.TabIndex = 1;
            //
            // newButton
            //
            newButton.BackColor = Color.FromArgb(241, 232, 218);
            newButton.FlatAppearance.BorderSize = 0;
            newButton.FlatStyle = FlatStyle.Flat;
            newButton.Location = new Point(0, 68);
            newButton.Name = "newButton";
            newButton.Size = new Size(110, 34);
            newButton.TabIndex = 2;
            newButton.Text = "Yeni şube";
            newButton.UseVisualStyleBackColor = false;
            newButton.Click += New_Click;
            //
            // saveButton
            //
            saveButton.BackColor = Color.FromArgb(112, 74, 45);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(120, 68);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(110, 34);
            saveButton.TabIndex = 3;
            saveButton.Text = "Kaydet";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += Save_Click;
            //
            // deleteButton
            //
            deleteButton.BackColor = Color.FromArgb(251, 235, 229);
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.ForeColor = Color.FromArgb(172, 67, 49);
            deleteButton.Location = new Point(240, 68);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(110, 34);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Sil";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += Delete_Click;
            //
            // body
            //
            body.ColumnCount = 2;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            body.Controls.Add(listCard, 0, 0);
            body.Controls.Add(detailCard, 1, 0);
            body.Dock = DockStyle.Fill;
            body.Location = new Point(25, 206);
            body.Name = "body";
            body.RowCount = 1;
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            body.Size = new Size(1130, 515);
            body.TabIndex = 2;
            //
            // listCard
            //
            listCard.BackColor = Color.FromArgb(255, 253, 249);
            listCard.Controls.Add(listLayout);
            listCard.Dock = DockStyle.Fill;
            listCard.Location = new Point(0, 0);
            listCard.Margin = new Padding(0, 0, 12, 0);
            listCard.Name = "listCard";
            listCard.Padding = new Padding(16);
            listCard.Size = new Size(473, 515);
            listCard.TabIndex = 0;
            //
            // listLayout
            //
            listLayout.ColumnCount = 1;
            listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            listLayout.Controls.Add(searchInput, 0, 0);
            listLayout.Controls.Add(grid, 0, 1);
            listLayout.Dock = DockStyle.Fill;
            listLayout.Location = new Point(16, 16);
            listLayout.Name = "listLayout";
            listLayout.RowCount = 2;
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            listLayout.Size = new Size(441, 483);
            listLayout.TabIndex = 0;
            //
            // searchInput
            //
            searchInput.Dock = DockStyle.Top;
            searchInput.Location = new Point(3, 3);
            searchInput.Name = "searchInput";
            searchInput.PlaceholderText = "Şube adına göre ara...";
            searchInput.Size = new Size(435, 25);
            searchInput.TabIndex = 0;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = Color.FromArgb(255, 253, 249);
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 242, 234);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(111, 94, 76);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 40;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle2.Padding = new Padding(4, 8, 4, 8);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(234, 219, 199);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(3, 49);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(435, 431);
            grid.TabIndex = 1;
            //
            // detailCard
            //
            detailCard.BackColor = Color.FromArgb(255, 253, 249);
            detailCard.Controls.Add(detailLayout);
            detailCard.Dock = DockStyle.Fill;
            detailCard.Location = new Point(485, 0);
            detailCard.Margin = new Padding(0);
            detailCard.Name = "detailCard";
            detailCard.Padding = new Padding(18);
            detailCard.Size = new Size(645, 515);
            detailCard.TabIndex = 1;
            //
            // detailLayout
            //
            detailLayout.ColumnCount = 1;
            detailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            detailLayout.Controls.Add(detailTitle, 0, 0);
            detailLayout.Controls.Add(detailSummary, 0, 1);
            detailLayout.Controls.Add(membersGrid, 0, 2);
            detailLayout.Dock = DockStyle.Fill;
            detailLayout.Location = new Point(18, 18);
            detailLayout.Name = "detailLayout";
            detailLayout.RowCount = 3;
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailLayout.Size = new Size(609, 479);
            detailLayout.TabIndex = 0;
            //
            // detailTitle
            //
            detailTitle.AutoSize = true;
            detailTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            detailTitle.Location = new Point(3, 0);
            detailTitle.Name = "detailTitle";
            detailTitle.Size = new Size(176, 28);
            detailTitle.TabIndex = 0;
            detailTitle.Text = "Şube personelleri";
            //
            // detailSummary
            //
            detailSummary.Dock = DockStyle.Fill;
            detailSummary.ForeColor = Color.FromArgb(124, 102, 80);
            detailSummary.Location = new Point(3, 42);
            detailSummary.Name = "detailSummary";
            detailSummary.Size = new Size(603, 75);
            detailSummary.TabIndex = 1;
            detailSummary.Text = "Detaylarını görmek için soldan bir şube seçin.";
            //
            // membersGrid
            //
            membersGrid.AllowUserToAddRows = false;
            membersGrid.AllowUserToDeleteRows = false;
            membersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            membersGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            membersGrid.BackgroundColor = Color.FromArgb(255, 253, 249);
            membersGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(247, 242, 234);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(111, 94, 76);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            membersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            membersGrid.ColumnHeadersHeight = 40;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle4.Padding = new Padding(3, 7, 3, 7);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(234, 219, 199);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            membersGrid.DefaultCellStyle = dataGridViewCellStyle4;
            membersGrid.Dock = DockStyle.Fill;
            membersGrid.EnableHeadersVisualStyles = false;
            membersGrid.Location = new Point(3, 120);
            membersGrid.Name = "membersGrid";
            membersGrid.ReadOnly = true;
            membersGrid.RowHeadersVisible = false;
            membersGrid.Size = new Size(603, 356);
            membersGrid.TabIndex = 2;
            //
            // statusLabel
            //
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.ForeColor = Color.FromArgb(124, 102, 80);
            statusLabel.Location = new Point(25, 724);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1130, 34);
            statusLabel.TabIndex = 3;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FrmWarehouses
            //
            AccessibleName = "Şube yönetimi";
            Appearance.ForeColor = Color.FromArgb(62, 43, 28);
            Appearance.Options.UseFont = true;
            Appearance.Options.UseForeColor = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 780);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "FrmWarehouses";
            Text = "CafeStock AI - Şube Yönetimi";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            entry.ResumeLayout(false);
            entry.PerformLayout();
            body.ResumeLayout(false);
            listCard.ResumeLayout(false);
            listLayout.ResumeLayout(false);
            listLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            detailCard.ResumeLayout(false);
            detailLayout.ResumeLayout(false);
            detailLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)membersGrid).EndInit();
            ResumeLayout(false);
        }
        private TableLayoutPanel layout,body,listLayout,detailLayout;
        private Panel entry;
        private CoffeeCard listCard,detailCard;
        private Label titleLabel,nameLabel,detailTitle,detailSummary,statusLabel;
        private TextBox nameInput,searchInput;
        private Button newButton,saveButton,deleteButton;
        private DataGridView grid,membersGrid;
    }
}

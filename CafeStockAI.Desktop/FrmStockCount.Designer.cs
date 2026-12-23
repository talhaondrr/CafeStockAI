namespace CafeStockAI.Desktop { partial class FrmStockCount {
private System.ComponentModel.IContainer components = null;
protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            imageColumn = new DataGridViewImageColumn();
            categoryInput = new ComboBox();
            categoryLabel = new Label();
            layout = new TableLayoutPanel();
            titleLabel = new Label();
            descriptionLabel = new Label();
            editor = new TableLayoutPanel();
            branchInputLabel = new Label();
            branchInput = new ComboBox();
            operatorInputLabel = new Label();
            operatorInput = new TextBox();
            actions = new FlowLayoutPanel();
            viewButton = new Button();
            startButton = new Button();
            completeButton = new Button();
            cancelButton = new Button();
            contentHost = new Panel();
            grid = new DataGridView();
            sheet = new StockSheet();
            statusLabel = new Label();
            layout.SuspendLayout();
            editor.SuspendLayout();
            actions.SuspendLayout();
            contentHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            //
            // imageColumn
            //
            imageColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.Padding = new Padding(6);
            imageColumn.DefaultCellStyle = dataGridViewCellStyle1;
            imageColumn.HeaderText = "";
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            imageColumn.Name = "imageColumn";
            imageColumn.ReadOnly = true;
            imageColumn.Width = 76;
            //
            // categoryInput
            //
            categoryInput.Dock = DockStyle.Top;
            categoryInput.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryInput.Location = new Point(693, 29);
            categoryInput.Margin = new Padding(3, 3, 16, 3);
            categoryInput.Name = "categoryInput";
            categoryInput.Size = new Size(329, 25);
            categoryInput.TabIndex = 5;
            //
            // categoryLabel
            //
            categoryLabel.AutoSize = true;
            categoryLabel.Location = new Point(693, 0);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(100, 19);
            categoryLabel.TabIndex = 4;
            categoryLabel.Text = "Kategori filtresi";
            //
            // layout
            //
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(descriptionLabel, 0, 1);
            layout.Controls.Add(editor, 0, 2);
            layout.Controls.Add(actions, 0, 3);
            layout.Controls.Add(contentHost, 0, 4);
            layout.Controls.Add(statusLabel, 0, 5);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(20);
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.Size = new Size(1084, 761);
            layout.TabIndex = 0;
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.Location = new Point(23, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(173, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Şube Sayımı";
            //
            // descriptionLabel
            //
            descriptionLabel.Dock = DockStyle.Fill;
            descriptionLabel.ForeColor = Color.FromArgb(124, 102, 80);
            descriptionLabel.Location = new Point(23, 70);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(1038, 52);
            descriptionLabel.TabIndex = 1;
            descriptionLabel.Text = "Şubeyi seçin. Her ürünün Bar ve Depo miktarını ayrı girin; toplam ve fark otomatik hesaplansın.";
            //
            // editor
            //
            editor.ColumnCount = 3;
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.Controls.Add(branchInputLabel, 0, 0);
            editor.Controls.Add(branchInput, 0, 1);
            editor.Controls.Add(operatorInputLabel, 1, 0);
            editor.Controls.Add(operatorInput, 1, 1);
            editor.Controls.Add(categoryLabel, 2, 0);
            editor.Controls.Add(categoryInput, 2, 1);
            editor.Dock = DockStyle.Fill;
            editor.Location = new Point(23, 125);
            editor.Name = "editor";
            editor.RowCount = 4;
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editor.Size = new Size(1038, 79);
            editor.TabIndex = 2;
            //
            // branchInputLabel
            //
            branchInputLabel.AutoSize = true;
            branchInputLabel.Location = new Point(3, 0);
            branchInputLabel.Name = "branchInputLabel";
            branchInputLabel.Size = new Size(96, 19);
            branchInputLabel.TabIndex = 0;
            branchInputLabel.Text = "Sayılacak şube";
            //
            // branchInput
            //
            branchInput.Dock = DockStyle.Top;
            branchInput.DropDownStyle = ComboBoxStyle.DropDownList;
            branchInput.Location = new Point(3, 29);
            branchInput.Margin = new Padding(3, 3, 16, 3);
            branchInput.Name = "branchInput";
            branchInput.Size = new Size(326, 25);
            branchInput.TabIndex = 1;
            //
            // operatorInputLabel
            //
            operatorInputLabel.AutoSize = true;
            operatorInputLabel.Location = new Point(348, 0);
            operatorInputLabel.Name = "operatorInputLabel";
            operatorInputLabel.Size = new Size(89, 19);
            operatorInputLabel.TabIndex = 2;
            operatorInputLabel.Text = "Sayımı yapan";
            //
            // operatorInput
            //
            operatorInput.Dock = DockStyle.Top;
            operatorInput.Location = new Point(348, 29);
            operatorInput.Margin = new Padding(3, 3, 16, 3);
            operatorInput.MaxLength = 160;
            operatorInput.Name = "operatorInput";
            operatorInput.Size = new Size(326, 25);
            operatorInput.TabIndex = 3;
            //
            // actions
            //
            actions.Controls.Add(viewButton);
            actions.Controls.Add(startButton);
            actions.Controls.Add(completeButton);
            actions.Controls.Add(cancelButton);
            actions.Dock = DockStyle.Fill;
            actions.Location = new Point(23, 210);
            actions.Name = "actions";
            actions.Size = new Size(1038, 44);
            actions.TabIndex = 3;
            //
            // viewButton
            //
            viewButton.BackColor = Color.FromArgb(112, 74, 45);
            viewButton.FlatStyle = FlatStyle.Flat;
            viewButton.ForeColor = Color.White;
            viewButton.Location = new Point(3, 3);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(145, 36);
            viewButton.TabIndex = 0;
            viewButton.Text = "Liste görünümü";
            viewButton.UseVisualStyleBackColor = false;
            //
            // startButton
            //
            startButton.BackColor = Color.FromArgb(112, 74, 45);
            startButton.FlatAppearance.BorderSize = 0;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.ForeColor = Color.White;
            startButton.Location = new Point(154, 3);
            startButton.Name = "startButton";
            startButton.Size = new Size(145, 36);
            startButton.TabIndex = 1;
            startButton.Text = "Sayımı başlat";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += Start_Click;
            //
            // completeButton
            //
            completeButton.BackColor = Color.FromArgb(112, 74, 45);
            completeButton.FlatAppearance.BorderSize = 0;
            completeButton.FlatStyle = FlatStyle.Flat;
            completeButton.ForeColor = Color.White;
            completeButton.Location = new Point(305, 3);
            completeButton.Name = "completeButton";
            completeButton.Size = new Size(145, 36);
            completeButton.TabIndex = 2;
            completeButton.Text = "Sayımı tamamla";
            completeButton.UseVisualStyleBackColor = false;
            completeButton.Click += Complete_Click;
            //
            // cancelButton
            //
            cancelButton.BackColor = Color.FromArgb(112, 74, 45);
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(456, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(145, 36);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Sayımı iptal et";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += Cancel_Click;
            //
            // contentHost
            //
            contentHost.Controls.Add(grid);
            contentHost.Controls.Add(sheet);
            contentHost.Dock = DockStyle.Fill;
            contentHost.Location = new Point(23, 260);
            contentHost.Name = "contentHost";
            contentHost.Size = new Size(1038, 442);
            contentHost.TabIndex = 4;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(249, 245, 238);
            grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(98, 71, 50);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { imageColumn });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(234, 219, 199);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(98, 71, 50);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle = dataGridViewCellStyle4;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(0, 0);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 68;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1038, 442);
            grid.TabIndex = 0;
            //
            // sheet
            //
            sheet.BackColor = Color.FromArgb(243, 237, 227);
            sheet.Dock = DockStyle.Fill;
            sheet.Location = new Point(0, 0);
            sheet.Name = "sheet";
            sheet.Size = new Size(1038, 442);
            sheet.TabIndex = 1;
            //
            // statusLabel
            //
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.FromArgb(124, 102, 80);
            statusLabel.Location = new Point(23, 705);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(110, 19);
            statusLabel.TabIndex = 5;
            statusLabel.Text = "Henüz kayıt yok.";
            //
            // FrmStockCount
            //
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 761);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "FrmStockCount";
            Text = "CafeStock AI - Şube Sayımı";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            editor.ResumeLayout(false);
            editor.PerformLayout();
            actions.ResumeLayout(false);
            contentHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }
        private ComboBox categoryInput; private Label categoryLabel;
private DataGridViewImageColumn imageColumn;
private StockSheet sheet;
private Button viewButton;
private Panel contentHost;
private TableLayoutPanel layout;
private Label titleLabel;
private Label descriptionLabel;
private TableLayoutPanel editor;
private FlowLayoutPanel actions;
private DataGridView grid;
private Label statusLabel;
private Label branchInputLabel;
private ComboBox branchInput;
private Label operatorInputLabel;
private TextBox operatorInput;
private Button startButton;
private Button completeButton;
private Button cancelButton;
} }

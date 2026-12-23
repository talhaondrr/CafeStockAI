namespace CafeStockAI.Desktop { partial class FrmSettings {
private System.ComponentModel.IContainer components = null;
protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            layout = new TableLayoutPanel();
            titleLabel = new Label();
            descriptionLabel = new Label();
            editor = new TableLayoutPanel();
            businessInputLabel = new Label();
            businessInput = new TextBox();
            operatorInputLabel = new Label();
            operatorInput = new TextBox();
            actions = new FlowLayoutPanel();
            saveButton = new Button();
            databaseButton = new Button();
            checkDatabaseButton = new DevExpress.XtraEditors.SimpleButton();
            grid = new DataGridView();
            statusLabel = new Label();
            layout.SuspendLayout();
            editor.SuspendLayout();
            actions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(descriptionLabel, 0, 1);
            layout.Controls.Add(editor, 0, 2);
            layout.Controls.Add(actions, 0, 3);
            layout.Controls.Add(grid, 0, 4);
            layout.Controls.Add(statusLabel, 0, 5);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(20);
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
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
            titleLabel.Size = new Size(110, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Ayarlar";
            //
            // descriptionLabel
            //
            descriptionLabel.Dock = DockStyle.Fill;
            descriptionLabel.ForeColor = Color.FromArgb(124, 102, 80);
            descriptionLabel.Location = new Point(23, 70);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(1038, 52);
            descriptionLabel.TabIndex = 1;
            descriptionLabel.Text = "İşletme bilgilerini kaydedin. Veriler bu bilgisayarda saklanır.";
            //
            // editor
            //
            editor.ColumnCount = 3;
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            editor.Controls.Add(businessInputLabel, 0, 0);
            editor.Controls.Add(businessInput, 0, 1);
            editor.Controls.Add(operatorInputLabel, 1, 0);
            editor.Controls.Add(operatorInput, 1, 1);
            editor.Dock = DockStyle.Fill;
            editor.Location = new Point(23, 125);
            editor.Name = "editor";
            editor.RowCount = 4;
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editor.Size = new Size(1038, 159);
            editor.TabIndex = 2;
            //
            // businessInputLabel
            //
            businessInputLabel.AutoSize = true;
            businessInputLabel.Location = new Point(3, 0);
            businessInputLabel.Name = "businessInputLabel";
            businessInputLabel.Size = new Size(75, 19);
            businessInputLabel.TabIndex = 0;
            businessInputLabel.Text = "İşletme adı";
            //
            // businessInput
            //
            businessInput.Dock = DockStyle.Top;
            businessInput.Location = new Point(3, 29);
            businessInput.Margin = new Padding(3, 3, 16, 3);
            businessInput.MaxLength = 160;
            businessInput.Name = "businessInput";
            businessInput.Size = new Size(326, 25);
            businessInput.TabIndex = 1;
            //
            // operatorInputLabel
            //
            operatorInputLabel.AutoSize = true;
            operatorInputLabel.Location = new Point(348, 0);
            operatorInputLabel.Name = "operatorInputLabel";
            operatorInputLabel.Size = new Size(150, 19);
            operatorInputLabel.TabIndex = 2;
            operatorInputLabel.Text = "Varsayılan sayım yapan";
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
            actions.Controls.Add(saveButton);
            actions.Controls.Add(databaseButton);
            actions.Controls.Add(checkDatabaseButton);
            actions.Dock = DockStyle.Fill;
            actions.Location = new Point(23, 290);
            actions.Name = "actions";
            actions.Size = new Size(1038, 44);
            actions.TabIndex = 3;
            //
            // saveButton
            //
            saveButton.BackColor = Color.FromArgb(112, 74, 45);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(3, 3);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(145, 36);
            saveButton.TabIndex = 0;
            saveButton.Text = "Ayarları kaydet";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += Save_Click;
            //
            // databaseButton
            //
            databaseButton.BackColor = Color.FromArgb(112, 74, 45);
            databaseButton.FlatStyle = FlatStyle.Flat;
            databaseButton.ForeColor = Color.White;
            databaseButton.Location = new Point(154, 3);
            databaseButton.Name = "databaseButton";
            databaseButton.Size = new Size(180, 36);
            databaseButton.TabIndex = 1;
            databaseButton.Text = "Veritabanı bağlantısı";
            databaseButton.UseVisualStyleBackColor = false;
            databaseButton.Click += Database_Click;
            //
            // checkDatabaseButton
            //
            checkDatabaseButton.Location = new Point(340, 3);
            checkDatabaseButton.Name = "checkDatabaseButton";
            checkDatabaseButton.Size = new Size(220, 36);
            checkDatabaseButton.TabIndex = 2;
            checkDatabaseButton.Text = "SQL bağlantısını kontrol et";
            checkDatabaseButton.Click += CheckDatabase_Click;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 245, 238);
            grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(98, 71, 50);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 219, 199);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(98, 71, 50);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle = dataGridViewCellStyle3;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(23, 340);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 34;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1038, 362);
            grid.TabIndex = 4;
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
            // FrmSettings
            //
            AccessibleName = "İşletme ayarları";
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 761);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "FrmSettings";
            Text = "CafeStock AI - Ayarlar";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            editor.ResumeLayout(false);
            editor.PerformLayout();
            actions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }
        private TableLayoutPanel layout;
private Label titleLabel;
private Label descriptionLabel;
private TableLayoutPanel editor;
private FlowLayoutPanel actions;
private DataGridView grid;
private Label statusLabel;
private Label businessInputLabel;
private TextBox businessInput;
private Label operatorInputLabel;
private TextBox operatorInput;
private DevExpress.XtraEditors.SimpleButton checkDatabaseButton;
private Button saveButton; private Button databaseButton;
} }

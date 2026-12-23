namespace CafeStockAI.Desktop
{
    partial class FrmEmployees
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            hireDateInput = new DateTimePicker();
            hireDateLabel = new Label();
            layout = new TableLayoutPanel();
            header = new Panel();
            titleLabel = new Label();
            descriptionLabel = new Label();
            summary = new FlowLayoutPanel();
            totalLabel = new Label();
            totalValue = new Label();
            branchLabel = new Label();
            branchValue = new Label();
            body = new TableLayoutPanel();
            editCard = new CoffeeCard();
            editor = new TableLayoutPanel();
            editorTitle = new Label();
            editorHint = new Label();
            nameInputLabel = new Label();
            nameInput = new TextBox();
            roleInputLabel = new Label();
            roleInput = new ComboBox();
            branchInputLabel = new Label();
            branchInput = new CheckedListBox();
            phoneInputLabel = new Label();
            phoneInput = new TextBox();
            phoneHint = new Label();
            saveButton = new Button();
            actions = new FlowLayoutPanel();
            newButton = new Button();
            deleteButton = new Button();
            listCard = new CoffeeCard();
            listLayout = new TableLayoutPanel();
            listTitle = new Label();
            searchInput = new TextBox();
            grid = new DataGridView();
            statusLabel = new Label();
            errors = new ErrorProvider(components);
            layout.SuspendLayout();
            header.SuspendLayout();
            summary.SuspendLayout();
            body.SuspendLayout();
            editCard.SuspendLayout();
            editor.SuspendLayout();
            actions.SuspendLayout();
            listCard.SuspendLayout();
            listLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
            SuspendLayout();
            //
            // hireDateInput
            //
            hireDateInput.Checked = false;
            hireDateInput.Dock = DockStyle.Top;
            hireDateInput.Format = DateTimePickerFormat.Short;
            hireDateInput.Location = new Point(3, 400);
            hireDateInput.Name = "hireDateInput";
            hireDateInput.ShowCheckBox = true;
            hireDateInput.Size = new Size(270, 25);
            hireDateInput.TabIndex = 12;
            //
            // hireDateLabel
            //
            hireDateLabel.AutoSize = true;
            hireDateLabel.Location = new Point(3, 373);
            hireDateLabel.Name = "hireDateLabel";
            hireDateLabel.Size = new Size(90, 19);
            hireDateLabel.TabIndex = 11;
            hireDateLabel.Text = "İşe giriş tarihi";
            //
            // layout
            //
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(summary, 0, 1);
            layout.Controls.Add(body, 0, 2);
            layout.Controls.Add(statusLabel, 0, 3);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(22);
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.Size = new Size(1180, 780);
            layout.TabIndex = 0;
            //
            // header
            //
            header.Controls.Add(titleLabel);
            header.Controls.Add(descriptionLabel);
            header.Dock = DockStyle.Fill;
            header.Location = new Point(25, 25);
            header.Name = "header";
            header.Size = new Size(1130, 72);
            header.TabIndex = 0;
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(262, 42);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Ekibinizi yönetin";
            //
            // descriptionLabel
            //
            descriptionLabel.AutoSize = true;
            descriptionLabel.ForeColor = Color.FromArgb(130, 111, 91);
            descriptionLabel.Location = new Point(3, 47);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(314, 19);
            descriptionLabel.TabIndex = 1;
            descriptionLabel.Text = "Personel bilgileri, görevler ve şubeler tek bir yerde.";
            //
            // summary
            //
            summary.Controls.Add(totalLabel);
            summary.Controls.Add(totalValue);
            summary.Controls.Add(branchLabel);
            summary.Controls.Add(branchValue);
            summary.Dock = DockStyle.Fill;
            summary.Location = new Point(25, 103);
            summary.Name = "summary";
            summary.Size = new Size(1130, 52);
            summary.TabIndex = 1;
            //
            // totalLabel
            //
            totalLabel.AutoSize = true;
            totalLabel.Location = new Point(0, 10);
            totalLabel.Margin = new Padding(0, 10, 12, 0);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(101, 19);
            totalLabel.TabIndex = 0;
            totalLabel.Text = "Kayıtlı personel";
            //
            // totalValue
            //
            totalValue.AutoSize = true;
            totalValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            totalValue.Location = new Point(113, 0);
            totalValue.Margin = new Padding(0, 0, 38, 0);
            totalValue.Name = "totalValue";
            totalValue.Size = new Size(30, 36);
            totalValue.TabIndex = 1;
            totalValue.Text = "0";
            //
            // branchLabel
            //
            branchLabel.AutoSize = true;
            branchLabel.Location = new Point(181, 10);
            branchLabel.Margin = new Padding(0, 10, 12, 0);
            branchLabel.Name = "branchLabel";
            branchLabel.Size = new Size(126, 19);
            branchLabel.TabIndex = 2;
            branchLabel.Text = "Personeli olan şube";
            //
            // branchValue
            //
            branchValue.AutoSize = true;
            branchValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            branchValue.Location = new Point(322, 0);
            branchValue.Name = "branchValue";
            branchValue.Size = new Size(30, 36);
            branchValue.TabIndex = 3;
            branchValue.Text = "0";
            //
            // body
            //
            body.ColumnCount = 2;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            body.Controls.Add(editCard, 0, 0);
            body.Controls.Add(listCard, 1, 0);
            body.Dock = DockStyle.Fill;
            body.Location = new Point(25, 161);
            body.Name = "body";
            body.RowCount = 1;
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            body.Size = new Size(1130, 562);
            body.TabIndex = 2;
            //
            // editCard
            //
            editCard.AutoScroll = true;
            editCard.BackColor = Color.FromArgb(255, 253, 249);
            editCard.Controls.Add(editor);
            editCard.Dock = DockStyle.Fill;
            editCard.Location = new Point(0, 0);
            editCard.Margin = new Padding(0, 0, 14, 0);
            editCard.Name = "editCard";
            editCard.Padding = new Padding(20);
            editCard.Size = new Size(316, 562);
            editCard.TabIndex = 0;
            //
            // editor
            //
            editor.ColumnCount = 1;
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editor.Controls.Add(editorTitle, 0, 0);
            editor.Controls.Add(editorHint, 0, 1);
            editor.Controls.Add(nameInputLabel, 0, 2);
            editor.Controls.Add(nameInput, 0, 3);
            editor.Controls.Add(roleInputLabel, 0, 4);
            editor.Controls.Add(roleInput, 0, 5);
            editor.Controls.Add(branchInputLabel, 0, 6);
            editor.Controls.Add(branchInput, 0, 7);
            editor.Controls.Add(phoneInputLabel, 0, 8);
            editor.Controls.Add(phoneInput, 0, 9);
            editor.Controls.Add(phoneHint, 0, 10);
            editor.Controls.Add(hireDateLabel, 0, 11);
            editor.Controls.Add(hireDateInput, 0, 12);
            editor.Controls.Add(saveButton, 0, 13);
            editor.Controls.Add(actions, 0, 14);
            editor.Dock = DockStyle.Top;
            editor.Location = new Point(20, 20);
            editor.Name = "editor";
            editor.RowCount = 15;
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            editor.Size = new Size(276, 509);
            editor.TabIndex = 0;
            //
            // editorTitle
            //
            editorTitle.AutoSize = true;
            editorTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            editorTitle.Location = new Point(3, 0);
            editorTitle.Name = "editorTitle";
            editorTitle.Size = new Size(165, 25);
            editorTitle.TabIndex = 0;
            editorTitle.Text = "Yeni personel ekle";
            //
            // editorHint
            //
            editorHint.Dock = DockStyle.Fill;
            editorHint.Font = new Font("Segoe UI", 9F);
            editorHint.ForeColor = Color.FromArgb(130, 111, 91);
            editorHint.Location = new Point(3, 26);
            editorHint.Name = "editorHint";
            editorHint.Size = new Size(270, 25);
            editorHint.TabIndex = 1;
            editorHint.Text = "Ekip üyenizin bilgilerini aşağıya yazın.";
            //
            // nameInputLabel
            //
            nameInputLabel.AutoSize = true;
            nameInputLabel.Location = new Point(3, 51);
            nameInputLabel.Name = "nameInputLabel";
            nameInputLabel.Size = new Size(76, 19);
            nameInputLabel.TabIndex = 2;
            nameInputLabel.Text = "Ad soyad *";
            //
            // nameInput
            //
            nameInput.Dock = DockStyle.Top;
            nameInput.Location = new Point(3, 78);
            nameInput.Margin = new Padding(3, 3, 16, 3);
            nameInput.MaxLength = 160;
            nameInput.Name = "nameInput";
            nameInput.PlaceholderText = "Adı ve soyadı";
            nameInput.Size = new Size(257, 25);
            nameInput.TabIndex = 3;
            //
            // roleInputLabel
            //
            roleInputLabel.AutoSize = true;
            roleInputLabel.Location = new Point(3, 109);
            roleInputLabel.Name = "roleInputLabel";
            roleInputLabel.Size = new Size(56, 19);
            roleInputLabel.TabIndex = 4;
            roleInputLabel.Text = "Görev *";
            //
            // roleInput
            //
            roleInput.Dock = DockStyle.Top;
            roleInput.DropDownStyle = ComboBoxStyle.DropDownList;
            roleInput.Items.AddRange(new object[] { "Personel", "Şube Müdürü", "Genel Müdür", "Bölge Müdürü", "İşletme Sahibi", "Süpervizör", "Depo Sorumlusu" });
            roleInput.Location = new Point(3, 136);
            roleInput.Margin = new Padding(3, 3, 16, 3);
            roleInput.Name = "roleInput";
            roleInput.Size = new Size(257, 25);
            roleInput.TabIndex = 5;
            //
            // branchInputLabel
            //
            branchInputLabel.AutoSize = true;
            branchInputLabel.Location = new Point(3, 167);
            branchInputLabel.Name = "branchInputLabel";
            branchInputLabel.Size = new Size(157, 19);
            branchInputLabel.TabIndex = 6;
            branchInputLabel.Text = "Görevli olduğu şubeler *";
            //
            // branchInput
            //
            branchInput.BorderStyle = BorderStyle.FixedSingle;
            branchInput.CheckOnClick = true;
            branchInput.Dock = DockStyle.Top;
            branchInput.IntegralHeight = false;
            branchInput.Location = new Point(3, 194);
            branchInput.Margin = new Padding(3, 3, 16, 3);
            branchInput.Name = "branchInput";
            branchInput.Size = new Size(257, 90);
            branchInput.TabIndex = 7;
            //
            // phoneInputLabel
            //
            phoneInputLabel.AutoSize = true;
            phoneInputLabel.Location = new Point(3, 291);
            phoneInputLabel.Name = "phoneInputLabel";
            phoneInputLabel.Size = new Size(52, 19);
            phoneInputLabel.TabIndex = 8;
            phoneInputLabel.Text = "Telefon";
            //
            // phoneInput
            //
            phoneInput.Dock = DockStyle.Top;
            phoneInput.Location = new Point(3, 318);
            phoneInput.Margin = new Padding(3, 3, 16, 3);
            phoneInput.MaxLength = 32;
            phoneInput.Name = "phoneInput";
            phoneInput.PlaceholderText = "0 (5xx) xxx xx xx";
            phoneInput.Size = new Size(257, 25);
            phoneInput.TabIndex = 9;
            //
            // phoneHint
            //
            phoneHint.AutoSize = true;
            phoneHint.Font = new Font("Segoe UI", 8.5F);
            phoneHint.ForeColor = Color.FromArgb(130, 111, 91);
            phoneHint.Location = new Point(3, 347);
            phoneHint.Name = "phoneHint";
            phoneHint.Size = new Size(211, 15);
            phoneHint.TabIndex = 10;
            phoneHint.Text = "Türkiye numarası • Telefon isteğe bağlı";
            //
            // saveButton
            //
            saveButton.BackColor = Color.FromArgb(112, 74, 45);
            saveButton.Cursor = Cursors.Hand;
            saveButton.Dock = DockStyle.Top;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(3, 432);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(270, 34);
            saveButton.TabIndex = 13;
            saveButton.Text = "Personeli kaydet";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += Save_Click;
            //
            // actions
            //
            actions.Controls.Add(newButton);
            actions.Controls.Add(deleteButton);
            actions.Dock = DockStyle.Fill;
            actions.Location = new Point(3, 472);
            actions.Name = "actions";
            actions.Size = new Size(270, 34);
            actions.TabIndex = 14;
            actions.WrapContents = false;
            //
            // newButton
            //
            newButton.BackColor = Color.FromArgb(241, 232, 218);
            newButton.FlatAppearance.BorderSize = 0;
            newButton.FlatStyle = FlatStyle.Flat;
            newButton.ForeColor = Color.FromArgb(98, 71, 50);
            newButton.Location = new Point(3, 3);
            newButton.Name = "newButton";
            newButton.Size = new Size(120, 32);
            newButton.TabIndex = 0;
            newButton.Text = "Yeni kayıt";
            newButton.UseVisualStyleBackColor = false;
            newButton.Click += New_Click;
            //
            // deleteButton
            //
            deleteButton.BackColor = Color.FromArgb(251, 235, 229);
            deleteButton.Enabled = false;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.ForeColor = Color.FromArgb(172, 67, 49);
            deleteButton.Location = new Point(129, 3);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(120, 32);
            deleteButton.TabIndex = 1;
            deleteButton.Text = "Personeli sil";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += Delete_Click;
            //
            // listCard
            //
            listCard.BackColor = Color.FromArgb(255, 253, 249);
            listCard.Controls.Add(listLayout);
            listCard.Dock = DockStyle.Fill;
            listCard.Location = new Point(330, 0);
            listCard.Margin = new Padding(0);
            listCard.Name = "listCard";
            listCard.Padding = new Padding(20);
            listCard.Size = new Size(800, 562);
            listCard.TabIndex = 1;
            //
            // listLayout
            //
            listLayout.ColumnCount = 1;
            listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            listLayout.Controls.Add(listTitle, 0, 0);
            listLayout.Controls.Add(searchInput, 0, 1);
            listLayout.Controls.Add(grid, 0, 2);
            listLayout.Dock = DockStyle.Fill;
            listLayout.Location = new Point(20, 20);
            listLayout.Name = "listLayout";
            listLayout.RowCount = 3;
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            listLayout.Size = new Size(760, 522);
            listLayout.TabIndex = 0;
            //
            // listTitle
            //
            listTitle.AutoSize = true;
            listTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            listTitle.Location = new Point(3, 0);
            listTitle.Name = "listTitle";
            listTitle.Size = new Size(137, 25);
            listTitle.TabIndex = 0;
            listTitle.Text = "Personel listesi";
            //
            // searchInput
            //
            searchInput.Dock = DockStyle.Top;
            searchInput.Location = new Point(3, 28);
            searchInput.MaxLength = 160;
            searchInput.Name = "searchInput";
            searchInput.PlaceholderText = "İsim, görev, şube veya telefon ile ara...";
            searchInput.Size = new Size(754, 25);
            searchInput.TabIndex = 1;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = Color.FromArgb(255, 253, 249);
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 242, 234);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(111, 94, 76);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(247, 242, 234);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(111, 94, 76);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 38;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 253, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle2.Padding = new Padding(4, 8, 4, 8);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(234, 219, 199);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(62, 43, 28);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(239, 232, 222);
            grid.Location = new Point(3, 74);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 42;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(754, 445);
            grid.TabIndex = 2;
            //
            // statusLabel
            //
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.ForeColor = Color.FromArgb(124, 102, 80);
            statusLabel.Location = new Point(25, 726);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1130, 32);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "Yeni kayıt ekleyin veya düzenlemek için listeden bir personel seçin.";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // errors
            //
            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errors.ContainerControl = this;
            //
            // FrmEmployees
            //
            AccessibleName = "Personel yönetimi";
            Appearance.ForeColor = Color.FromArgb(62, 43, 28);
            Appearance.Options.UseFont = true;
            Appearance.Options.UseForeColor = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 780);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 650);
            Name = "FrmEmployees";
            Text = "CafeStock AI - Personel Yönetimi";
            layout.ResumeLayout(false);
            header.ResumeLayout(false);
            header.PerformLayout();
            summary.ResumeLayout(false);
            summary.PerformLayout();
            body.ResumeLayout(false);
            editCard.ResumeLayout(false);
            editor.ResumeLayout(false);
            editor.PerformLayout();
            actions.ResumeLayout(false);
            listCard.ResumeLayout(false);
            listLayout.ResumeLayout(false);
            listLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)errors).EndInit();
            ResumeLayout(false);
        }
        private TableLayoutPanel layout, body, editor, listLayout;
        private Panel header;
        private FlowLayoutPanel summary, actions;
        private CoffeeCard editCard, listCard;
        private Label titleLabel, descriptionLabel, totalLabel, totalValue, branchLabel, branchValue, editorTitle, editorHint, nameInputLabel, roleInputLabel, branchInputLabel, phoneInputLabel, phoneHint, listTitle, statusLabel;
        private TextBox nameInput, phoneInput, searchInput;
        private ComboBox roleInput;
        private CheckedListBox branchInput;
        private Button saveButton, newButton, deleteButton;
        private DataGridView grid;
        private ErrorProvider errors;
        private DateTimePicker hireDateInput; private Label hireDateLabel;
    }
}

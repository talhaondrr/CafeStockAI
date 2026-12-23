namespace CafeStockAI.Desktop;

partial class FrmOperations
{
    private DataGridView counts = null!;
    private DataGridView users = null!;
    private DataGridView lines = null!;
    private Button approve = null!;
    private Button reject = null!;
    private Button transfer = null!;
    private Button reset = null!;
    private Button toggle = null!;
    private Button change = null!;
    private Button backup = null!;
    private Button restore = null!;
    private Button logout = null!;
    private ComboBox source = null!;
    private ComboBox target = null!;
    private ComboBox sourceArea = null!;
    private ComboBox targetArea = null!;
    private ComboBox product = null!;
    private TextBox note = null!;
    private TextBox password = null!;
    private TabControl tabs = null!;
    private TabPage accountTab = null!;
    private TableLayoutPanel root = null!;
    private Label designer1 = null!;
    private TabPage countTab = null!;
    private TableLayoutPanel countLayout = null!;
    private Label designer2 = null!;
    private Label designer6 = null!;
    private FlowLayoutPanel reviews = null!;
    private TabPage transferTab = null!;
    private TableLayoutPanel form = null!;
    private FlowLayoutPanel sourcePanel = null!;
    private FlowLayoutPanel targetPanel = null!;
    private Label designer10 = null!;
    private Label designer11 = null!;
    private Label designer12 = null!;
    private Label designer13 = null!;
    private TableLayoutPanel accounts = null!;
    private Label designer14 = null!;
    private FlowLayoutPanel accountActions = null!;
    private TabPage sessionTab = null!;
    private FlowLayoutPanel session = null!;
    private Label designer18 = null!;
    private Label designer19 = null!;
    private Label designer20 = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        root = new TableLayoutPanel();
        designer1 = new Label();
        tabs = new TabControl();
        countTab = new TabPage();
        countLayout = new TableLayoutPanel();
        designer2 = new Label();
        counts = new DataGridView();
        designer6 = new Label();
        lines = new DataGridView();
        reviews = new FlowLayoutPanel();
        note = new TextBox();
        approve = new Button();
        reject = new Button();
        transferTab = new TabPage();
        form = new TableLayoutPanel();
        designer10 = new Label();
        sourcePanel = new FlowLayoutPanel();
        source = new ComboBox();
        sourceArea = new ComboBox();
        designer11 = new Label();
        targetPanel = new FlowLayoutPanel();
        target = new ComboBox();
        targetArea = new ComboBox();
        designer12 = new Label();
        product = new ComboBox();
        designer13 = new Label();
        quantity = new QuantityInput();
        transfer = new Button();
        accountTab = new TabPage();
        accounts = new TableLayoutPanel();
        designer14 = new Label();
        users = new DataGridView();
        accountActions = new FlowLayoutPanel();
        reset = new Button();
        toggle = new Button();
        sessionTab = new TabPage();
        session = new FlowLayoutPanel();
        designer18 = new Label();
        password = new TextBox();
        change = new Button();
        designer19 = new Label();
        backup = new Button();
        restore = new Button();
        designer20 = new Label();
        logout = new Button();
        root.SuspendLayout();
        tabs.SuspendLayout();
        countTab.SuspendLayout();
        countLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)counts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lines).BeginInit();
        reviews.SuspendLayout();
        transferTab.SuspendLayout();
        form.SuspendLayout();
        sourcePanel.SuspendLayout();
        targetPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)quantity).BeginInit();
        accountTab.SuspendLayout();
        accounts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)users).BeginInit();
        accountActions.SuspendLayout();
        sessionTab.SuspendLayout();
        session.SuspendLayout();
        SuspendLayout();
        //
        // root
        //
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        root.Controls.Add(designer1, 0, 0);
        root.Controls.Add(tabs, 0, 1);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Name = "root";
        root.Padding = new Padding(20);
        root.RowCount = 2;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Size = new Size(1084, 761);
        root.TabIndex = 0;
        //
        // designer1
        //
        designer1.AutoSize = true;
        designer1.Font = new Font("Georgia", 21F, FontStyle.Bold);
        designer1.ForeColor = Color.FromArgb(74, 41, 27);
        designer1.Location = new Point(23, 20);
        designer1.Name = "designer1";
        designer1.Size = new Size(262, 32);
        designer1.TabIndex = 0;
        designer1.Text = "Yönetim merkezi";
        //
        // tabs
        //
        tabs.Controls.Add(countTab);
        tabs.Controls.Add(transferTab);
        tabs.Controls.Add(accountTab);
        tabs.Controls.Add(sessionTab);
        tabs.Dock = DockStyle.Fill;
        tabs.Location = new Point(23, 83);
        tabs.Name = "tabs";
        tabs.Padding = new Point(18, 10);
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1038, 655);
        tabs.TabIndex = 1;
        //
        // countTab
        //
        countTab.BackColor = Color.FromArgb(240, 240, 240);
        countTab.Controls.Add(countLayout);
        countTab.Location = new Point(4, 40);
        countTab.Name = "countTab";
        countTab.Padding = new Padding(14);
        countTab.Size = new Size(1030, 611);
        countTab.TabIndex = 0;
        countTab.Text = "Sayım onayları";
        //
        // countLayout
        //
        countLayout.ColumnCount = 1;
        countLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        countLayout.Controls.Add(designer2, 0, 0);
        countLayout.Controls.Add(counts, 0, 1);
        countLayout.Controls.Add(designer6, 0, 2);
        countLayout.Controls.Add(lines, 0, 3);
        countLayout.Controls.Add(reviews, 0, 4);
        countLayout.Dock = DockStyle.Fill;
        countLayout.Location = new Point(14, 14);
        countLayout.Name = "countLayout";
        countLayout.RowCount = 5;
        countLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        countLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
        countLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        countLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
        countLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        countLayout.Size = new Size(1002, 583);
        countLayout.TabIndex = 0;
        //
        // designer2
        //
        designer2.AutoSize = true;
        designer2.Location = new Point(3, 0);
        designer2.Name = "designer2";
        designer2.Size = new Size(283, 19);
        designer2.TabIndex = 0;
        designer2.Text = "Bir sayım seçip Bar / Depo farklarını inceleyin.";
        //
        // counts
        //
        counts.AllowUserToAddRows = false;
        counts.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 245, 238);
        counts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        counts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        counts.BackgroundColor = Color.White;
        counts.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(98, 71, 50);
        dataGridViewCellStyle2.ForeColor = Color.White;
        counts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        counts.ColumnHeadersHeight = 40;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 219, 199);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(62, 43, 28);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        counts.DefaultCellStyle = dataGridViewCellStyle3;
        counts.Dock = DockStyle.Fill;
        counts.EnableHeadersVisualStyles = false;
        counts.Location = new Point(3, 33);
        counts.MultiSelect = false;
        counts.Name = "counts";
        counts.ReadOnly = true;
        counts.RowHeadersVisible = false;
        counts.RowTemplate.Height = 36;
        counts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        counts.Size = new Size(996, 157);
        counts.TabIndex = 1;
        //
        // designer6
        //
        designer6.AutoSize = true;
        designer6.Location = new Point(3, 193);
        designer6.Name = "designer6";
        designer6.Padding = new Padding(0, 8, 0, 0);
        designer6.Size = new Size(151, 27);
        designer6.TabIndex = 2;
        designer6.Text = "Seçilen sayımın ürünleri";
        //
        // lines
        //
        lines.AllowUserToAddRows = false;
        lines.AllowUserToDeleteRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 245, 238);
        lines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        lines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lines.BackgroundColor = Color.White;
        lines.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(98, 71, 50);
        dataGridViewCellStyle5.ForeColor = Color.White;
        lines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        lines.ColumnHeadersHeight = 40;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(234, 219, 199);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(62, 43, 28);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        lines.DefaultCellStyle = dataGridViewCellStyle6;
        lines.Dock = DockStyle.Fill;
        lines.EnableHeadersVisualStyles = false;
        lines.Location = new Point(3, 231);
        lines.MultiSelect = false;
        lines.Name = "lines";
        lines.ReadOnly = true;
        lines.RowHeadersVisible = false;
        lines.RowTemplate.Height = 36;
        lines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        lines.Size = new Size(996, 298);
        lines.TabIndex = 3;
        //
        // reviews
        //
        reviews.Controls.Add(note);
        reviews.Controls.Add(approve);
        reviews.Controls.Add(reject);
        reviews.Dock = DockStyle.Fill;
        reviews.Location = new Point(3, 535);
        reviews.Name = "reviews";
        reviews.Padding = new Padding(0, 8, 0, 0);
        reviews.Size = new Size(996, 45);
        reviews.TabIndex = 4;
        //
        // note
        //
        note.Location = new Point(3, 11);
        note.Name = "note";
        note.PlaceholderText = "Onay notu / ret gerekçesi";
        note.Size = new Size(450, 25);
        note.TabIndex = 0;
        //
        // approve
        //
        approve.AutoSize = true;
        approve.BackColor = Color.FromArgb(112, 74, 45);
        approve.FlatStyle = FlatStyle.Flat;
        approve.ForeColor = Color.White;
        approve.Location = new Point(459, 11);
        approve.Name = "approve";
        approve.Padding = new Padding(10, 4, 10, 4);
        approve.Size = new Size(124, 39);
        approve.TabIndex = 1;
        approve.Text = "Sayımı onayla";
        approve.UseVisualStyleBackColor = false;
        //
        // reject
        //
        reject.AutoSize = true;
        reject.BackColor = Color.FromArgb(112, 74, 45);
        reject.FlatStyle = FlatStyle.Flat;
        reject.ForeColor = Color.White;
        reject.Location = new Point(589, 11);
        reject.Name = "reject";
        reject.Padding = new Padding(10, 4, 10, 4);
        reject.Size = new Size(84, 39);
        reject.TabIndex = 2;
        reject.Text = "Reddet";
        reject.UseVisualStyleBackColor = false;
        //
        // transferTab
        //
        transferTab.BackColor = Color.FromArgb(240, 240, 240);
        transferTab.Controls.Add(form);
        transferTab.Location = new Point(4, 40);
        transferTab.Name = "transferTab";
        transferTab.Padding = new Padding(24);
        transferTab.Size = new Size(254, 0);
        transferTab.TabIndex = 1;
        transferTab.Text = "Stok transferi";
        //
        // form
        //
        form.ColumnCount = 2;
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        form.Controls.Add(designer10, 0, 0);
        form.Controls.Add(sourcePanel, 1, 0);
        form.Controls.Add(designer11, 0, 1);
        form.Controls.Add(targetPanel, 1, 1);
        form.Controls.Add(designer12, 0, 2);
        form.Controls.Add(product, 1, 2);
        form.Controls.Add(designer13, 0, 3);
        form.Controls.Add(quantity, 1, 3);
        form.Controls.Add(transfer, 1, 4);
        form.Dock = DockStyle.Top;
        form.Location = new Point(24, 24);
        form.Name = "form";
        form.RowCount = 5;
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        form.Size = new Size(206, 350);
        form.TabIndex = 0;
        //
        // designer10
        //
        designer10.AutoSize = true;
        designer10.Location = new Point(3, 0);
        designer10.Name = "designer10";
        designer10.Size = new Size(124, 19);
        designer10.TabIndex = 0;
        designer10.Text = "Kaynak şube / alan";
        //
        // sourcePanel
        //
        sourcePanel.Controls.Add(source);
        sourcePanel.Controls.Add(sourceArea);
        sourcePanel.Dock = DockStyle.Fill;
        sourcePanel.Location = new Point(163, 3);
        sourcePanel.Name = "sourcePanel";
        sourcePanel.Size = new Size(40, 59);
        sourcePanel.TabIndex = 1;
        //
        // source
        //
        source.DropDownStyle = ComboBoxStyle.DropDownList;
        source.Location = new Point(3, 3);
        source.Name = "source";
        source.Size = new Size(230, 25);
        source.TabIndex = 0;
        //
        // sourceArea
        //
        sourceArea.DropDownStyle = ComboBoxStyle.DropDownList;
        sourceArea.Location = new Point(3, 32);
        sourceArea.Name = "sourceArea";
        sourceArea.Size = new Size(110, 25);
        sourceArea.TabIndex = 1;
        //
        // designer11
        //
        designer11.AutoSize = true;
        designer11.Location = new Point(3, 65);
        designer11.Name = "designer11";
        designer11.Size = new Size(116, 19);
        designer11.TabIndex = 2;
        designer11.Text = "Hedef şube / alan";
        //
        // targetPanel
        //
        targetPanel.Controls.Add(target);
        targetPanel.Controls.Add(targetArea);
        targetPanel.Dock = DockStyle.Fill;
        targetPanel.Location = new Point(163, 68);
        targetPanel.Name = "targetPanel";
        targetPanel.Size = new Size(40, 59);
        targetPanel.TabIndex = 3;
        //
        // target
        //
        target.DropDownStyle = ComboBoxStyle.DropDownList;
        target.Location = new Point(3, 3);
        target.Name = "target";
        target.Size = new Size(230, 25);
        target.TabIndex = 0;
        //
        // targetArea
        //
        targetArea.DropDownStyle = ComboBoxStyle.DropDownList;
        targetArea.Location = new Point(3, 32);
        targetArea.Name = "targetArea";
        targetArea.Size = new Size(110, 25);
        targetArea.TabIndex = 1;
        //
        // designer12
        //
        designer12.AutoSize = true;
        designer12.Location = new Point(3, 130);
        designer12.Name = "designer12";
        designer12.Size = new Size(40, 19);
        designer12.TabIndex = 4;
        designer12.Text = "Ürün";
        //
        // product
        //
        product.DropDownStyle = ComboBoxStyle.DropDownList;
        product.Location = new Point(163, 133);
        product.Name = "product";
        product.Size = new Size(40, 25);
        product.TabIndex = 5;
        //
        // designer13
        //
        designer13.AutoSize = true;
        designer13.Location = new Point(3, 195);
        designer13.Name = "designer13";
        designer13.Size = new Size(128, 19);
        designer13.TabIndex = 6;
        designer13.Text = "Miktar (ürün birimi)";
        //
        // quantity
        //
        quantity.DecimalPlaces = 3;
        quantity.Location = new Point(163, 198);
        quantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        quantity.Name = "quantity";
        quantity.Size = new Size(40, 25);
        quantity.TabIndex = 7;
        //
        // transfer
        //
        transfer.AutoSize = true;
        transfer.BackColor = Color.FromArgb(112, 74, 45);
        transfer.FlatStyle = FlatStyle.Flat;
        transfer.ForeColor = Color.White;
        transfer.Location = new Point(163, 263);
        transfer.Name = "transfer";
        transfer.Padding = new Padding(10, 4, 10, 4);
        transfer.Size = new Size(40, 39);
        transfer.TabIndex = 8;
        transfer.Text = "Transferi tamamla";
        transfer.UseVisualStyleBackColor = false;
        //
        // accountTab
        //
        accountTab.BackColor = Color.FromArgb(240, 240, 240);
        accountTab.Controls.Add(accounts);
        accountTab.Location = new Point(4, 40);
        accountTab.Name = "accountTab";
        accountTab.Padding = new Padding(14);
        accountTab.Size = new Size(254, 0);
        accountTab.TabIndex = 2;
        accountTab.Text = "Kullanıcı hesapları";
        //
        // accounts
        //
        accounts.ColumnCount = 1;
        accounts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        accounts.Controls.Add(designer14, 0, 0);
        accounts.Controls.Add(users, 0, 1);
        accounts.Controls.Add(accountActions, 0, 2);
        accounts.Dock = DockStyle.Fill;
        accounts.Location = new Point(14, 14);
        accounts.Name = "accounts";
        accounts.RowCount = 3;
        accounts.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        accounts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        accounts.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        accounts.Size = new Size(226, 0);
        accounts.TabIndex = 0;
        //
        // designer14
        //
        designer14.AutoSize = true;
        designer14.Location = new Point(3, 0);
        designer14.Name = "designer14";
        designer14.Size = new Size(197, 40);
        designer14.TabIndex = 0;
        designer14.Text = "Kullanıcı adı personelin ad-soyadıdır. İlk şifre: 123456. Görev ve şubeler personel kaydından gelir.";
        //
        // users
        //
        users.AllowUserToAddRows = false;
        users.AllowUserToDeleteRows = false;
        dataGridViewCellStyle7.BackColor = Color.FromArgb(249, 245, 238);
        users.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
        users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        users.BackgroundColor = Color.White;
        users.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle8.BackColor = Color.FromArgb(98, 71, 50);
        dataGridViewCellStyle8.ForeColor = Color.White;
        users.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
        users.ColumnHeadersHeight = 40;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = SystemColors.Window;
        dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle9.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(234, 219, 199);
        dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(62, 43, 28);
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
        users.DefaultCellStyle = dataGridViewCellStyle9;
        users.Dock = DockStyle.Fill;
        users.EnableHeadersVisualStyles = false;
        users.Location = new Point(3, 43);
        users.MultiSelect = false;
        users.Name = "users";
        users.ReadOnly = true;
        users.RowHeadersVisible = false;
        users.RowTemplate.Height = 36;
        users.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        users.Size = new Size(220, 1);
        users.TabIndex = 1;
        //
        // accountActions
        //
        accountActions.Controls.Add(reset);
        accountActions.Controls.Add(toggle);
        accountActions.Dock = DockStyle.Fill;
        accountActions.Location = new Point(3, -51);
        accountActions.Name = "accountActions";
        accountActions.Padding = new Padding(0, 10, 0, 0);
        accountActions.Size = new Size(220, 49);
        accountActions.TabIndex = 2;
        //
        // reset
        //
        reset.AutoSize = true;
        reset.BackColor = Color.FromArgb(112, 74, 45);
        reset.FlatStyle = FlatStyle.Flat;
        reset.ForeColor = Color.White;
        reset.Location = new Point(3, 13);
        reset.Name = "reset";
        reset.Padding = new Padding(10, 4, 10, 4);
        reset.Size = new Size(155, 39);
        reset.TabIndex = 0;
        reset.Text = "Şifreyi 123456 yap";
        reset.UseVisualStyleBackColor = false;
        //
        // toggle
        //
        toggle.AutoSize = true;
        toggle.BackColor = Color.FromArgb(112, 74, 45);
        toggle.FlatStyle = FlatStyle.Flat;
        toggle.ForeColor = Color.White;
        toggle.Location = new Point(3, 58);
        toggle.Name = "toggle";
        toggle.Padding = new Padding(10, 4, 10, 4);
        toggle.Size = new Size(146, 39);
        toggle.TabIndex = 1;
        toggle.Text = "Hesabı aç / kapat";
        toggle.UseVisualStyleBackColor = false;
        //
        // sessionTab
        //
        sessionTab.BackColor = Color.FromArgb(240, 240, 240);
        sessionTab.Controls.Add(session);
        sessionTab.Location = new Point(4, 40);
        sessionTab.Name = "sessionTab";
        sessionTab.Padding = new Padding(24);
        sessionTab.Size = new Size(254, 0);
        sessionTab.TabIndex = 3;
        sessionTab.Text = "Yedek ve oturum";
        //
        // session
        //
        session.Controls.Add(designer18);
        session.Controls.Add(password);
        session.Controls.Add(change);
        session.Controls.Add(designer19);
        session.Controls.Add(backup);
        session.Controls.Add(restore);
        session.Controls.Add(designer20);
        session.Controls.Add(logout);
        session.Dock = DockStyle.Fill;
        session.FlowDirection = FlowDirection.TopDown;
        session.Location = new Point(24, 24);
        session.Name = "session";
        session.Size = new Size(206, 0);
        session.TabIndex = 0;
        session.WrapContents = false;
        //
        // designer18
        //
        designer18.AutoSize = true;
        designer18.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        designer18.Location = new Point(3, 0);
        designer18.Name = "designer18";
        designer18.Size = new Size(172, 30);
        designer18.TabIndex = 0;
        designer18.Text = "Şifremi değiştir";
        //
        // password
        //
        password.Location = new Point(3, 33);
        password.Name = "password";
        password.PlaceholderText = "Yeni şifreniz (en az 4 karakter)";
        password.Size = new Size(350, 25);
        password.TabIndex = 1;
        password.UseSystemPasswordChar = true;
        //
        // change
        //
        change.AutoSize = true;
        change.BackColor = Color.FromArgb(112, 74, 45);
        change.FlatStyle = FlatStyle.Flat;
        change.ForeColor = Color.White;
        change.Location = new Point(3, 64);
        change.Name = "change";
        change.Padding = new Padding(10, 4, 10, 4);
        change.Size = new Size(150, 39);
        change.TabIndex = 2;
        change.Text = "Yeni şifreyi kaydet";
        change.UseVisualStyleBackColor = false;
        //
        // designer19
        //
        designer19.AutoSize = true;
        designer19.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        designer19.Location = new Point(3, 136);
        designer19.Margin = new Padding(3, 30, 3, 10);
        designer19.Name = "designer19";
        designer19.Size = new Size(172, 30);
        designer19.TabIndex = 3;
        designer19.Text = "Veri yedekleme";
        //
        // backup
        //
        backup.AutoSize = true;
        backup.BackColor = Color.FromArgb(112, 74, 45);
        backup.FlatStyle = FlatStyle.Flat;
        backup.ForeColor = Color.White;
        backup.Location = new Point(3, 179);
        backup.Name = "backup";
        backup.Padding = new Padding(10, 4, 10, 4);
        backup.Size = new Size(124, 39);
        backup.TabIndex = 4;
        backup.Text = "Yedek oluştur";
        backup.UseVisualStyleBackColor = false;
        //
        // restore
        //
        restore.AutoSize = true;
        restore.BackColor = Color.FromArgb(112, 74, 45);
        restore.FlatStyle = FlatStyle.Flat;
        restore.ForeColor = Color.White;
        restore.Location = new Point(3, 224);
        restore.Name = "restore";
        restore.Padding = new Padding(10, 4, 10, 4);
        restore.Size = new Size(144, 39);
        restore.TabIndex = 5;
        restore.Text = "Yedeği geri yükle";
        restore.UseVisualStyleBackColor = false;
        //
        // designer20
        //
        designer20.AutoSize = true;
        designer20.Location = new Point(3, 266);
        designer20.Name = "designer20";
        designer20.Size = new Size(349, 38);
        designer20.TabIndex = 6;
        designer20.Text = "Yedekler bu bilgisayarda saklanır. Geri yüklemeden önce mevcut kayıtlar ayrıca yedeklenir.";
        //
        // logout
        //
        logout.AutoSize = true;
        logout.BackColor = Color.FromArgb(112, 74, 45);
        logout.FlatStyle = FlatStyle.Flat;
        logout.ForeColor = Color.White;
        logout.Location = new Point(3, 307);
        logout.Name = "logout";
        logout.Padding = new Padding(10, 4, 10, 4);
        logout.Size = new Size(136, 39);
        logout.TabIndex = 7;
        logout.Text = "Oturumu kapat";
        logout.UseVisualStyleBackColor = false;
        //
        // FrmOperations
        //
        AccessibleName = "Yönetim merkezi";
        Appearance.Options.UseFont = true;
        ClientSize = new Size(1084, 761);
        Controls.Add(root);
        Font = new Font("Segoe UI", 10F);
        Name = "FrmOperations";
        Text = "Hesaplar, sayım onayı ve transfer";
        root.ResumeLayout(false);
        root.PerformLayout();
        tabs.ResumeLayout(false);
        countTab.ResumeLayout(false);
        countLayout.ResumeLayout(false);
        countLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)counts).EndInit();
        ((System.ComponentModel.ISupportInitialize)lines).EndInit();
        reviews.ResumeLayout(false);
        reviews.PerformLayout();
        transferTab.ResumeLayout(false);
        form.ResumeLayout(false);
        form.PerformLayout();
        sourcePanel.ResumeLayout(false);
        targetPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)quantity).EndInit();
        accountTab.ResumeLayout(false);
        accounts.ResumeLayout(false);
        accounts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)users).EndInit();
        accountActions.ResumeLayout(false);
        accountActions.PerformLayout();
        sessionTab.ResumeLayout(false);
        session.ResumeLayout(false);
        session.PerformLayout();
        ResumeLayout(false);
    }

    private QuantityInput quantity;
}

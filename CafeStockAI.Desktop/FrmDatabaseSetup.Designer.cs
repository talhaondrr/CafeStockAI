namespace CafeStockAI.Desktop;

partial class FrmDatabaseSetup
{
    private TextBox serverInput = null!;
    private TextBox databaseInput = null!;
    private Button connectButton = null!;
    private Label statusLabel = null!;
    private Label title = null!;
    private Label hint = null!;
    private Label serverLabel = null!;
    private Label databaseLabel = null!;

    private void InitializeComponent()
    {
        title = new Label();
        hint = new Label();
        serverLabel = new Label();
        serverInput = new TextBox();
        databaseLabel = new Label();
        databaseInput = new TextBox();
        connectButton = new Button();
        statusLabel = new Label();
        SuspendLayout();
        //
        // title
        //
        title.AutoSize = true;
        title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        title.Location = new Point(24, 24);
        title.Name = "title";
        title.Size = new Size(313, 37);
        title.TabIndex = 0;
        title.Text = "Elazığ veritabanına geç";
        //
        // hint
        //
        hint.Location = new Point(24, 75);
        hint.Name = "hint";
        hint.Size = new Size(600, 50);
        hint.TabIndex = 1;
        hint.Text = "Windows oturumunuz kullanılır. Mevcut dbo tabloları korunur.\nUygulamanın kayıtları cafestock şemasına aktarılır; bütün personeller kalır.";
        //
        // serverLabel
        //
        serverLabel.AutoSize = true;
        serverLabel.Location = new Point(24, 140);
        serverLabel.Name = "serverLabel";
        serverLabel.Size = new Size(96, 19);
        serverLabel.TabIndex = 2;
        serverLabel.Text = "SQL sunucusu";
        //
        // serverInput
        //
        serverInput.Location = new Point(190, 136);
        serverInput.Name = "serverInput";
        serverInput.Size = new Size(420, 25);
        serverInput.TabIndex = 3;
        serverInput.Text = "localhost\\SQLEXPRESS";
        //
        // databaseLabel
        //
        databaseLabel.AutoSize = true;
        databaseLabel.Location = new Point(24, 185);
        databaseLabel.Name = "databaseLabel";
        databaseLabel.Size = new Size(70, 19);
        databaseLabel.TabIndex = 4;
        databaseLabel.Text = "Veritabanı";
        //
        // databaseInput
        //
        databaseInput.Location = new Point(190, 181);
        databaseInput.Name = "databaseInput";
        databaseInput.Size = new Size(420, 25);
        databaseInput.TabIndex = 5;
        databaseInput.Text = "CafeStockAI";
        //
        // connectButton
        //
        connectButton.BackColor = Color.FromArgb(112, 74, 45);
        connectButton.FlatStyle = FlatStyle.Flat;
        connectButton.ForeColor = Color.White;
        connectButton.Location = new Point(190, 232);
        connectButton.Name = "connectButton";
        connectButton.Size = new Size(260, 42);
        connectButton.TabIndex = 6;
        connectButton.Text = "Bağlan ve Elazığ'a aktar";
        connectButton.UseVisualStyleBackColor = false;
        //
        // statusLabel
        //
        statusLabel.Location = new Point(24, 290);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(600, 65);
        statusLabel.TabIndex = 7;
        statusLabel.Text = "Aktarım öncesi yedek alınır. Diğer şubeler yedekte saklanır.";
        //
        // FrmDatabaseSetup
        //
        AcceptButton = connectButton;
        AccessibleName = "SQL bağlantısı ve aktarım";
        Appearance.Options.UseFont = true;
        ClientSize = new Size(650, 370);
        Controls.Add(title);
        Controls.Add(hint);
        Controls.Add(serverLabel);
        Controls.Add(serverInput);
        Controls.Add(databaseLabel);
        Controls.Add(databaseInput);
        Controls.Add(connectButton);
        Controls.Add(statusLabel);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmDatabaseSetup";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Elazığ • SQL bağlantısı";
        ResumeLayout(false);
        PerformLayout();
    }
}

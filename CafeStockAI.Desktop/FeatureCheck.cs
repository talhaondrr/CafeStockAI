namespace CafeStockAI.Desktop;
internal static class FeatureCheck
{
    public static void Run(string folder)
    {
        using var host = new Form { Text = "CafeStock davranış kontrolü", Size = new Size(400, 140) };
        host.Shown += (_, _) => host.BeginInvoke(new Action(() =>
        {
            try { RunChecks(folder, host); }
            finally { host.Close(); }
        }));
        System.Windows.Forms.Application.Run(host);
    }

    private static void RunChecks(string folder, Form host)
    {
        Directory.CreateDirectory(folder);
        InventoryStore.TestDirectory = Path.Combine(folder, "data-" + Guid.NewGuid().ToString("N"));
        PageUi.Strict = true;
        var checks = new List<string>();
        void Assert(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException(message);
            checks.Add(message);
            File.AppendAllText(Path.Combine(folder, "progress.txt"), message + Environment.NewLine);
        }

        void Deny(Action action, string message)
        {
            try
            {
                action();
            }
            catch (Exception e)when (e is UnauthorizedAccessException or InvalidOperationException)
            {
                checks.Add(message);
                return;
            }

            throw new Exception("Engellenmedi: " + message);
        }

        void BoundColumns(Form form, string gridName, params string[] properties)
        {
            var grid = (DataGridView)form.GetType().GetField(gridName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(form)!;
            Assert(!grid.AutoGenerateColumns && grid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c is not DataGridViewImageColumn).Select(c => c.DataPropertyName).SequenceEqual(properties),
                form.GetType().Name + ": Designer kaydı sonrası veri sütunları ve gizli kimlik koruması");
        }

        void Screenshot(Form form, string name)
        {
            File.AppendAllText(Path.Combine(folder, "progress.txt"), "Ekran: " + name + Environment.NewLine);
            form.Show(host);
            if (form is IInventoryPage page)
                page.RefreshData();
            System.Windows.Forms.Application.DoEvents();
            Assert(!form.IsDisposed, name + ": görüntü alınmadan form kapanmadı");
            using var bmp = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bmp, form.ClientRectangle);
            bmp.Save(Path.Combine(folder, name + ".png"));
            form.Hide();
        }

        try
        {
            string seed = Path.Combine(folder, "seed");
            if (Directory.Exists(seed))
            {
                Directory.CreateDirectory(InventoryStore.TestDirectory);
                foreach (string file in Directory.EnumerateFiles(seed, "*.json"))
                    File.Copy(file, Path.Combine(InventoryStore.TestDirectory, Path.GetFileName(file)));
            }

            Assert(QuantityText.Format(12.000m) == "12" && QuantityText.Format(7.500m) == "7.5", "Tam sayılarda ondalık sıfırlar gizli; kesirler korunuyor");
            Assert(QuantityText.TryParse("7.5", out var point) && QuantityText.TryParse("7,5", out var comma) && point == 7.5m && comma == 7.5m, "Nokta ve virgülle kesirli miktar girişi");
            using (var input = new QuantityInput
            {
                DecimalPlaces = 3,
                Maximum = 100
            }

            )
            {
                input.Value = 12m;
                Assert(input.Text == "12", "Miktar kutusu 12 gösteriyor");
                input.Value = 7.5m;
                Assert(input.Text == "7.5", "Miktar kutusu 7.5 gösteriyor");
            }

            DemoData.Initialize();
            int seededMovements = InventoryStore.Load().Movements.Count;
            DemoData.Initialize();
            Assert(InventoryStore.Load().Movements.Count == seededMovements, "Örnek veri ikinci açılışta çoğalmıyor");
            Accounts.Sync();
            var data = InventoryStore.Load();
            var products = ProductStore.Load();
            Assert(products.Count >= 99 && products.All(p => !string.IsNullOrWhiteSpace(p.Unit)), "Ürün kataloğu ve birimler tamam");
            Assert(Accounts.Load().Count == data.Employees.Count, "Her personel için ayrı hesap");
            Assert(!Accounts.Login("canbora", "yanlış"), "Hatalı şifre reddediliyor");
            Assert(Accounts.Login("canbora", "123456"), "İlk ad ve Türkçe harflerle giriş");
            Guid staffId = Access.Current!.Id;
            Assert(Access.View().Branches.All(b => b.Name == "Elazığ"), "Personel yalnız kendi şubesini görüyor");
            Deny(() => BranchMovements.Add(products[0].Id, "İnegöl", "Bar", 1, "Giriş", "test"), "Başka şubeye yazma engeli");
            Deny(() => BranchRegistry.SaveNamedBranch(null, "Yetkisiz"), "Yetkisiz şube ekleme engeli");
            string branch = "Elazığ";
            var draft = products.Select(p => new BranchCountLine { ProductId = p.Id, ExpectedBar = BranchStock.Balance(data, p.Id, branch, "Bar"), ExpectedDepot = BranchStock.Balance(data, p.Id, branch, "Depo"), CountedBar = BranchStock.Balance(data, p.Id, branch, "Bar") + 1, CountedDepot = BranchStock.Balance(data, p.Id, branch, "Depo") }).ToList();
            int movements = data.Movements.Count;
            BranchStock.Complete(branch, draft, "Sahte isim");
            data = InventoryStore.Load();
            var pending = data.Counts.Last();
            Assert(pending.Status == "Onay bekliyor" && pending.Operator == Access.Current!.Name && data.Movements.Count == movements, "Sayım onay bekliyor; stok değişmedi; kişi oturumdan alındı");
            Deny(() => Operations.Review(pending.Id, true, ""), "Personel kendine onay veremiyor");
            Assert(Accounts.Login("aslıhan", "123456"), "Şube müdürü giriş");
            Operations.Review(pending.Id, true, "Kontrol edildi");
            data = InventoryStore.Load();
            Assert(data.Counts.Single(c => c.Id == pending.Id).Status == "Onaylandı" && data.Movements.Count == movements + products.Count, "Onay stokları yalnız bir kez güncelliyor");
            Deny(() => Operations.Review(pending.Id, true, ""), "İkinci onay engeli");
            Assert(Accounts.Login("ercan", "123456"), "Genel müdür giriş");
            Assert(Access.View().Branches.Count == 4, "Genel müdür tüm şubeleri görüyor");
            var item = products[0];
            data = InventoryStore.Load();
            decimal before = BranchStock.Balance(data, item.Id, "Elazığ", "Bar"), total = data.Movements.Where(m => m.ProductId == item.Id).Sum(m => m.Quantity);
            Operations.Transfer(item.Id, "Elazığ", "Bar", "İnegöl", "Depo", .5m);
            data = InventoryStore.Load();
            Assert(BranchStock.Balance(data, item.Id, "Elazığ", "Bar") == before - .5m && data.Movements.Where(m => m.ProductId == item.Id).Sum(m => m.Quantity) == total, "Transfer kaynak/hedef tutarlılığı ve toplam stok korunumu");
            Deny(() => Operations.Transfer(item.Id, "Elazığ", "Bar", "İnegöl", "Depo", 100000), "Yetersiz stokta transfer engeli");
            var stale = InventoryStore.Load().Counts.First(c => c.Status == "Onay bekliyor" && c.BranchName == "İnegöl");
            int unchanged = InventoryStore.Load().Movements.Count;
            Deny(() => Operations.Review(stale.Id, true, ""), "Stok değiştiğinde eski sayım onaylanmıyor");
            Assert(InventoryStore.Load().Movements.Count == unchanged, "Başarısız onay stok değiştirmedi");
            Operations.Review(stale.Id, false, "Yeni sayım gerekli");
            Assert(InventoryStore.Load().Counts.Single(c => c.Id == stale.Id).Status == "Reddedildi" && InventoryStore.Load().Movements.Count == unchanged, "Ret yalnız sayım durumunu değiştirdi");
            var model = DemandModel.Train(data, item.Id, "Elazığ");
            Assert(model is { SevenDays: > 0, Samples: >= 30 }, "Yerel model eğitildi ve 7 günlük tahmin üretti");
            File.WriteAllText(Path.Combine(folder, "model.txt"), System.Text.Json.JsonSerializer.Serialize(model));
            string zip = Operations.Backup();
            Assert(File.Exists(zip), "Yedek dosyası oluşturuldu");
            string invalid = Path.Combine(folder, "invalid.zip");
            using (var bad = System.IO.Compression.ZipFile.Open(invalid, System.IO.Compression.ZipArchiveMode.Create))
                bad.CreateEntry("inventory.json");
            try
            {
                Operations.Restore(invalid);
                throw new Exception("Geçersiz yedek kabul edildi");
            }
            catch (InvalidDataException)
            {
                Assert(InventoryStore.Load().Movements.Count == data.Movements.Count, "Geçersiz yedek mevcut veriyi değiştirmedi");
            }

            var user = Accounts.Load().Single(a => a.EmployeeId == staffId);
            Accounts.Change(user.EmployeeId, "654321", false);
            Assert(!Accounts.Login("canbora", "654321"), "Kapalı hesap giriş yapamıyor");
            Accounts.Login("ercan", "123456");
            Accounts.Change(user.EmployeeId, "654321", true);
            Assert(!Accounts.Login("canbora", "123456") && Accounts.Login("canbora", "654321"), "Şifre yenileme eski şifreyi iptal ediyor");
            Accounts.Login("ercan", "123456");
            Operations.Restore(zip);
            Assert(Access.EmployeeId is null && Accounts.Login("canbora", "123456"), "Yedekten geri yükleme ve oturum yenileme");
            Accounts.Login("ercan", "123456");
            var single = CafeStockAI.Application.SingleBranchImport.Prepare(new CafeStockAI.Application.InventoryArchive(InventoryStore.Load(), ProductStore.Load(), Accounts.Load()));
            Assert(single.Inventory.Employees.Count == InventoryStore.Load().Employees.Count && single.Inventory.Employees.All(e => e.AssignedBranches.SequenceEqual(new[] { "Elazığ" })), "Tek Elazığ hazırlığında bütün personeller korunuyor");
            InventoryStore.Save(single.Inventory);
            SingleBranchMode.Preview = true;
            using (var f = new FrmStockCount())
            {
                f.Size = new Size(1440, 900);
                Screenshot(f, "stok-cizelgesi");
                var sheet = (StockSheet)f.Controls.Find("sheet", true).Single();
                Assert(sheet.Grids.Sum(g => g.DataRowCount) == ProductStore.Load().Count, "Çizelgede her ürün bir kez listeleniyor");
                var row = (CountDraft)sheet.Grids[0].GetRow(0);
                Assert(row.IsPreview, "Çizelge stok önizlemesi");
                BoundColumns(f, "grid", "Code", "Name", "Category", "Unit", "ExpectedBar", "ExpectedDepot", "BarCounted", "DepotCounted", "Total", "Difference");
                var list = f.Controls.Find("grid", true).OfType<DataGridView>().Single();
                Assert(!list.Columns["colCode"].Visible, "Sayımda ham ürün kodu gizli");
                f.Show(host);
                f.Controls.Find("startButton", true).OfType<Button>().Single().PerformClick();
                f.Controls.Find("viewButton", true).OfType<Button>().Single().PerformClick();
                list.CurrentCell = list.Rows[0].Cells["colCounted"];
                Assert(list.BeginEdit(false), "Sayım liste hücresi düzenlemeye açılıyor");
                ((TextBox)list.EditingControl).Text = "7.5";
                Assert(list.EndEdit(), "Sayım liste hücresi kesirli miktarı kabul ediyor");
                var edited = (CountDraft)list.Rows[0].DataBoundItem;
                var categories = f.Controls.Find("categoryInput", true).OfType<ComboBox>().Single();
                categories.SelectedIndex = Math.Min(1, categories.Items.Count - 1);
                categories.SelectedIndex = 0;
                f.Controls.Find("viewButton", true).OfType<Button>().Single().PerformClick();
                Assert(edited.BarCounted == 7.5m && sheet.Grids.Sum(g => g.DataRowCount) == products.Count,
                    "Designer kaydı sonrası liste/çizelge/kategori geçişlerinde sayım taslağı korunuyor");
            }

            using (var sheet = new StockSheet())
            {
                var row = new CountDraft
                {
                    Product = products[0],
                    Name = "Deneme",
                    Category = "Sos",
                    Unit = "Şişe",
                    ExpectedBar = 10,
                    ExpectedDepot = 20
                };
                sheet.SetRows(new[] { row }, true);
                sheet.CreateControl();
                var group = sheet.Grids.Single();
                group.GridControl.ForceInitialize();
                group.SetRowCellValue(0, "BarCounted", 7.5m);
                group.SetRowCellValue(0, "DepotCounted", 12m);
                Assert(sheet.EndEdit() && row.BarCounted == 7.5m && row.DepotCounted == 12m && row.Total == 19.5m, "Çizelge girişleri aynı sayım taslağını ve toplamı güncelliyor");
                sheet.SetRows(Array.Empty<CountDraft>(), true);
                sheet.SetRows(new[] { row }, true);
                Assert(row.BarCounted == 7.5m, "Çizelge filtre değişiminde sayım değerleri korunuyor");
            }

            using (var f = new FrmReports())
            {
                f.Size = new Size(1440, 900);
                Screenshot(f, "stok-rapor-cizelgesi");
                BoundColumns(f, "grid", "Tarih", "Ürün", "Depo", "İşlem", "Bar", "DepoMiktar", "Miktar", "Birim", "Açıklama");
                var report = f.Controls.Find("reportInput", true).OfType<ComboBox>().Single();
                for (int kind = 0; kind < report.Items.Count; kind++)
                {
                    report.SelectedIndex = kind;
                    f.RefreshData();
                    Assert(f.Controls.Find("grid", true).OfType<DataGridView>().Single().RowCount > 0,
                        "Designer kaydı sonrası rapor verileri: " + report.Text);
                }
            }

            using (var f = new FrmLogin())
                Screenshot(f, "giris");
            using (var f = new FrmDatabaseSetup())
                Screenshot(f, "sql-baglanti");
            using (var f = new FrmProducts())
            {
                Screenshot(f, "urunler");
                BoundColumns(f, "grid", "Name", "Category", "UnitDisplay", "MinimumStock");
                Assert(f.Controls.Find("productSheet", true).Single().Dock == DockStyle.Fill, "Ürün çizelgesi kapsayıcıyı dolduruyor");
            }
            using (var f = new FrmStockMovements())
            {
                Screenshot(f, "hareketler-designer");
                BoundColumns(f, "grid", "Tarih", "Ürün", "Depo", "İşlem", "Miktar", "Birim", "Açıklama");
            }
            using (var f = new FrmEmployees())
            {
                Screenshot(f, "personel-designer");
                BoundColumns(f, "grid", "Name", "Role", "BranchesDisplay", "Phone", "HireDateDisplay");
                Assert(f.Controls.Find("roleInput", true).OfType<ComboBox>().Single().Items.Count == 7, "Designer kaydı personel görevlerini koruyor");
            }
            using (var f = new FrmWarehouses())
            {
                Screenshot(f, "subeler-designer");
                BoundColumns(f, "grid", "Name", "Managers", "People");
                BoundColumns(f, "membersGrid", "Name", "Role", "HireDateDisplay", "Phone");
            }
            using (var f = new FrmSettings())
            {
                Screenshot(f, "ayarlar-designer");
                BoundColumns(f, "grid", "Ayar", "Değer");
            }
            using (var f = new FrmOperations())
            {
                Screenshot(f, "islemler");
                var tab = f.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<TabControl>().Single();
                for (int i = 1; i < tab.TabCount; i++)
                {
                    tab.SelectedIndex = i;
                    Screenshot(f, "yonetim-" + i);
                }
            }

            using (var f = new FrmAnalysis())
            {
                Screenshot(f, "tahmin");
                BoundColumns(f, "grid", "Öncelik", "Ürün", "Depo", "Stok", "Birim", "Sınır", "Gün", "Öneri", "Tahmin", "Sipariş");
            }
            using (var f = new FrmDashboard())
            {
                f.CheckAllPages();
                Screenshot(f, "panel");
            }

            File.WriteAllLines(Path.Combine(folder, "result.txt"), checks.Append("TÜM KONTROLLER GEÇTİ"));
        }
        catch (Exception e)
        {
            File.WriteAllLines(Path.Combine(folder, "result.txt"), checks.Append(e.ToString()));
            Environment.ExitCode = 1;
        }
        finally
        {
            SingleBranchMode.Preview = false;
            Access.EmployeeId = null;
            InventoryStore.TestDirectory = null;
            PageUi.Strict = false;
        }
    }
}

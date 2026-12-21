namespace CafeStockAI.Desktop;

internal static class LayoutCheck
{
    internal static void Run(string folder, int? expectedDpi = null)
    {
        Directory.CreateDirectory(folder);
        using var host = new Form { Text = "CafeStock görünüm kontrolü", Size = new Size(400, 140) };
        host.Shown += (_, _) => host.BeginInvoke(new Action(() =>
        {
            try { Capture(folder, host, expectedDpi); }
            catch (Exception error)
            {
                File.WriteAllText(Path.Combine(folder, "error.txt"), error.ToString());
                Environment.ExitCode = 1;
            }
            finally { host.Close(); }
        }));
        System.Windows.Forms.Application.Run(host);
    }

    private static void Capture(string folder, Form host, int? expectedDpi)
    {
        Directory.CreateDirectory(folder);
        InventoryStore.TestDirectory = Path.Combine(folder, "isolated-data");
        PageUi.Strict = true;
        SingleBranchMode.Preview = true;
        try
        {
            DemoData.Initialize();
            SingleBranchMode.Initialize();
            Accounts.Sync();
            var factories = new Func<Form>[]
            {
                () => new FrmDashboard(), () => new FrmProducts(), () => new FrmStockMovements(),
                () => new FrmStockCount(), () => new FrmEmployees(), () => new FrmAnalysis(),
                () => new FrmReports(), () => new FrmOperations(), () => new FrmSettings(),
                () => new FrmWarehouses(), () => new FrmLogin(), () => new FrmDatabaseSetup()
            };
            foreach (var factory in factories)
            {
                using var form = factory();
                form.WindowState = FormWindowState.Normal;
                form.MinimumSize = Size.Empty;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(20, 20);
                form.Show(host);
                File.AppendAllText(Path.Combine(folder, "dpi.txt"), $"{form.GetType().Name}: DeviceDpi={form.DeviceDpi}\n");
                if (expectedDpi is int requiredDpi && form.DeviceDpi != requiredDpi)
                    throw new InvalidOperationException($"{form.GetType().Name}: beklenen DPI {requiredDpi}, gerçek DPI {form.DeviceDpi}. Ölçek testi geçerli değil.");
                if (form is IInventoryPage page)
                    page.RefreshData();
                foreach (var size in new[] { new Size(1100, 700), new Size(1600, 900) })
                {
                    form.Size = size;
                    form.PerformLayout();
                    System.Windows.Forms.Application.DoEvents();
                    if (form.AutoScroll)
                    {
                        bool horizontal = form.AutoScrollMinSize.Width > form.ClientSize.Width;
                        bool vertical = form.AutoScrollMinSize.Height > form.ClientSize.Height;
                        form.AutoScrollPosition = new Point(int.MaxValue, int.MaxValue);
                        System.Windows.Forms.Application.DoEvents();
                        if ((horizontal && form.AutoScrollPosition.X >= 0) || (vertical && form.AutoScrollPosition.Y >= 0))
                            throw new InvalidOperationException(form.GetType().Name + ": taşan içeriğe kaydırarak erişilemiyor.");
                        File.AppendAllText(Path.Combine(folder, "scroll.txt"), $"{form.GetType().Name}-{size.Width}: yatay={horizontal}, dikey={vertical}, konum={form.AutoScrollPosition}\n");
                        form.AutoScrollPosition = Point.Empty;
                        System.Windows.Forms.Application.DoEvents();
                    }
                    using var bitmap = new Bitmap(form.Width, form.Height);
                    if (form.IsDisposed)
                        throw new InvalidOperationException(form.GetType().Name + " görüntü alınmadan kapandı.");
                    form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                    bitmap.Save(Path.Combine(folder, $"{form.GetType().Name}-{size.Width}.png"));
                    if (form is FrmOperations)
                    {
                        var tabs = form.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<TabControl>().Single();
                        for (int index = 1; index < tabs.TabCount; index++)
                        {
                            tabs.SelectedIndex = index;
                            System.Windows.Forms.Application.DoEvents();
                            using var tabBitmap = new Bitmap(form.Width, form.Height);
                            form.DrawToBitmap(tabBitmap, new Rectangle(Point.Empty, form.Size));
                            tabBitmap.Save(Path.Combine(folder, $"FrmOperations-tab{index}-{size.Width}.png"));
                        }
                        tabs.SelectedIndex = 0;
                    }
                    if (form is FrmReports)
                    {
                        var kind = form.Controls.Find("reportInput", true).OfType<ComboBox>().Single();
                        for (int index = 1; index < kind.Items.Count; index++)
                        {
                            kind.SelectedIndex = index;
                            ((IInventoryPage)form).RefreshData();
                            System.Windows.Forms.Application.DoEvents();
                            using var reportBitmap = new Bitmap(form.Width, form.Height);
                            form.DrawToBitmap(reportBitmap, new Rectangle(Point.Empty, form.Size));
                            reportBitmap.Save(Path.Combine(folder, $"FrmReports-kind{index}-{size.Width}.png"));
                        }
                        kind.SelectedIndex = 0;
                        ((IInventoryPage)form).RefreshData();
                    }
                }
                if (form is FrmStockCount)
                {
                    var stockSheet = form.Controls.Find("sheet", true).OfType<StockSheet>().Single();
                    var rows = ProductStore.Load().Select(product => new CountDraft
                    {
                        Product = product, ProductId = product.Id, Name = product.Name,
                        Category = product.Category, Unit = product.Unit
                    }).ToList();
                    stockSheet.SetRows(rows, true);
                    stockSheet.Grids[0].SetRowCellValue(0, "BarCounted", 7.5m);
                    if (!stockSheet.EndEdit())
                        throw new InvalidOperationException("Sayım hücresi kaydedilemedi.");
                    var edited = rows.Single(row => row.BarCounted == 7.5m);
                    foreach (int width in new[] { 800, 1600, 1100 })
                    {
                        form.Width = width;
                        System.Windows.Forms.Application.DoEvents();
                        if (stockSheet.Grids.Sum(view => view.DataRowCount) != rows.Count || edited.BarCounted != 7.5m)
                            throw new InvalidOperationException("Boyut değişimi sayım satırını veya miktarını kaybettirdi.");
                    }
                    File.WriteAllText(Path.Combine(folder, "draft-resize.txt"), "99 ürün ve 7.5 sayım değeri 800/1600/1100 genişlik geçişlerinde korundu.");
                }
                form.Close();
            }
            File.WriteAllText(Path.Combine(folder, "result.txt"), "12 ekran iki boyutta açıldı ve görüntülendi. Görsel inceleme ayrıca yapılmalı.");
        }
        finally
        {
            Access.EmployeeId = null;
            InventoryStore.TestDirectory = null;
            SingleBranchMode.Preview = false;
            PageUi.Strict = false;
        }
    }
}

namespace CafeStockAI.Desktop;

public partial class FrmStockCount
{
    private readonly DataGridViewTextBoxColumn colCounted = ListColumn("colCounted", "BarCounted", "Bar Sayımı", false);
    private readonly DataGridViewTextBoxColumn colDepotCounted = ListColumn("colDepotCounted", "DepotCounted", "Depo Sayımı", false);
    private readonly DataGridViewTextBoxColumn colDifference = ListColumn("colDifference", "Difference", "Fark");

    // Liste sütunları veri modeline bağlıdır; Designer kaydı bunları yeniden üretmez.
    private void InitializeListColumns()
    {
        grid.AutoGenerateColumns = false;
        var code = ListColumn("colCode", "Code", "Ürün Kodu");
        code.Visible = false;
        var name = ListColumn("colName", "Name", "Ürün Adı");
        name.FillWeight = 200F;
        var category = ListColumn("categoryColumn", "Category", "Kategori");
        category.FillWeight = 130F;
        var unit = ListColumn("colUnit", "Unit", "Birim");
        unit.FillWeight = 60F;
        grid.Columns.Clear();
        grid.Columns.AddRange(imageColumn, code, name, category, unit,
            ListColumn("colExpected", "ExpectedBar", "Mevcut Bar"),
            ListColumn("colExpectedDepot", "ExpectedDepot", "Mevcut Depo"),
            colCounted, colDepotCounted, ListColumn("colTotal", "Total", "Toplam"), colDifference);
    }

    private static DataGridViewTextBoxColumn ListColumn(string name, string property, string title, bool readOnly = true) => new()
    {
        Name = name, DataPropertyName = property, HeaderText = title, ReadOnly = readOnly
    };
}

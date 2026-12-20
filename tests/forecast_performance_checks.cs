using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using CafeStockAI.Application.Analysis;
using CafeStockAI.Application.Models;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var data = new InventoryData();
var area = new Warehouse { BranchName = "Elazığ", StockArea = "Bar" };
data.Warehouses.Add(area);
var ids = Enumerable.Range(0, 99).Select(_ => Guid.NewGuid()).ToArray();
foreach (var id in ids)
    for (int day = 1; day <= 60; day++)
        for (int sale = 0; sale < 40; sale++)
            data.Movements.Add(new StockMovement { ProductId = id, WarehouseId = area.Id,
                Date = DateTime.Today.AddDays(-day).AddHours(sale % 24), Type = "Çıkış",
                Quantity = -(sale % 7 + 1) / 100m, Note = sale % 2 == 0 ? "[ÖRNEK] Test" : "Test" });

foreach (bool? sample in new bool?[] { null, false, true })
{
    var actual = DemandModel.TrainAll(data, ids, "Elazığ", sample);
    foreach (var id in ids)
    {
        var old = LegacyDemandModel.Train(data, id, "Elazığ", sample)!;
        var current = actual[id]!;
        if (old.SevenDays != current.SevenDays || old.Daily != current.Daily || old.Error != current.Error
            || old.Anomaly != current.Anomaly || old.Samples != current.Samples
            || !old.Series.Select(p => (p.Date, p.Quantity, p.Predicted)).SequenceEqual(current.Series.Select(p => (p.Date, p.Quantity, p.Predicted))))
            throw new Exception("Model çıktı eşitliği başarısız.");
    }
}
var missing = Guid.NewGuid();
if (DemandModel.TrainAll(data, new[] { missing }, "Elazığ")[missing] is not null
    || DemandModel.TrainAll(data, ids, "Başka şube").Values.Any(v => v is not null))
    throw new Exception("Boş veri/şube kontrolü başarısız.");

double Measure(Action action)
{
    action();
    var samples = new List<double>();
    for (int i = 0; i < 7; i++)
    {
        var watch = Stopwatch.StartNew();
        action();
        watch.Stop();
        samples.Add(watch.Elapsed.TotalMilliseconds);
    }
    return samples.Order().ElementAt(3);
}
var oldMs = Measure(() => { foreach (var id in ids) LegacyDemandModel.Train(data, id, "Elazığ"); });
var newMs = Measure(() => DemandModel.TrainAll(data, ids, "Elazığ"));
Console.WriteLine(JsonSerializer.Serialize(new { products = ids.Length, movements = data.Movements.Count,
    days = 60, repetitions = 7, legacyMedianMs = oldMs, newMedianMs = newMs, speedup = oldMs / newMs,
    equality = "99 ürün, gerçek/örnek/karma veri, tüm tahmin alanları ve grafik noktaları eşit; boş ürün/şube geçerli" }));

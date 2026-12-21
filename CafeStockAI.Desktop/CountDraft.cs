using System.ComponentModel;

namespace CafeStockAI.Desktop;

public sealed class CountDraft : INotifyPropertyChanged
{
    [Browsable(false)]
    public Product? Product { get; set; }
    public Guid ProductId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal ExpectedBar { get; set; }
    public decimal ExpectedDepot { get; set; }

    private decimal? countedBar, countedDepot;
    public decimal? BarCounted
    {
        get => countedBar;
        set
        {
            countedBar = value;
            Changed(nameof(BarCounted));
        }
    }

    public decimal? DepotCounted
    {
        get => countedDepot;
        set
        {
            countedDepot = value;
            Changed(nameof(DepotCounted));
        }
    }

    public bool IsPreview { get; set; }
    public decimal? Total => IsPreview ? ExpectedBar + ExpectedDepot : BarCounted + DepotCounted;
    public decimal? Difference => Total - ExpectedBar - ExpectedDepot;

    private void Changed(string property)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Difference)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}


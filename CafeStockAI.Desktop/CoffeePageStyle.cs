namespace CafeStockAI.Desktop;

internal static class CoffeePageStyle
{
    internal static readonly Color Canvas = Color.FromArgb(247, 241, 232);
    internal static readonly Color Espresso = Color.FromArgb(74, 41, 27);
    internal static readonly Color Accent = Color.FromArgb(111, 55, 33);
    internal static readonly Color Sand = Color.FromArgb(242, 233, 224);

    internal static void Apply(Form page, Label? title, params Button[] primaryActions)
    {
        page.BackColor = Canvas;
        if (page.Controls.OfType<TableLayoutPanel>().FirstOrDefault() is { } root && page is not FrmDashboard)
            MakeScrollable(page, root);
        if (title is not null)
        {
            title.Font = new Font("Georgia", 21, FontStyle.Bold);
            title.ForeColor = Espresso;
        }

        foreach (var button in primaryActions)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
        }

        foreach (var grid in Descendants(page).OfType<DataGridView>())
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.BackgroundColor = Color.FromArgb(255, 253, 249);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.GridColor = Color.FromArgb(230, 220, 209);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Sand;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Espresso;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sand;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Espresso;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 250, 246);
        }
    }

    internal static void MakeScrollable(Form page, TableLayoutPanel layout)
    {
        page.AutoScroll = true;
        layout.Dock = DockStyle.None;
        layout.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        layout.MinimumSize = new Size(page.LogicalToDeviceUnits(900), page.LogicalToDeviceUnits(620));
        bool arranging = false;
        void ResizeContent()
        {
            if (arranging) return;
            arranging = true;
            try
            {
                var size = new Size(
                    Math.Max(layout.MinimumSize.Width, page.ClientSize.Width - page.Padding.Horizontal),
                    Math.Max(layout.MinimumSize.Height, page.ClientSize.Height - page.Padding.Vertical));
                layout.Bounds = new Rectangle(new Point(page.Padding.Left + page.AutoScrollPosition.X,
                    page.Padding.Top + page.AutoScrollPosition.Y), size);
                page.AutoScrollMinSize = new Size(size.Width + page.Padding.Horizontal, size.Height + page.Padding.Vertical);
            }
            finally { arranging = false; }
        }
        page.ClientSizeChanged += (_, _) => ResizeContent();
        page.DpiChanged += (_, _) =>
        {
            layout.MinimumSize = new Size(page.LogicalToDeviceUnits(900), page.LogicalToDeviceUnits(620));
            ResizeContent();
        };
        ResizeContent();
    }

    internal static void Frame(TableLayoutPanel layout, int row, Padding padding)
    {
        if (layout.GetControlFromPosition(0, row) is not { } content)
            return;

        layout.SuspendLayout();
        var card = new CoffeeCard { Dock = DockStyle.Fill, Padding = padding, Margin = content.Margin };
        content.Margin = Padding.Empty;
        content.Dock = DockStyle.Fill;
        card.Controls.Add(content);
        layout.Controls.Add(card, 0, row);
        layout.ResumeLayout(true);
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var descendant in Descendants(child))
                yield return descendant;
        }
    }
}

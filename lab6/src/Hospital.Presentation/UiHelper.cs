namespace Hospital.Presentation;

using System.Drawing;
using System.Windows.Forms;

internal static class UiHelper
{
    public static readonly Font TitleFont = new("Segoe UI", 12f, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Color AccentColor = Color.FromArgb(32, 107, 196);
    public static readonly Color SurfaceColor = Color.FromArgb(248, 250, 252);

    public static Button MakePrimaryButton(string text, Point location, Size size) => new()
    {
        Text = text,
        Location = location,
        Size = size,
        Font = HeaderFont,
        BackColor = AccentColor,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };

    public static Button MakeSecondaryButton(string text, Point location, Size size) => new()
    {
        Text = text,
        Location = location,
        Size = size,
        Font = BodyFont,
        BackColor = Color.White,
        ForeColor = Color.FromArgb(30, 41, 59),
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };
}

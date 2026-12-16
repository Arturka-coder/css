namespace Airline.WinForms;

using System.Drawing;
using System.Windows.Forms;

internal static class UiTheme
{
    public static readonly Font TitleFont = new("Segoe UI", 13f, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);

    public static readonly Color BgColor = Color.FromArgb(244, 247, 250);
    public static readonly Color CardColor = Color.White;
    public static readonly Color AccentColor = Color.FromArgb(25, 118, 210);
    public static readonly Color TextColor = Color.FromArgb(20, 30, 45);

    public static Button PrimaryButton(string text, Point location, Size size) => new()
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

    public static Button SecondaryButton(string text, Point location, Size size) => new()
    {
        Text = text,
        Location = location,
        Size = size,
        Font = BodyFont,
        BackColor = CardColor,
        ForeColor = TextColor,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };
}

namespace Airline.WinForms;

using System.Drawing;
using System.Windows.Forms;

internal static class UiTheme
{
    public static readonly Font TitleFont = new("Segoe UI", 12.5f, FontStyle.Bold);
    public static readonly Font HeaderFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);

    public static readonly Color BackgroundColor = Color.FromArgb(244, 247, 250);
    public static readonly Color CardColor = Color.White;
    public static readonly Color PrimaryColor = Color.FromArgb(25, 118, 210);
    public static readonly Color TextDark = Color.FromArgb(20, 30, 45);

    public static Button CreatePrimaryButton(string text, Point location, Size size) => new()
    {
        Text = text,
        Location = location,
        Size = size,
        Font = HeaderFont,
        BackColor = PrimaryColor,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };

    public static Button CreateSecondaryButton(string text, Point location, Size size) => new()
    {
        Text = text,
        Location = location,
        Size = size,
        Font = BodyFont,
        BackColor = CardColor,
        ForeColor = TextDark,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };
}

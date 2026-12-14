using System.Drawing;
using System.Windows.Forms;

namespace cantinaPadel.UI;

internal static class ComboBoxSugerencias
{
    public static void DibujarItem(ComboBox combo, DrawItemEventArgs e, int indiceResaltado)
    {
        if (e.Index < 0 || e.Index >= combo.Items.Count)
            return;

        e.DrawBackground();
        bool resaltado = e.Index == indiceResaltado || (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color colorFondo = resaltado ? SystemColors.Highlight : combo.BackColor;
        Color colorTexto = resaltado ? SystemColors.HighlightText : combo.ForeColor;

        using var pincel = new SolidBrush(colorFondo);
        e.Graphics.FillRectangle(pincel, e.Bounds);
        TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, e.Bounds,
            colorTexto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            e.DrawFocusRectangle();
    }
}
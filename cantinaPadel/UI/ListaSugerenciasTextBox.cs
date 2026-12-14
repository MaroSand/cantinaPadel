using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace cantinaPadel.UI;

internal sealed class ListaSugerenciasTextBox
{
    private readonly TextBox _entrada;
    private readonly Control _contenedor;
    private readonly int _anchoPreferido;
    private readonly int _maximoItemsVisibles;
    private readonly Panel _panel;
    private readonly ListBox _lista;

    public event Action<object>? OpcionConfirmada;
    public bool EstaVisible => _panel.Visible;

    public ListaSugerenciasTextBox(TextBox entrada, Control contenedor, int anchoPreferido, int maximoItemsVisibles = 10)
    {
        _entrada = entrada;
        _contenedor = contenedor;
        _anchoPreferido = anchoPreferido;
        _maximoItemsVisibles = maximoItemsVisibles;

        _ = entrada.Parent ?? throw new InvalidOperationException("El campo de búsqueda debe estar agregado a un contenedor.");

        _lista = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            IntegralHeight = false,
            Font = entrada.Font,
            ItemHeight = Math.Max(22, entrada.Font.Height + 6),
            BackColor = Color.White,
            Visible = true,
            TabStop = true
        };
        _lista.MouseClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left)
                return;

            int indice = _lista.IndexFromPoint(e.Location);
            if (indice < 0)
                return;

            _lista.SelectedIndex = indice;
            ConfirmarSeleccion();
        };

        _panel = new Panel
        {
            Visible = false,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Padding = Padding.Empty
        };
        _panel.Controls.Add(_lista);
        _contenedor.Controls.Add(_panel);
        _panel.BringToFront();

        _entrada.Leave += Entrada_Leave;
        _entrada.LocationChanged += (_, _) => Entrada_BoundsChanged();
        _entrada.SizeChanged += (_, _) => Entrada_BoundsChanged();
        _contenedor.Resize += (_, _) => ActualizarPosicion();
    }

    public object? ObtenerSeleccionParaConfirmar()
    {
        if (_lista.SelectedIndex >= 0)
            return _lista.SelectedItem;

        return _lista.Items.Count > 0 ? _lista.Items[0] : null;
    }

    public void ActualizarOpciones(IEnumerable<object> opciones, bool mostrar = true)
    {
        _lista.BeginUpdate();
        try
        {
            _lista.Items.Clear();
            _lista.Items.AddRange(opciones.ToArray());
            _lista.SelectedIndex = -1;
        }
        finally
        {
            _lista.EndUpdate();
        }

        if (!mostrar || _lista.Items.Count == 0 || !_entrada.Focused)
        {
            Ocultar();
            return;
        }

        ActualizarPosicion();
        _panel.Visible = true;
        _panel.BringToFront();
    }

    public void MoverSeleccion(int direccion)
    {
        if (_lista.Items.Count == 0)
            return;

        if (!_panel.Visible)
        {
            _panel.Visible = true;
            ActualizarPosicion();
            _panel.BringToFront();
        }

        int indice = _lista.SelectedIndex;
        if (indice < 0)
            indice = direccion > 0 ? 0 : _lista.Items.Count - 1;
        else
            indice = Math.Clamp(indice + direccion, 0, _lista.Items.Count - 1);

        _lista.SelectedIndex = indice;
    }

    public void Ocultar() => _panel.Visible = false;

    private void ConfirmarSeleccion()
    {
        object? opcion = ObtenerSeleccionParaConfirmar();
        if (opcion == null)
            return;

        Ocultar();
        _entrada.Focus();
        OpcionConfirmada?.Invoke(opcion);
    }

    private void Entrada_Leave(object? sender, EventArgs e)
    {
        if (!_entrada.IsHandleCreated || _entrada.IsDisposed)
            return;

        _entrada.BeginInvoke(new Action(() =>
        {
            if (!_entrada.IsDisposed && !_entrada.Focused && !_panel.ContainsFocus)
                Ocultar();
        }));
    }

    private void Entrada_BoundsChanged()
    {
        ActualizarPosicion();
    }

    private void ActualizarPosicion()
    {
        if (!_entrada.IsHandleCreated || _contenedor.IsDisposed)
            return;

        Point origen = _contenedor.PointToClient(_entrada.PointToScreen(Point.Empty));
        int anchoDisponible = Math.Max(1, _contenedor.ClientSize.Width - origen.X - 4);
        int ancho = Math.Min(_anchoPreferido, anchoDisponible);
        int altoDeseado = Math.Min(_maximoItemsVisibles, _lista.Items.Count) * _lista.ItemHeight + 2;
        int arriba = origen.Y + _entrada.Height + 2;
        int altoDisponible = Math.Max(0, _contenedor.ClientSize.Height - arriba - 4);

        if (altoDisponible < _lista.ItemHeight && origen.Y >= altoDeseado)
        {
            arriba = origen.Y - altoDeseado - 2;
            altoDisponible = Math.Max(0, arriba);
        }

        int alto = Math.Min(altoDeseado, altoDisponible);
        _panel.Location = new Point(Math.Max(0, origen.X), Math.Max(0, arriba));
        _panel.Size = new Size(ancho, Math.Max(_lista.ItemHeight + 2, alto));
    }
}
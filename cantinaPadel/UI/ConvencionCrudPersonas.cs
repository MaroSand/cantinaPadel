using System.Drawing;
using System.Windows.Forms;

namespace cantinaPadel.UI;

internal static class ConvencionCrudPersonas
{
    private const int AnchoVentana = 900;
    private const int AltoVentana = 600;
    private const int AltoEncabezado = 48;
    private const int AltoPie = 66;
    private const int AnchoBoton = 156;
    private const int AltoBoton = 36;
    private const int SeparacionBotones = 14;

    public static void Configurar(
        Form formulario,
        Panel encabezado,
        Label titulo,
        Control contenedorBotones,
        Button cancelar,
        Button guardar)
    {
        formulario.ClientSize = new Size(AnchoVentana, AltoVentana);
        formulario.FormBorderStyle = FormBorderStyle.FixedDialog;
        formulario.StartPosition = FormStartPosition.CenterParent;
        formulario.MaximizeBox = false;
        formulario.MinimizeBox = false;

        formulario.BackColor = SystemColors.Info;
        formulario.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

        encabezado.Dock = DockStyle.Top;
        encabezado.Height = AltoEncabezado;
        encabezado.BackColor = Color.Gold;
        encabezado.BorderStyle = BorderStyle.None;

        titulo.AutoSize = false;
        titulo.Location = new Point(20, 0);
        titulo.Size = new Size(encabezado.ClientSize.Width - 40, AltoEncabezado);
        titulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        titulo.TextAlign = ContentAlignment.MiddleLeft;
        titulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);

        void AcomodarTitulo(object? sender, System.EventArgs e)
        {
            titulo.Width = Math.Max(0, encabezado.ClientSize.Width - 40);
        }

        encabezado.Resize += AcomodarTitulo;
        AplicarEstiloControles(formulario, encabezado);

        var pie = new Panel { Dock = DockStyle.Bottom, Height = AltoPie, BackColor = SystemColors.Info, Margin = Padding.Empty };
        formulario.Controls.Add(pie);
        pie.Controls.Add(guardar);
        pie.Controls.Add(cancelar);
        ConfigurarBotones(formulario, pie, cancelar, guardar, centrarVerticalmente: true);
        encabezado.BringToFront();
        formulario.Shown += (_, _) =>
        {
            AcomodarTitulo(null, System.EventArgs.Empty);
        };
        AcomodarTitulo(null, System.EventArgs.Empty);
    }

    public static void ConfigurarBotones(
        Form formulario,
        Control contenedorBotones,
        Button cancelar,
        Button guardar,
        bool centrarVerticalmente = false)
    {
        ConfigurarBoton(cancelar, Color.IndianRed);
        ConfigurarBoton(guardar, Color.ForestGreen);

        if (guardar.TabIndex > cancelar.TabIndex)
        {
            int tabIndexGuardar = guardar.TabIndex;
            guardar.TabIndex = cancelar.TabIndex;
            cancelar.TabIndex = tabIndexGuardar;
        }

        void AcomodarBotones(object? sender, System.EventArgs e)
        {
            int anchoGrupo = AnchoBoton * 2 + SeparacionBotones;
            int izquierda = Math.Max(16, (contenedorBotones.ClientSize.Width - anchoGrupo) / 2);
            int arriba = Math.Max(0, (contenedorBotones.ClientSize.Height - AltoBoton) / 2);

            guardar.Location = new Point(izquierda, arriba);
            guardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cancelar.Location = new Point(izquierda + AnchoBoton + SeparacionBotones, arriba);
            cancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        }

        contenedorBotones.Resize += AcomodarBotones;
        formulario.Shown += (_, _) => AcomodarBotones(null, System.EventArgs.Empty);
        AcomodarBotones(null, System.EventArgs.Empty);
    }

    public static void ConfigurarCampo(Label etiqueta, Control campo, Control contenedor, int izquierda, int arriba, int ancho = 350)
    {
        etiqueta.AutoSize = false;
        etiqueta.Location = new Point(izquierda, arriba);
        etiqueta.Size = new Size(ancho, 18);
        etiqueta.TextAlign = ContentAlignment.MiddleLeft;
        etiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        etiqueta.ForeColor = Color.FromArgb(55, 65, 81);

        campo.Location = new Point(izquierda, arriba + 20);
        campo.Size = new Size(ancho, 29);
        campo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        if (campo is TextBox texto)
        {
            texto.BackColor = Color.White;
            texto.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (campo is ComboBox combo)
        {
            combo.BackColor = Color.White;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        if (!ReferenceEquals(etiqueta.Parent, contenedor)) contenedor.Controls.Add(etiqueta);
        if (!ReferenceEquals(campo.Parent, contenedor)) contenedor.Controls.Add(campo);
        etiqueta.BringToFront();
        campo.BringToFront();
    }

    public static void ConfigurarCheckBox(CheckBox check, Control contenedor, int izquierda, int arriba)
    {
        if (!ReferenceEquals(check.Parent, contenedor)) contenedor.Controls.Add(check);
        check.Location = new Point(izquierda, arriba);
        check.AutoSize = true;
        check.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        check.ForeColor = Color.FromArgb(55, 65, 81);
        check.BringToFront();
    }

    private static void ConfigurarBoton(Button boton, Color color)
    {
        boton.Size = new Size(AnchoBoton, AltoBoton);
        boton.BackColor = color;
        boton.ForeColor = Color.White;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        boton.Margin = Padding.Empty;
        boton.UseVisualStyleBackColor = false;
        boton.Cursor = Cursors.Hand;
    }

    private static void AplicarEstiloControles(Control raiz, Control encabezado)
    {
        foreach (Control control in raiz.Controls)
        {
            if (ReferenceEquals(control, encabezado)) continue;
            if (control is Panel panel)
            {
                if (panel.Dock == DockStyle.Fill || panel.AutoScroll)
                    panel.BackColor = SystemColors.Info;
                AplicarEstiloControles(panel, encabezado);
            }
            else if (control is Label etiqueta)
            {
                etiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                etiqueta.ForeColor = Color.FromArgb(55, 65, 81);
            }
            else if (control is TextBox texto)
            {
                texto.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
                texto.BackColor = Color.White;
                texto.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox combo)
            {
                combo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
                combo.BackColor = Color.White;
            }
        }
    }
}

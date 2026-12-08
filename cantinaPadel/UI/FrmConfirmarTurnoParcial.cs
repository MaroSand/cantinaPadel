using cantinaPadel.BLL;

namespace cantinaPadel.UI
{
    internal sealed class FrmConfirmarTurnoParcial : Form
    {
        public FrmConfirmarTurnoParcial(string resumen, ResultadoRegistroTurno resultado)
        {
            bool hayFechasDisponibles = resultado.FechasDisponibles.Count > 0;

            Text = "Disponibilidad del turno";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(760, 520);

            var contenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 2,
                RowCount = 5,
                BackColor = Color.White
            };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            var titulo = new Label
            {
                Text = hayFechasDisponibles ? "Revisá las fechas antes de registrar" : "No hay fechas disponibles",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 52),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var detalle = new Label
            {
                Text = hayFechasDisponibles
                    ? $"{resumen}\nSi confirmás, el turno se registrará solo en las fechas libres."
                    : $"{resumen}\nTodas las fechas solicitadas se solapan con otros turnos. No se registrará ninguno.",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(82, 92, 99),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var recuento = new Label
            {
                Text = hayFechasDisponibles
                    ? $"Se registrarán {resultado.FechasDisponibles.Count} de {resultado.FechasDisponibles.Count + resultado.FechasSolapadas.Count} fechas. " +
                      $"Se omitirán {resultado.FechasSolapadas.Count} por solapamiento."
                    : "No se creará la reserva porque no queda ninguna fecha libre.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = hayFechasDisponibles ? Color.FromArgb(47, 91, 66) : Color.FromArgb(153, 65, 53),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 0, 0, 6)
            };

            var panelDisponibles = CrearPanelFechas(
                $"Se registrarán · {resultado.FechasDisponibles.Count}",
                resultado.FechasDisponibles,
                Color.FromArgb(39, 119, 79),
                Color.FromArgb(240, 248, 243),
                "No hay fechas libres");
            panelDisponibles.Margin = new Padding(0, 0, 7, 12);

            var panelSolapadas = CrearPanelFechas(
                $"Ocupadas · {resultado.FechasSolapadas.Count} (se omiten)",
                resultado.FechasSolapadas,
                Color.FromArgb(163, 68, 57),
                Color.FromArgb(252, 243, 241),
                "No hay fechas solapadas");
            panelSolapadas.Margin = new Padding(7, 0, 0, 12);

            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            var cerrar = new Button
            {
                Text = hayFechasDisponibles ? "Volver" : "Cerrar",
                DialogResult = DialogResult.Cancel,
                Width = 100,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(245, 246, 247),
                ForeColor = Color.FromArgb(48, 57, 63),
                Margin = new Padding(8, 4, 0, 0)
            };
            cerrar.FlatAppearance.BorderColor = Color.FromArgb(216, 221, 224);

            acciones.Controls.Add(cerrar);

            if (hayFechasDisponibles)
            {
                var confirmar = new Button
                {
                    Text = $"Registrar {resultado.FechasDisponibles.Count} disponibles",
                    DialogResult = DialogResult.Yes,
                    Width = 224,
                    Height = 36,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(39, 119, 79),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Margin = new Padding(8, 4, 0, 0)
                };
                confirmar.FlatAppearance.BorderSize = 0;
                acciones.Controls.Add(confirmar);
                AcceptButton = confirmar;
            }
            else
            {
                AcceptButton = cerrar;
            }

            CancelButton = cerrar;
            contenido.Controls.Add(titulo, 0, 0);
            contenido.SetColumnSpan(titulo, 2);
            contenido.Controls.Add(detalle, 0, 1);
            contenido.SetColumnSpan(detalle, 2);
            contenido.Controls.Add(recuento, 0, 2);
            contenido.SetColumnSpan(recuento, 2);
            contenido.Controls.Add(panelDisponibles, 0, 3);
            contenido.Controls.Add(panelSolapadas, 1, 3);
            contenido.Controls.Add(acciones, 0, 4);
            contenido.SetColumnSpan(acciones, 2);

            Controls.Add(contenido);
        }

        private static Control CrearPanelFechas(
            string encabezado,
            IReadOnlyList<DateTime> fechas,
            Color colorEncabezado,
            Color colorFondo,
            string textoVacio)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorFondo,
                Padding = new Padding(1)
            };

            var contenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = colorFondo
            };
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var etiqueta = new Label
            {
                Text = encabezado,
                Dock = DockStyle.Fill,
                BackColor = colorEncabezado,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Padding = new Padding(12, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            var lista = new ListBox
            {
                Dock = DockStyle.Fill,
                IntegralHeight = false,
                BorderStyle = BorderStyle.None,
                BackColor = colorFondo,
                ForeColor = Color.FromArgb(47, 56, 62),
                Font = new Font("Segoe UI", 9F),
                ItemHeight = 24,
                Padding = new Padding(8, 6, 8, 6),
                AccessibleName = encabezado
            };

            foreach (var fecha in fechas)
                lista.Items.Add(fecha.ToString("dd/MM/yyyy"));

            if (fechas.Count == 0)
                lista.Items.Add(textoVacio);

            contenido.Controls.Add(etiqueta, 0, 0);
            contenido.Controls.Add(lista, 0, 1);
            panel.Controls.Add(contenido);
            return panel;
        }
    }
}

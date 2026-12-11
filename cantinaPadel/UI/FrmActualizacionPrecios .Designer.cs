namespace cantinaPadel.UI
{
    partial class FrmActualizacionPrecios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelFiltros = new Panel();
            txtProductoFiltro = new TextBox();
            lblProducto = new Label();
            cmbMarcaFiltro = new ComboBox();
            lblMarca = new Label();
            cmbCategoriaFiltro = new ComboBox();
            lblCategoria = new Label();
            cmbProveedorFiltro = new ComboBox();
            lblProveedor = new Label();
            panelAcciones = new Panel();
            btnConfirmar = new Button();
            nudPorcentaje = new NumericUpDown();
            rbPorcentaje = new RadioButton();
            rbManual = new RadioButton();
            nudPrecioManual = new NumericUpDown();
            btnAlternarSeleccion = new Button();
            lblAyudaPrecio = new Label();
            dgvPreview = new DataGridView();
            panelFiltros.SuspendLayout();
            panelAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPorcentaje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioManual).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
            SuspendLayout();
            // 
            // panelFiltros
            // 
            panelFiltros.BackColor = Color.Gold;
            panelFiltros.Controls.Add(txtProductoFiltro);
            panelFiltros.Controls.Add(lblProducto);
            panelFiltros.Controls.Add(cmbMarcaFiltro);
            panelFiltros.Controls.Add(lblMarca);
            panelFiltros.Controls.Add(cmbCategoriaFiltro);
            panelFiltros.Controls.Add(lblCategoria);
            panelFiltros.Controls.Add(cmbProveedorFiltro);
            panelFiltros.Controls.Add(lblProveedor);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Margin = new Padding(4, 2, 4, 2);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(1060, 71);
            panelFiltros.TabIndex = 0;
            // 
            // txtProductoFiltro
            // 
            txtProductoFiltro.Location = new Point(20, 35);
            txtProductoFiltro.Margin = new Padding(4, 2, 4, 2);
            txtProductoFiltro.MaxLength = 100;
            txtProductoFiltro.Name = "txtProductoFiltro";
            txtProductoFiltro.PlaceholderText = "Nombre, código, marca o categoría...";
            txtProductoFiltro.Size = new Size(320, 27);
            txtProductoFiltro.TabIndex = 1;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(20, 12);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(120, 20);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Buscar producto:";
            // 
            // cmbMarcaFiltro
            // 
            cmbMarcaFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarcaFiltro.FormattingEnabled = true;
            cmbMarcaFiltro.Location = new Point(590, 34);
            cmbMarcaFiltro.Margin = new Padding(4, 2, 4, 2);
            cmbMarcaFiltro.Name = "cmbMarcaFiltro";
            cmbMarcaFiltro.Size = new Size(200, 28);
            cmbMarcaFiltro.TabIndex = 4;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(590, 12);
            lblMarca.Margin = new Padding(4, 0, 4, 0);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(53, 20);
            lblMarca.TabIndex = 3;
            lblMarca.Text = "Marca:";
            // 
            // cmbCategoriaFiltro
            // 
            cmbCategoriaFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoriaFiltro.FormattingEnabled = true;
            cmbCategoriaFiltro.Location = new Point(366, 34);
            cmbCategoriaFiltro.Margin = new Padding(4, 2, 4, 2);
            cmbCategoriaFiltro.Name = "cmbCategoriaFiltro";
            cmbCategoriaFiltro.Size = new Size(200, 28);
            cmbCategoriaFiltro.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(366, 12);
            lblCategoria.Margin = new Padding(4, 0, 4, 0);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(77, 20);
            lblCategoria.TabIndex = 2;
            lblCategoria.Text = "Categoría:";
            // 
            // cmbProveedorFiltro
            // 
            cmbProveedorFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedorFiltro.FormattingEnabled = true;
            cmbProveedorFiltro.Location = new Point(814, 34);
            cmbProveedorFiltro.Margin = new Padding(4, 2, 4, 2);
            cmbProveedorFiltro.Name = "cmbProveedorFiltro";
            cmbProveedorFiltro.Size = new Size(200, 28);
            cmbProveedorFiltro.TabIndex = 5;
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(814, 12);
            lblProveedor.Margin = new Padding(4, 0, 4, 0);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(80, 20);
            lblProveedor.TabIndex = 5;
            lblProveedor.Text = "Proveedor:";
            // 
            // panelAcciones
            // 
            panelAcciones.BackColor = SystemColors.Info;
            panelAcciones.Controls.Add(btnConfirmar);
            panelAcciones.Controls.Add(nudPorcentaje);
            panelAcciones.Controls.Add(rbPorcentaje);
            panelAcciones.Controls.Add(rbManual);
            panelAcciones.Controls.Add(nudPrecioManual);
            panelAcciones.Controls.Add(btnAlternarSeleccion);
            panelAcciones.Controls.Add(lblAyudaPrecio);
            panelAcciones.Dock = DockStyle.Bottom;
            panelAcciones.Location = new Point(0, 411);
            panelAcciones.Margin = new Padding(4, 2, 4, 2);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Size = new Size(1060, 69);
            panelAcciones.TabIndex = 1;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirmar.BackColor = Color.White;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmar.Location = new Point(887, 19);
            btnConfirmar.Margin = new Padding(4, 2, 4, 2);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(148, 29);
            btnConfirmar.TabIndex = 6;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            // 
            // nudPorcentaje
            // 
            nudPorcentaje.Location = new Point(135, 9);
            nudPorcentaje.Margin = new Padding(4, 2, 4, 2);
            nudPorcentaje.Name = "nudPorcentaje";
            nudPorcentaje.Size = new Size(86, 27);
            nudPorcentaje.TabIndex = 0;
            // 
            // rbPorcentaje
            // 
            rbPorcentaje.AutoSize = true;
            rbPorcentaje.Checked = true;
            rbPorcentaje.Location = new Point(20, 11);
            rbPorcentaje.Margin = new Padding(4, 0, 4, 0);
            rbPorcentaje.Name = "rbPorcentaje";
            rbPorcentaje.Size = new Size(128, 24);
            rbPorcentaje.TabIndex = 0;
            rbPorcentaje.TabStop = true;
            rbPorcentaje.Text = "Porcentaje (%):";
            rbPorcentaje.UseVisualStyleBackColor = true;
            // 
            // rbManual
            // 
            rbManual.AutoSize = true;
            rbManual.Location = new Point(246, 11);
            rbManual.Margin = new Padding(4, 0, 4, 0);
            rbManual.Name = "rbManual";
            rbManual.Size = new Size(149, 24);
            rbManual.TabIndex = 3;
            rbManual.Text = "Precio manual ($):";
            rbManual.UseVisualStyleBackColor = true;
            // 
            // nudPrecioManual
            // 
            nudPrecioManual.DecimalPlaces = 2;
            nudPrecioManual.Location = new Point(382, 9);
            nudPrecioManual.Margin = new Padding(4, 2, 4, 2);
            nudPrecioManual.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrecioManual.Name = "nudPrecioManual";
            nudPrecioManual.Size = new Size(98, 27);
            nudPrecioManual.TabIndex = 4;
            // 
            // btnAlternarSeleccion
            // 
            btnAlternarSeleccion.BackColor = Color.White;
            btnAlternarSeleccion.FlatStyle = FlatStyle.Flat;
            btnAlternarSeleccion.Location = new Point(492, 6);
            btnAlternarSeleccion.Margin = new Padding(4, 2, 4, 2);
            btnAlternarSeleccion.Name = "btnAlternarSeleccion";
            btnAlternarSeleccion.Size = new Size(148, 29);
            btnAlternarSeleccion.TabIndex = 5;
            btnAlternarSeleccion.Text = "Tildar todos";
            btnAlternarSeleccion.UseVisualStyleBackColor = false;
            // 
            // lblAyudaPrecio
            // 
            lblAyudaPrecio.AutoSize = true;
            lblAyudaPrecio.ForeColor = SystemColors.GrayText;
            lblAyudaPrecio.Location = new Point(20, 42);
            lblAyudaPrecio.Margin = new Padding(4, 0, 4, 0);
            lblAyudaPrecio.Name = "lblAyudaPrecio";
            lblAyudaPrecio.Size = new Size(630, 20);
            lblAyudaPrecio.TabIndex = 2;
            lblAyudaPrecio.Text = "El precio manual se ingresa sin IVA; la columna Precio Nuevo muestra el importe final con IVA.";
            // 
            // dgvPreview
            // 
            dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreview.BackgroundColor = Color.White;
            dgvPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPreview.Dock = DockStyle.Fill;
            dgvPreview.GridColor = SystemColors.Menu;
            dgvPreview.Location = new Point(0, 71);
            dgvPreview.Margin = new Padding(4, 2, 4, 2);
            dgvPreview.Name = "dgvPreview";
            dgvPreview.RowHeadersWidth = 51;
            dgvPreview.Size = new Size(1060, 340);
            dgvPreview.TabIndex = 2;
            // 
            // FrmActualizacionPrecios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 480);
            Controls.Add(dgvPreview);
            Controls.Add(panelAcciones);
            Controls.Add(panelFiltros);
            Margin = new Padding(4, 2, 4, 2);
            Name = "FrmActualizacionPrecios";
            Text = "Actualización de Precios";
            Load += FrmActualizacionPrecios_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPorcentaje).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioManual).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFiltros;
        private Label lblCategoria;
        private ComboBox cmbCategoriaFiltro;
        private Label lblMarca;
        private ComboBox cmbMarcaFiltro;
        private Label lblProducto;
        private TextBox txtProductoFiltro;
        private Label lblProveedor;
        private ComboBox cmbProveedorFiltro;
        private Panel panelAcciones;
        private RadioButton rbPorcentaje;
        private NumericUpDown nudPorcentaje;
        private RadioButton rbManual;
        private NumericUpDown nudPrecioManual;
        private Button btnAlternarSeleccion;
        private Label lblAyudaPrecio;
        private Button btnConfirmar;
        private System.Windows.Forms.DataGridView dgvPreview;
    }
}

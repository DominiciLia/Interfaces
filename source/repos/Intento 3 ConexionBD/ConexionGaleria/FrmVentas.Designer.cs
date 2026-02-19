namespace ConexionGaleria
{
    partial class FrmVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Btn_Nuevo = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.Btn_Eliminar = new System.Windows.Forms.Button();
            this.Btn_Seguir = new System.Windows.Forms.Button();
            this.TxtNumeroFactura = new System.Windows.Forms.TextBox();
            this.TxtPrecio = new System.Windows.Forms.TextBox();
            this.TxtImpuesto = new System.Windows.Forms.TextBox();
            this.TxtPagoTotal = new System.Windows.Forms.TextBox();
            this.TxtFirmaDelVendedor = new System.Windows.Forms.TextBox();
            this.LblNumeroDeFactura = new System.Windows.Forms.Label();
            this.LblPrecio = new System.Windows.Forms.Label();
            this.LblImpuesto = new System.Windows.Forms.Label();
            this.TxtFecha = new System.Windows.Forms.TextBox();
            this.LblPagoTotal = new System.Windows.Forms.Label();
            this.lblFirmaDelVendedor = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.DtpFecha = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 524);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1371, 278);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Btn_Nuevo
            // 
            this.Btn_Nuevo.Location = new System.Drawing.Point(317, 362);
            this.Btn_Nuevo.Name = "Btn_Nuevo";
            this.Btn_Nuevo.Size = new System.Drawing.Size(180, 52);
            this.Btn_Nuevo.TabIndex = 1;
            this.Btn_Nuevo.Text = "Nuevo";
            this.Btn_Nuevo.UseVisualStyleBackColor = true;
            this.Btn_Nuevo.Click += new System.EventHandler(this.Btn_Nuevo_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(528, 359);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(175, 50);
            this.button2.TabIndex = 3;
            this.button2.Text = "Insertar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Btn_Eliminar
            // 
            this.Btn_Eliminar.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Btn_Eliminar.Location = new System.Drawing.Point(744, 359);
            this.Btn_Eliminar.Name = "Btn_Eliminar";
            this.Btn_Eliminar.Size = new System.Drawing.Size(175, 50);
            this.Btn_Eliminar.TabIndex = 4;
            this.Btn_Eliminar.Text = "Eliminar";
            this.Btn_Eliminar.UseVisualStyleBackColor = true;
            this.Btn_Eliminar.Click += new System.EventHandler(this.Btn_Eliminar_Click);
            // 
            // Btn_Seguir
            // 
            this.Btn_Seguir.Location = new System.Drawing.Point(507, 36);
            this.Btn_Seguir.Name = "Btn_Seguir";
            this.Btn_Seguir.Size = new System.Drawing.Size(175, 41);
            this.Btn_Seguir.TabIndex = 5;
            this.Btn_Seguir.Text = "Seguir";
            this.Btn_Seguir.UseVisualStyleBackColor = true;
            this.Btn_Seguir.Click += new System.EventHandler(this.Btn_Seguir_Click);
            // 
            // TxtNumeroFactura
            // 
            this.TxtNumeroFactura.Location = new System.Drawing.Point(25, 165);
            this.TxtNumeroFactura.Name = "TxtNumeroFactura";
            this.TxtNumeroFactura.Size = new System.Drawing.Size(231, 31);
            this.TxtNumeroFactura.TabIndex = 6;
            // 
            // TxtPrecio
            // 
            this.TxtPrecio.Location = new System.Drawing.Point(329, 165);
            this.TxtPrecio.Name = "TxtPrecio";
            this.TxtPrecio.Size = new System.Drawing.Size(231, 31);
            this.TxtPrecio.TabIndex = 7;
            // 
            // TxtImpuesto
            // 
            this.TxtImpuesto.Location = new System.Drawing.Point(630, 165);
            this.TxtImpuesto.Name = "TxtImpuesto";
            this.TxtImpuesto.Size = new System.Drawing.Size(231, 31);
            this.TxtImpuesto.TabIndex = 8;
            // 
            // TxtPagoTotal
            // 
            this.TxtPagoTotal.Location = new System.Drawing.Point(943, 165);
            this.TxtPagoTotal.Name = "TxtPagoTotal";
            this.TxtPagoTotal.Size = new System.Drawing.Size(231, 31);
            this.TxtPagoTotal.TabIndex = 9;
            // 
            // TxtFirmaDelVendedor
            // 
            this.TxtFirmaDelVendedor.Location = new System.Drawing.Point(25, 299);
            this.TxtFirmaDelVendedor.Name = "TxtFirmaDelVendedor";
            this.TxtFirmaDelVendedor.Size = new System.Drawing.Size(231, 31);
            this.TxtFirmaDelVendedor.TabIndex = 10;
            // 
            // LblNumeroDeFactura
            // 
            this.LblNumeroDeFactura.AutoSize = true;
            this.LblNumeroDeFactura.Location = new System.Drawing.Point(39, 124);
            this.LblNumeroDeFactura.Name = "LblNumeroDeFactura";
            this.LblNumeroDeFactura.Size = new System.Drawing.Size(187, 25);
            this.LblNumeroDeFactura.TabIndex = 11;
            this.LblNumeroDeFactura.Text = "NumeroDeFactura";
            // 
            // LblPrecio
            // 
            this.LblPrecio.AutoSize = true;
            this.LblPrecio.Location = new System.Drawing.Point(401, 124);
            this.LblPrecio.Name = "LblPrecio";
            this.LblPrecio.Size = new System.Drawing.Size(73, 25);
            this.LblPrecio.TabIndex = 12;
            this.LblPrecio.Text = "Precio";
            // 
            // LblImpuesto
            // 
            this.LblImpuesto.AutoSize = true;
            this.LblImpuesto.Location = new System.Drawing.Point(693, 124);
            this.LblImpuesto.Name = "LblImpuesto";
            this.LblImpuesto.Size = new System.Drawing.Size(99, 25);
            this.LblImpuesto.TabIndex = 13;
            this.LblImpuesto.Text = "Impuesto";
            this.LblImpuesto.Click += new System.EventHandler(this.LblImpuesto_Click);
            // 
            // TxtFecha
            // 
            this.TxtFecha.Location = new System.Drawing.Point(329, 299);
            this.TxtFecha.Name = "TxtFecha";
            this.TxtFecha.Size = new System.Drawing.Size(231, 31);
            this.TxtFecha.TabIndex = 14;
            // 
            // LblPagoTotal
            // 
            this.LblPagoTotal.AutoSize = true;
            this.LblPagoTotal.Location = new System.Drawing.Point(998, 124);
            this.LblPagoTotal.Name = "LblPagoTotal";
            this.LblPagoTotal.Size = new System.Drawing.Size(110, 25);
            this.LblPagoTotal.TabIndex = 15;
            this.LblPagoTotal.Text = "PagoTotal";
            // 
            // lblFirmaDelVendedor
            // 
            this.lblFirmaDelVendedor.AutoSize = true;
            this.lblFirmaDelVendedor.Location = new System.Drawing.Point(39, 259);
            this.lblFirmaDelVendedor.Name = "lblFirmaDelVendedor";
            this.lblFirmaDelVendedor.Size = new System.Drawing.Size(191, 25);
            this.lblFirmaDelVendedor.TabIndex = 16;
            this.lblFirmaDelVendedor.Text = "FirmaDelVendedor";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(402, 245);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(72, 25);
            this.lblFecha.TabIndex = 17;
            this.lblFecha.Text = "Fecha";
            // 
            // DtpFecha
            // 
            this.DtpFecha.CustomFormat = "MM-dd-yyyy";
            this.DtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtpFecha.Location = new System.Drawing.Point(592, 297);
            this.DtpFecha.Name = "DtpFecha";
            this.DtpFecha.Size = new System.Drawing.Size(200, 31);
            this.DtpFecha.TabIndex = 18;
            // 
            // FrmVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.ClientSize = new System.Drawing.Size(1371, 802);
            this.Controls.Add(this.DtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblFirmaDelVendedor);
            this.Controls.Add(this.LblPagoTotal);
            this.Controls.Add(this.TxtFecha);
            this.Controls.Add(this.LblImpuesto);
            this.Controls.Add(this.LblPrecio);
            this.Controls.Add(this.LblNumeroDeFactura);
            this.Controls.Add(this.TxtFirmaDelVendedor);
            this.Controls.Add(this.TxtPagoTotal);
            this.Controls.Add(this.TxtImpuesto);
            this.Controls.Add(this.TxtPrecio);
            this.Controls.Add(this.TxtNumeroFactura);
            this.Controls.Add(this.Btn_Seguir);
            this.Controls.Add(this.Btn_Eliminar);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.Btn_Nuevo);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ventas";
            this.Load += new System.EventHandler(this.FrmVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Btn_Nuevo;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button Btn_Eliminar;
        private System.Windows.Forms.Button Btn_Seguir;
        private System.Windows.Forms.TextBox TxtNumeroFactura;
        private System.Windows.Forms.TextBox TxtPrecio;
        private System.Windows.Forms.TextBox TxtImpuesto;
        private System.Windows.Forms.TextBox TxtPagoTotal;
        private System.Windows.Forms.TextBox TxtFirmaDelVendedor;
        private System.Windows.Forms.Label LblNumeroDeFactura;
        private System.Windows.Forms.Label LblPrecio;
        private System.Windows.Forms.Label LblImpuesto;
        private System.Windows.Forms.TextBox TxtFecha;
        private System.Windows.Forms.Label LblPagoTotal;
        private System.Windows.Forms.Label lblFirmaDelVendedor;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker DtpFecha;
    }
}
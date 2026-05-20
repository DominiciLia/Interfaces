namespace frmCRUD
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtIDCliente = new System.Windows.Forms.TextBox();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.txtApellidoCliente = new System.Windows.Forms.TextBox();
            this.TxtProductoID = new System.Windows.Forms.TextBox();
            this.txtCiudadCliente = new System.Windows.Forms.TextBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtClienteIDProd = new System.Windows.Forms.TextBox();
            this.txtNomProducto = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnSalvarCliente = new System.Windows.Forms.Button();
            this.btnUpdateCliente = new System.Windows.Forms.Button();
            this.btnEliminarCliente = new System.Windows.Forms.Button();
            this.btnRefrescarCliente = new System.Windows.Forms.Button();
            this.btnRefrescarProducto = new System.Windows.Forms.Button();
            this.btnDeleteProducto = new System.Windows.Forms.Button();
            this.btnUpdateProducto = new System.Windows.Forms.Button();
            this.btnSalvarProducto = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(56, 587);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(931, 592);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cinzel Decorative", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(469, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1272, 115);
            this.label1.TabIndex = 2;
            this.label1.Text = "CRUD con Interfaces";
            // 
            // txtIDCliente
            // 
            this.txtIDCliente.Location = new System.Drawing.Point(400, 282);
            this.txtIDCliente.Name = "txtIDCliente";
            this.txtIDCliente.ReadOnly = true;
            this.txtIDCliente.Size = new System.Drawing.Size(250, 31);
            this.txtIDCliente.TabIndex = 3;
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.Location = new System.Drawing.Point(400, 363);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.Size = new System.Drawing.Size(250, 31);
            this.txtNombreCliente.TabIndex = 4;
            // 
            // txtApellidoCliente
            // 
            this.txtApellidoCliente.Location = new System.Drawing.Point(400, 438);
            this.txtApellidoCliente.Name = "txtApellidoCliente";
            this.txtApellidoCliente.Size = new System.Drawing.Size(250, 31);
            this.txtApellidoCliente.TabIndex = 5;
            // 
            // TxtProductoID
            // 
            this.TxtProductoID.Location = new System.Drawing.Point(1468, 259);
            this.TxtProductoID.Name = "TxtProductoID";
            this.TxtProductoID.ReadOnly = true;
            this.TxtProductoID.Size = new System.Drawing.Size(250, 31);
            this.TxtProductoID.TabIndex = 6;
            // 
            // txtCiudadCliente
            // 
            this.txtCiudadCliente.Location = new System.Drawing.Point(400, 513);
            this.txtCiudadCliente.Name = "txtCiudadCliente";
            this.txtCiudadCliente.Size = new System.Drawing.Size(250, 31);
            this.txtCiudadCliente.TabIndex = 7;
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(1468, 529);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(250, 31);
            this.txtCantidad.TabIndex = 8;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(1468, 468);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(250, 31);
            this.txtPrecio.TabIndex = 9;
            // 
            // txtClienteIDProd
            // 
            this.txtClienteIDProd.Location = new System.Drawing.Point(1468, 393);
            this.txtClienteIDProd.Name = "txtClienteIDProd";
            this.txtClienteIDProd.Size = new System.Drawing.Size(250, 31);
            this.txtClienteIDProd.TabIndex = 10;
            // 
            // txtNomProducto
            // 
            this.txtNomProducto.Location = new System.Drawing.Point(1468, 328);
            this.txtNomProducto.Name = "txtNomProducto";
            this.txtNomProducto.Size = new System.Drawing.Size(250, 31);
            this.txtNomProducto.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(258, 284);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 25);
            this.label2.TabIndex = 12;
            this.label2.Text = "ClienteID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(258, 359);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 25);
            this.label3.TabIndex = 13;
            this.label3.Text = "Nombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(258, 434);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 25);
            this.label4.TabIndex = 14;
            this.label4.Text = "Apellido";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(258, 509);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 25);
            this.label5.TabIndex = 15;
            this.label5.Text = "Ciudad";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cinzel Decorative Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(427, 196);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(191, 38);
            this.label6.TabIndex = 16;
            this.label6.Text = "Clientes";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1308, 535);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 25);
            this.label7.TabIndex = 20;
            this.label7.Text = "Cantidad";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(1347, 466);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 25);
            this.label8.TabIndex = 19;
            this.label8.Text = "Precio";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(1203, 328);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(236, 25);
            this.label9.TabIndex = 18;
            this.label9.Text = "Nombre Producto";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1310, 397);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(129, 25);
            this.label10.TabIndex = 17;
            this.label10.Text = "ClienteID";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cinzel Decorative", 7.874999F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(1276, 259);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(163, 25);
            this.label11.TabIndex = 21;
            this.label11.Text = "ProductoID";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Cinzel Decorative Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1461, 192);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(246, 38);
            this.label12.TabIndex = 22;
            this.label12.Text = "Productos";
            // 
            // btnSalvarCliente
            // 
            this.btnSalvarCliente.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvarCliente.Location = new System.Drawing.Point(718, 274);
            this.btnSalvarCliente.Name = "btnSalvarCliente";
            this.btnSalvarCliente.Size = new System.Drawing.Size(136, 55);
            this.btnSalvarCliente.TabIndex = 23;
            this.btnSalvarCliente.Text = "Save";
            this.btnSalvarCliente.UseVisualStyleBackColor = true;
            this.btnSalvarCliente.Click += new System.EventHandler(this.btnSalvarCliente_Click);
            // 
            // btnUpdateCliente
            // 
            this.btnUpdateCliente.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCliente.Location = new System.Drawing.Point(718, 349);
            this.btnUpdateCliente.Name = "btnUpdateCliente";
            this.btnUpdateCliente.Size = new System.Drawing.Size(136, 55);
            this.btnUpdateCliente.TabIndex = 24;
            this.btnUpdateCliente.Text = "Update";
            this.btnUpdateCliente.UseVisualStyleBackColor = true;
            this.btnUpdateCliente.Click += new System.EventHandler(this.btnUpdateCliente_Click);
            // 
            // btnEliminarCliente
            // 
            this.btnEliminarCliente.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarCliente.Location = new System.Drawing.Point(718, 499);
            this.btnEliminarCliente.Name = "btnEliminarCliente";
            this.btnEliminarCliente.Size = new System.Drawing.Size(136, 55);
            this.btnEliminarCliente.TabIndex = 25;
            this.btnEliminarCliente.Text = "Delete";
            this.btnEliminarCliente.UseVisualStyleBackColor = true;
            this.btnEliminarCliente.Click += new System.EventHandler(this.btnEliminarCliente_Click);
            // 
            // btnRefrescarCliente
            // 
            this.btnRefrescarCliente.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefrescarCliente.Location = new System.Drawing.Point(718, 424);
            this.btnRefrescarCliente.Name = "btnRefrescarCliente";
            this.btnRefrescarCliente.Size = new System.Drawing.Size(136, 55);
            this.btnRefrescarCliente.TabIndex = 26;
            this.btnRefrescarCliente.Text = "View";
            this.btnRefrescarCliente.UseVisualStyleBackColor = true;
            this.btnRefrescarCliente.Click += new System.EventHandler(this.btnRefrescarCliente_Click);
            // 
            // btnRefrescarProducto
            // 
            this.btnRefrescarProducto.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefrescarProducto.Location = new System.Drawing.Point(1773, 414);
            this.btnRefrescarProducto.Name = "btnRefrescarProducto";
            this.btnRefrescarProducto.Size = new System.Drawing.Size(136, 55);
            this.btnRefrescarProducto.TabIndex = 30;
            this.btnRefrescarProducto.Text = "View";
            this.btnRefrescarProducto.UseVisualStyleBackColor = true;
            this.btnRefrescarProducto.Click += new System.EventHandler(this.btnRefrescarProducto_Click);
            // 
            // btnDeleteProducto
            // 
            this.btnDeleteProducto.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProducto.Location = new System.Drawing.Point(1773, 489);
            this.btnDeleteProducto.Name = "btnDeleteProducto";
            this.btnDeleteProducto.Size = new System.Drawing.Size(136, 55);
            this.btnDeleteProducto.TabIndex = 29;
            this.btnDeleteProducto.Text = "Delete";
            this.btnDeleteProducto.UseVisualStyleBackColor = true;
            this.btnDeleteProducto.Click += new System.EventHandler(this.btnDeleteProducto_Click);
            // 
            // btnUpdateProducto
            // 
            this.btnUpdateProducto.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProducto.Location = new System.Drawing.Point(1773, 339);
            this.btnUpdateProducto.Name = "btnUpdateProducto";
            this.btnUpdateProducto.Size = new System.Drawing.Size(136, 55);
            this.btnUpdateProducto.TabIndex = 28;
            this.btnUpdateProducto.Text = "Update";
            this.btnUpdateProducto.UseVisualStyleBackColor = true;
            this.btnUpdateProducto.Click += new System.EventHandler(this.btnUpdateProducto_Click);
            // 
            // btnSalvarProducto
            // 
            this.btnSalvarProducto.Font = new System.Drawing.Font("Cinzel", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvarProducto.Location = new System.Drawing.Point(1773, 264);
            this.btnSalvarProducto.Name = "btnSalvarProducto";
            this.btnSalvarProducto.Size = new System.Drawing.Size(136, 55);
            this.btnSalvarProducto.TabIndex = 27;
            this.btnSalvarProducto.Text = "Save";
            this.btnSalvarProducto.UseVisualStyleBackColor = true;
            this.btnSalvarProducto.Click += new System.EventHandler(this.btnSalvarProducto_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(1105, 587);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 82;
            this.dataGridView2.RowTemplate.Height = 33;
            this.dataGridView2.Size = new System.Drawing.Size(931, 592);
            this.dataGridView2.TabIndex = 31;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2173, 1295);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnRefrescarProducto);
            this.Controls.Add(this.btnDeleteProducto);
            this.Controls.Add(this.btnUpdateProducto);
            this.Controls.Add(this.btnSalvarProducto);
            this.Controls.Add(this.btnRefrescarCliente);
            this.Controls.Add(this.btnEliminarCliente);
            this.Controls.Add(this.btnUpdateCliente);
            this.Controls.Add(this.btnSalvarCliente);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNomProducto);
            this.Controls.Add(this.txtClienteIDProd);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtCiudadCliente);
            this.Controls.Add(this.TxtProductoID);
            this.Controls.Add(this.txtApellidoCliente);
            this.Controls.Add(this.txtNombreCliente);
            this.Controls.Add(this.txtIDCliente);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIDCliente;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.TextBox txtApellidoCliente;
        private System.Windows.Forms.TextBox TxtProductoID;
        private System.Windows.Forms.TextBox txtCiudadCliente;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtClienteIDProd;
        private System.Windows.Forms.TextBox txtNomProducto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnSalvarCliente;
        private System.Windows.Forms.Button btnUpdateCliente;
        private System.Windows.Forms.Button btnEliminarCliente;
        private System.Windows.Forms.Button btnRefrescarCliente;
        private System.Windows.Forms.Button btnRefrescarProducto;
        private System.Windows.Forms.Button btnDeleteProducto;
        private System.Windows.Forms.Button btnUpdateProducto;
        private System.Windows.Forms.Button btnSalvarProducto;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}


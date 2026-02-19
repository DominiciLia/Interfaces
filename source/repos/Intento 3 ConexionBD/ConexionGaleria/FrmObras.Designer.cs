namespace ConexionGaleria
{
    partial class FrmObras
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
            this.lbl_IdObra = new System.Windows.Forms.Label();
            this.Txt_Id = new System.Windows.Forms.TextBox();
            this.Lbl_TituloObra = new System.Windows.Forms.Label();
            this.Txt_Titulo = new System.Windows.Forms.TextBox();
            this.Txt_Nombre = new System.Windows.Forms.TextBox();
            this.Lbl_NombreArtista = new System.Windows.Forms.Label();
            this.Txt_Apellido = new System.Windows.Forms.TextBox();
            this.Lbl_ApellidoArtista = new System.Windows.Forms.Label();
            this.Btn_Nuevo = new System.Windows.Forms.Button();
            this.Btn_Eliminar = new System.Windows.Forms.Button();
            this.Btn_Crear = new System.Windows.Forms.Button();
            this.Btn_SiguienteFrm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 459);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1528, 399);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // lbl_IdObra
            // 
            this.lbl_IdObra.AutoSize = true;
            this.lbl_IdObra.Font = new System.Drawing.Font("Garamond", 10.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IdObra.Location = new System.Drawing.Point(344, 237);
            this.lbl_IdObra.Name = "lbl_IdObra";
            this.lbl_IdObra.Size = new System.Drawing.Size(112, 33);
            this.lbl_IdObra.TabIndex = 1;
            this.lbl_IdObra.Text = "Id Obra";
            // 
            // Txt_Id
            // 
            this.Txt_Id.Font = new System.Drawing.Font("Garamond", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Id.Location = new System.Drawing.Point(284, 286);
            this.Txt_Id.MaxLength = 1000;
            this.Txt_Id.Name = "Txt_Id";
            this.Txt_Id.Size = new System.Drawing.Size(217, 31);
            this.Txt_Id.TabIndex = 2;
            // 
            // Lbl_TituloObra
            // 
            this.Lbl_TituloObra.AutoSize = true;
            this.Lbl_TituloObra.Font = new System.Drawing.Font("Garamond", 10.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_TituloObra.Location = new System.Drawing.Point(569, 237);
            this.Lbl_TituloObra.Name = "Lbl_TituloObra";
            this.Lbl_TituloObra.Size = new System.Drawing.Size(161, 33);
            this.Lbl_TituloObra.TabIndex = 3;
            this.Lbl_TituloObra.Text = "Titulo Obra";
            // 
            // Txt_Titulo
            // 
            this.Txt_Titulo.Font = new System.Drawing.Font("Garamond", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Titulo.Location = new System.Drawing.Point(531, 286);
            this.Txt_Titulo.Name = "Txt_Titulo";
            this.Txt_Titulo.Size = new System.Drawing.Size(217, 31);
            this.Txt_Titulo.TabIndex = 2;
            // 
            // Txt_Nombre
            // 
            this.Txt_Nombre.Font = new System.Drawing.Font("Garamond", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Nombre.Location = new System.Drawing.Point(776, 286);
            this.Txt_Nombre.Name = "Txt_Nombre";
            this.Txt_Nombre.Size = new System.Drawing.Size(217, 31);
            this.Txt_Nombre.TabIndex = 2;
            // 
            // Lbl_NombreArtista
            // 
            this.Lbl_NombreArtista.AutoSize = true;
            this.Lbl_NombreArtista.Font = new System.Drawing.Font("Garamond", 10.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreArtista.Location = new System.Drawing.Point(787, 237);
            this.Lbl_NombreArtista.Name = "Lbl_NombreArtista";
            this.Lbl_NombreArtista.Size = new System.Drawing.Size(206, 33);
            this.Lbl_NombreArtista.TabIndex = 3;
            this.Lbl_NombreArtista.Text = "Nombre Artista";
            // 
            // Txt_Apellido
            // 
            this.Txt_Apellido.Font = new System.Drawing.Font("Garamond", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Apellido.Location = new System.Drawing.Point(1007, 286);
            this.Txt_Apellido.Name = "Txt_Apellido";
            this.Txt_Apellido.Size = new System.Drawing.Size(217, 31);
            this.Txt_Apellido.TabIndex = 2;
            // 
            // Lbl_ApellidoArtista
            // 
            this.Lbl_ApellidoArtista.AutoSize = true;
            this.Lbl_ApellidoArtista.Font = new System.Drawing.Font("Garamond", 10.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_ApellidoArtista.Location = new System.Drawing.Point(1017, 237);
            this.Lbl_ApellidoArtista.Name = "Lbl_ApellidoArtista";
            this.Lbl_ApellidoArtista.Size = new System.Drawing.Size(207, 33);
            this.Lbl_ApellidoArtista.TabIndex = 3;
            this.Lbl_ApellidoArtista.Text = "Apellido Artista";
            // 
            // Btn_Nuevo
            // 
            this.Btn_Nuevo.Location = new System.Drawing.Point(501, 378);
            this.Btn_Nuevo.Name = "Btn_Nuevo";
            this.Btn_Nuevo.Size = new System.Drawing.Size(151, 55);
            this.Btn_Nuevo.TabIndex = 4;
            this.Btn_Nuevo.Text = "Nuevo";
            this.Btn_Nuevo.UseVisualStyleBackColor = true;
            this.Btn_Nuevo.Click += new System.EventHandler(this.Btn_Nuevo_Click);
            // 
            // Btn_Eliminar
            // 
            this.Btn_Eliminar.Location = new System.Drawing.Point(875, 378);
            this.Btn_Eliminar.Name = "Btn_Eliminar";
            this.Btn_Eliminar.Size = new System.Drawing.Size(151, 55);
            this.Btn_Eliminar.TabIndex = 4;
            this.Btn_Eliminar.Text = "Eliminar";
            this.Btn_Eliminar.UseVisualStyleBackColor = true;
            this.Btn_Eliminar.Click += new System.EventHandler(this.Btn_Eliminar_Click);
            // 
            // Btn_Crear
            // 
            this.Btn_Crear.Location = new System.Drawing.Point(686, 378);
            this.Btn_Crear.Name = "Btn_Crear";
            this.Btn_Crear.Size = new System.Drawing.Size(153, 55);
            this.Btn_Crear.TabIndex = 6;
            this.Btn_Crear.Text = "Insertar";
            this.Btn_Crear.UseVisualStyleBackColor = true;
            this.Btn_Crear.Click += new System.EventHandler(this.Btn_Crear_Click);
            // 
            // Btn_SiguienteFrm
            // 
            this.Btn_SiguienteFrm.Location = new System.Drawing.Point(686, 84);
            this.Btn_SiguienteFrm.Name = "Btn_SiguienteFrm";
            this.Btn_SiguienteFrm.Size = new System.Drawing.Size(153, 74);
            this.Btn_SiguienteFrm.TabIndex = 0;
            this.Btn_SiguienteFrm.Text = "Seguir";
            this.Btn_SiguienteFrm.UseVisualStyleBackColor = true;
            this.Btn_SiguienteFrm.Click += new System.EventHandler(this.Btn_SiguienteFrm_Click);
            // 
            // FrmObras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.ClientSize = new System.Drawing.Size(1526, 870);
            this.Controls.Add(this.Btn_SiguienteFrm);
            this.Controls.Add(this.Btn_Crear);
            this.Controls.Add(this.Btn_Eliminar);
            this.Controls.Add(this.Btn_Nuevo);
            this.Controls.Add(this.Lbl_ApellidoArtista);
            this.Controls.Add(this.Lbl_NombreArtista);
            this.Controls.Add(this.Lbl_TituloObra);
            this.Controls.Add(this.Txt_Apellido);
            this.Controls.Add(this.Txt_Nombre);
            this.Controls.Add(this.Txt_Titulo);
            this.Controls.Add(this.Txt_Id);
            this.Controls.Add(this.lbl_IdObra);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmObras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Obras";
            this.Load += new System.EventHandler(this.FrmObras_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_IdObra;
        private System.Windows.Forms.TextBox Txt_Id;
        private System.Windows.Forms.Label Lbl_TituloObra;
        private System.Windows.Forms.TextBox Txt_Titulo;
        private System.Windows.Forms.TextBox Txt_Nombre;
        private System.Windows.Forms.Label Lbl_NombreArtista;
        private System.Windows.Forms.TextBox Txt_Apellido;
        private System.Windows.Forms.Label Lbl_ApellidoArtista;
        private System.Windows.Forms.Button Btn_Nuevo;
        private System.Windows.Forms.Button Btn_Eliminar;
        private System.Windows.Forms.Button Btn_Crear;
        private System.Windows.Forms.Button Btn_SiguienteFrm;
    }
}
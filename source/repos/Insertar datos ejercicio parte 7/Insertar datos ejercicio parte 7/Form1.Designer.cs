namespace Insertar_datos_ejercicio_parte_7
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            Lbl_Nombre = new Label();
            Txb_Nombre = new TextBox();
            Txt_Edad = new TextBox();
            Lbl_Edad = new Label();
            pictureBox2 = new PictureBox();
            Lbl_MostrarClientes = new Label();
            pictureBox3 = new PictureBox();
            btn_Mostrar = new Button();
            Btn_guardar = new Button();
            Listbox_Mostrar = new ListBox();
            Lbl_Mensaje = new Label();
            Btn_Mostrar2 = new Button();
            dgvDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 22.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(465, 77);
            label1.TabIndex = 0;
            label1.Text = "Registro Clientes";
            label1.UseWaitCursor = true;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.descarga__16_;
            pictureBox1.Location = new Point(141, 104);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(225, 165);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.UseWaitCursor = true;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Lbl_Nombre
            // 
            Lbl_Nombre.AutoSize = true;
            Lbl_Nombre.Font = new Font("Lucida Handwriting", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Nombre.Location = new Point(179, 283);
            Lbl_Nombre.Name = "Lbl_Nombre";
            Lbl_Nombre.Size = new Size(149, 37);
            Lbl_Nombre.TabIndex = 2;
            Lbl_Nombre.Text = "Nombre";
            Lbl_Nombre.UseWaitCursor = true;
            // 
            // Txb_Nombre
            // 
            Txb_Nombre.Location = new Point(141, 336);
            Txb_Nombre.MaxLength = 35;
            Txb_Nombre.Name = "Txb_Nombre";
            Txb_Nombre.Size = new Size(225, 39);
            Txb_Nombre.TabIndex = 3;
            Txb_Nombre.UseWaitCursor = true;
            // 
            // Txt_Edad
            // 
            Txt_Edad.Location = new Point(141, 469);
            Txt_Edad.MaxLength = 3;
            Txt_Edad.Name = "Txt_Edad";
            Txt_Edad.Size = new Size(225, 39);
            Txt_Edad.TabIndex = 4;
            Txt_Edad.UseWaitCursor = true;
            Txt_Edad.TextChanged += textBox2_TextChanged;
            // 
            // Lbl_Edad
            // 
            Lbl_Edad.AutoSize = true;
            Lbl_Edad.Font = new Font("Lucida Handwriting", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Edad.Location = new Point(190, 408);
            Lbl_Edad.Name = "Lbl_Edad";
            Lbl_Edad.Size = new Size(108, 37);
            Lbl_Edad.TabIndex = 5;
            Lbl_Edad.Text = "Edad";
            Lbl_Edad.UseWaitCursor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = Properties.Resources.Linea_divisora1;
            pictureBox2.Location = new Point(503, 27);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(320, 587);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            pictureBox2.UseWaitCursor = true;
            // 
            // Lbl_MostrarClientes
            // 
            Lbl_MostrarClientes.AutoSize = true;
            Lbl_MostrarClientes.Font = new Font("Tempus Sans ITC", 22.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Lbl_MostrarClientes.Location = new Point(1049, 11);
            Lbl_MostrarClientes.Name = "Lbl_MostrarClientes";
            Lbl_MostrarClientes.Size = new Size(455, 77);
            Lbl_MostrarClientes.TabIndex = 7;
            Lbl_MostrarClientes.Text = "Mostrar Clientes";
            Lbl_MostrarClientes.UseWaitCursor = true;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(1206, 104);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(166, 156);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            pictureBox3.UseWaitCursor = true;
            // 
            // btn_Mostrar
            // 
            btn_Mostrar.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btn_Mostrar.Location = new Point(999, 283);
            btn_Mostrar.Name = "btn_Mostrar";
            btn_Mostrar.Size = new Size(150, 46);
            btn_Mostrar.TabIndex = 9;
            btn_Mostrar.Text = "Mostrar";
            btn_Mostrar.UseVisualStyleBackColor = true;
            btn_Mostrar.UseWaitCursor = true;
            btn_Mostrar.Click += btn_Mostrar_Click;
            // 
            // Btn_guardar
            // 
            Btn_guardar.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Btn_guardar.Location = new Point(178, 550);
            Btn_guardar.Name = "Btn_guardar";
            Btn_guardar.Size = new Size(150, 46);
            Btn_guardar.TabIndex = 10;
            Btn_guardar.Text = "Guardar";
            Btn_guardar.UseVisualStyleBackColor = true;
            Btn_guardar.UseWaitCursor = true;
            Btn_guardar.Click += Btn_guardar_Click;
            // 
            // Listbox_Mostrar
            // 
            Listbox_Mostrar.FormattingEnabled = true;
            Listbox_Mostrar.Location = new Point(928, 352);
            Listbox_Mostrar.Name = "Listbox_Mostrar";
            Listbox_Mostrar.Size = new Size(290, 292);
            Listbox_Mostrar.TabIndex = 11;
            Listbox_Mostrar.UseWaitCursor = true;
            // 
            // Lbl_Mensaje
            // 
            Lbl_Mensaje.AutoSize = true;
            Lbl_Mensaje.Font = new Font("Modern No. 20", 8.999999F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Lbl_Mensaje.Location = new Point(69, 619);
            Lbl_Mensaje.Name = "Lbl_Mensaje";
            Lbl_Mensaje.Size = new Size(0, 25);
            Lbl_Mensaje.TabIndex = 12;
            Lbl_Mensaje.UseWaitCursor = true;
            // 
            // Btn_Mostrar2
            // 
            Btn_Mostrar2.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Btn_Mostrar2.Location = new Point(1464, 283);
            Btn_Mostrar2.Name = "Btn_Mostrar2";
            Btn_Mostrar2.Size = new Size(150, 46);
            Btn_Mostrar2.TabIndex = 14;
            Btn_Mostrar2.Text = "Mostrar";
            Btn_Mostrar2.UseVisualStyleBackColor = true;
            Btn_Mostrar2.UseWaitCursor = true;
            Btn_Mostrar2.Click += Btn_Mostrar2_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(1318, 352);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 82;
            dgvDatos.Size = new Size(480, 300);
            dgvDatos.TabIndex = 15;
            dgvDatos.UseWaitCursor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1949, 679);
            Controls.Add(dgvDatos);
            Controls.Add(Btn_Mostrar2);
            Controls.Add(Lbl_Mensaje);
            Controls.Add(Listbox_Mostrar);
            Controls.Add(Btn_guardar);
            Controls.Add(btn_Mostrar);
            Controls.Add(pictureBox3);
            Controls.Add(Lbl_MostrarClientes);
            Controls.Add(pictureBox2);
            Controls.Add(Lbl_Edad);
            Controls.Add(Txt_Edad);
            Controls.Add(Txb_Nombre);
            Controls.Add(Lbl_Nombre);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            UseWaitCursor = true;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label Lbl_Nombre;
        private TextBox Txb_Nombre;
        private TextBox Txt_Edad;
        private Label Lbl_Edad;
        private PictureBox pictureBox2;
        private Label Lbl_MostrarClientes;
        private PictureBox pictureBox3;
        private Button btn_Mostrar;
        private Button Btn_guardar;
        private ListBox Listbox_Mostrar;
        private Label Lbl_Mensaje;
        private Button Btn_Mostrar2;
        private DataGridView dgvDatos;
    }
}

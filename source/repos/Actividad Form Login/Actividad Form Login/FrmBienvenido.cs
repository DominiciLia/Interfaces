using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_Form_Login
{
    public partial class FrmBienvenido : Form
    {
        public FrmBienvenido(string nombre)
        {
            InitializeComponent();

            Lbl_NombreUsuario.Text = nombre;
        }

        private void FrmBienvenido_Load(object sender, EventArgs e)
        {
            //Lbl_NombreUsuario 
        }

    }
}
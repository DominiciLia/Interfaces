using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionGaleria.Principal
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void Btn_Empezar_Click(object sender, EventArgs e)
        {
           FrmObras FormObra = new FrmObras();
            this.Hide();
             FormObra.Show();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

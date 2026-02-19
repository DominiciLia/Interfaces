using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejericio_Cambio_de_Monedas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Btn_Calcular_Click(object sender, EventArgs e)
        {
            int resultadopeso1 = Convert.ToInt32(Txt_Cantidad.Text) / 1;
            int resultadopeso5 = Convert.ToInt32(Txt_Cantidad.Text) / 5;
            int resultadopeso10 = Convert.ToInt32(Txt_Cantidad.Text) / 10;
            int resultadopeso25 = Convert.ToInt32(Txt_Cantidad.Text) / 25;
            int resultadopeso50 = Convert.ToInt32(Txt_Cantidad.Text) / 50;
            int resultadopeso100 = Convert.ToInt32(Txt_Cantidad.Text) / 100;
            int resultadopeso200 = Convert.ToInt32(Txt_Cantidad.Text) / 200;
            int resultadopeso500 = Convert.ToInt32(Txt_Cantidad.Text) / 500;
            int resultadopeso1000 = Convert.ToInt32(Txt_Cantidad.Text) / 1000;
            int resultadopeso2000 = Convert.ToInt32(Txt_Cantidad.Text) / 2000;

            Lbl_1moneda.Text = $"{resultadopeso1}";
            lbl_Modena5.Text = $"{resultadopeso5}";
            LblMoneda10.Text = $"{resultadopeso10}";
            LblMoneda25.Text = $"{resultadopeso25}";
            LblMoneda50.Text = $"{resultadopeso50}";
            lblMoneda100.Text = $"{resultadopeso100}";
            LblMoneda200.Text = $"{resultadopeso200}";
            lblMoneda500.Text = $"{resultadopeso500}";
            lblMoneda1000.Text = $"{resultadopeso1000}";
            LblMoneda2000.Text = $"{resultadopeso2000}";
        }

        
    }
}

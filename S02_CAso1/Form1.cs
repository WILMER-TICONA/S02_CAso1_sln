using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace S02_CAso1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //declaracion de variables
            double donacion, CS, ES, CO, PM, ASC;

            //entrada de datos
            donacion = Convert.ToDouble(txtDonacion.Text);

            //proceso
            CS = donacion * 0.15;
            ES = donacion * 0.35;
            CO = 0.18 * (ES + CS);
            PM = 0.30 * CO;
            ASC = donacion - (CS + ES + CO + PM);

            //salida de datos
            txtR.Text = "Centro de salud: s/" +CS.ToString("F2") + Environment.NewLine +
                "Escuela: s/" +ES.ToString("F2") + Environment.NewLine +
                "Comedor: s/" +CO.ToString("F2") + Environment.NewLine +
                "Posta medica: s/" +PM.ToString("F2") + Environment.NewLine +
                "Ascilo: s/" +ASC.ToString("F2");

        }
    }
}

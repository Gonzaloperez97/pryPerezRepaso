using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryPerezRepaso
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] Usuarios = new string[10];
        Int32 INDICE = 0;

        private void btnCargar_Click(object sender, EventArgs e)
        { 
            if(INDICE < 10)
            {
                Usuarios[INDICE] = txtNombre.Text;
                INDICE++;
                MessageBox.Show("El dato se cargo correctamente");
                txtNombre.Text = "";

            }
            else
            {
                MessageBox.Show("No se pueden cargar mas datos");
            }
            
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            for (Int32 i = 0; i < INDICE; i++)
            {
                lstPersonas.Items.Add(Usuarios[i]);
            }
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            lstPersonas.Items.Clear();
            Int32 i = 0;

            while (i < INDICE) 

        }
    }
}

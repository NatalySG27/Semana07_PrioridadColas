using Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GUI
{
    public partial class Form1 : Form
    {
        ColaPrioridad cp = new ColaPrioridad();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Persona p = new Persona();

            p.nomb = txtNombre.Text;
            p.apell = txtApellido.Text;
            p.edad = int.Parse(txtEdad.Text);
            p.prio = cbPrioridad.Checked;

            cp.Encolar(p);
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Persona p = cp.Desencolar();
            if (p != null)
            {
                MessageBox.Show("Persona desencolada: \n" + p);
            }
            else
            {
                MessageBox.Show("Cola vacía");
            }
        }
    }
}

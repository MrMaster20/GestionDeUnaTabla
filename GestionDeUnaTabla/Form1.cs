using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeUnaTabla
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void juegosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.juegosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.juegosDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'juegosDataSet.Juegos' Puede moverla o quitarla según sea necesario.
            this.juegosTableAdapter.Fill(this.juegosDataSet.Juegos);

        }
        private void BotonInicio_Click(object sender, EventArgs e)
        {
            juegosBindingSource.MoveFirst();
        }

        private void BotonAtras_Click(object sender, EventArgs e)
        {
            juegosBindingSource.MovePrevious();
        }

        private void BotonSiguiente_Click(object sender, EventArgs e)
        {
            juegosBindingSource.MoveNext();
        }

        private void BotonFinal_Click(object sender, EventArgs e)
        {
            juegosBindingSource.MoveLast();
        }

        private void BotonMas_Click(object sender, EventArgs e)
        {
            juegosBindingSource.AddNew();
            fchLanzamientoDateTimePicker.Value = DateTime.Now;
        }

        private void LabeliD_Click(object sender, EventArgs e)
        {

        }
    }
}

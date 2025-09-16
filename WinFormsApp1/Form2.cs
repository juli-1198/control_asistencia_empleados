using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class formListaAsistencia : Form
    {
        public formListaAsistencia(List<Empleado> asistenciaEmpleados)
        {
            InitializeComponent();

            dgvListaAsistencia.DataSource = null; // Reinicia cualquier binding previo
            dgvListaAsistencia.DataSource = asistenciaEmpleados;
        }

        private void formListaAsistencia_Load(object sender, EventArgs e)
        {

        }
    }
}

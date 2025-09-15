namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            checkAusente.Checked = true;
            checkPresente.Checked = false;

            //confiuracion de fecha 
            fecha.Format = DateTimePickerFormat.Custom;
            fecha.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            fecha.Value = DateTime.Now; 
        }

        private void checkPresente_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkPresente.Checked)
            {
                checkAusente.Checked = false;
            }

        }

        private void checkAusente_CheckedChanged_1(object sender, EventArgs e)
        {

            if (checkAusente.Checked)
            {
                checkPresente.Checked = false;
            }
        }




        private void lbFecha_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarAsistencia_Click(object sender, EventArgs e)
        {
            bool asistencia = checkPresente.Checked;

            // Crear objeto Empleado
            Empleado emp = new Empleado(
                nombre.Text,
                pApellido.Text,
                segApellido.Text,
                documento.Text,
                cargo.Text,
                fecha.Value,
                asistencia
            );
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            nombre.Clear();
            pApellido.Clear();
            segApellido.Clear();
            documento.Clear();
            cargo.SelectedIndex = -1;
            fecha.Value = DateTime.Now;

            checkAusente.Checked = true;
            checkPresente.Checked = false;
        }
    }
}

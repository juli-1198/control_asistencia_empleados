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
            // Opciones de cargo
            cargo.Items.Add("Administrador");
            cargo.Items.Add("Auxiliar");
            cargo.Items.Add("Operario");
            cargo.Items.Add("Supervisor");
            cargo.Items.Add("Gerente");

            cargo.DropDownStyle = ComboBoxStyle.DropDownList;

            //check ausente predeterminado
            checkAusente.Checked = true;
            checkPresente.Checked = false;

            //confiuracion de fecha 
            fecha.Format = DateTimePickerFormat.Custom;
            fecha.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            fecha.Value = DateTime.Now; 
        }

        //controlar que solo un checkbox se marque, no los dos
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


        //lista que contiene los empleados registrados
        private List<Empleado> asistenciaEmpleados = new List<Empleado>();

        private void btnRegistrarAsistencia_Click(object sender, EventArgs e)
        {
            bool asistencia = checkPresente.Checked;

            // Validar que haya datos mínimos
            if (string.IsNullOrWhiteSpace(nombre.Text) ||
                string.IsNullOrWhiteSpace(pApellido.Text) ||
                string.IsNullOrWhiteSpace(segApellido.Text) ||
                string.IsNullOrWhiteSpace(documento.Text) ||
                cargo.SelectedItem == null)
            {
                MessageBox.Show("Por favor completa todos los datos.");
                return;
            }

            // Crear objeto Empleado - instancia
            Empleado emp = new Empleado(
                nombre.Text,
                pApellido.Text,
                segApellido.Text,
                documento.Text,
                cargo.Text,
                fecha.Value,
                asistencia
            );

            // Guardar en la lista 
            asistenciaEmpleados.Add(emp);

            MessageBox.Show("Empleado registrado correctamente");

            // Abrir la nueva ventana con el DataGridView
            formListaAsistencia ventana = new formListaAsistencia(asistenciaEmpleados);
            ventana.ShowDialog(); // ShowDialog = ventana modal (bloquea hasta cerrar)
        }



        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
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

namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbRegistroAsistencia = new Label();
            lbNombre = new Label();
            nombre = new TextBox();
            lbPApellido = new Label();
            pApellido = new TextBox();
            lbSegApellido = new Label();
            segApellido = new TextBox();
            lbDocumento = new Label();
            documento = new TextBox();
            lbCargo = new Label();
            cargo = new ComboBox();
            lbFecha = new Label();
            fecha = new DateTimePicker();
            lbAsistencia = new Label();
            checkPresente = new CheckBox();
            btnLimpiar = new Button();
            btnRegistrarAsistencia = new Button();
            btnSalir = new Button();
            checkAusente = new CheckBox();
            SuspendLayout();
            // 
            // lbRegistroAsistencia
            // 
            lbRegistroAsistencia.AutoSize = true;
            lbRegistroAsistencia.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbRegistroAsistencia.ForeColor = SystemColors.HotTrack;
            lbRegistroAsistencia.Location = new Point(273, 65);
            lbRegistroAsistencia.Name = "lbRegistroAsistencia";
            lbRegistroAsistencia.Size = new Size(227, 28);
            lbRegistroAsistencia.TabIndex = 0;
            lbRegistroAsistencia.Text = "Registro de Asistencia.";
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbNombre.Location = new Point(178, 123);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(65, 19);
            lbNombre.TabIndex = 1;
            lbNombre.Text = "Nombre";
            // 
            // nombre
            // 
            nombre.Location = new Point(178, 145);
            nombre.Name = "nombre";
            nombre.Size = new Size(180, 23);
            nombre.TabIndex = 2;
            // 
            // lbPApellido
            // 
            lbPApellido.AutoSize = true;
            lbPApellido.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbPApellido.Location = new Point(175, 171);
            lbPApellido.Name = "lbPApellido";
            lbPApellido.Size = new Size(114, 19);
            lbPApellido.TabIndex = 3;
            lbPApellido.Text = "Primer apellido";
            // 
            // pApellido
            // 
            pApellido.Location = new Point(178, 193);
            pApellido.Name = "pApellido";
            pApellido.Size = new Size(180, 23);
            pApellido.TabIndex = 4;
            // 
            // lbSegApellido
            // 
            lbSegApellido.AutoSize = true;
            lbSegApellido.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbSegApellido.Location = new Point(175, 219);
            lbSegApellido.Name = "lbSegApellido";
            lbSegApellido.Size = new Size(127, 19);
            lbSegApellido.TabIndex = 5;
            lbSegApellido.Text = "Segundo apellido";
            // 
            // segApellido
            // 
            segApellido.Location = new Point(175, 241);
            segApellido.Name = "segApellido";
            segApellido.Size = new Size(180, 23);
            segApellido.TabIndex = 6;
            // 
            // lbDocumento
            // 
            lbDocumento.AutoSize = true;
            lbDocumento.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbDocumento.Location = new Point(175, 267);
            lbDocumento.Name = "lbDocumento";
            lbDocumento.Size = new Size(86, 19);
            lbDocumento.TabIndex = 7;
            lbDocumento.Text = "Documento";
            // 
            // documento
            // 
            documento.Location = new Point(175, 289);
            documento.Name = "documento";
            documento.Size = new Size(180, 23);
            documento.TabIndex = 8;
            // 
            // lbCargo
            // 
            lbCargo.AutoSize = true;
            lbCargo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbCargo.Location = new Point(429, 123);
            lbCargo.Name = "lbCargo";
            lbCargo.Size = new Size(50, 19);
            lbCargo.TabIndex = 9;
            lbCargo.Text = "Cargo";
            // 
            // cargo
            // 
            cargo.FormattingEnabled = true;
            cargo.Location = new Point(429, 145);
            cargo.Name = "cargo";
            cargo.Size = new Size(180, 23);
            cargo.TabIndex = 10;
            // 
            // lbFecha
            // 
            lbFecha.AutoSize = true;
            lbFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbFecha.Location = new Point(432, 171);
            lbFecha.Name = "lbFecha";
            lbFecha.Size = new Size(47, 19);
            lbFecha.TabIndex = 11;
            lbFecha.Text = "Fecha";
            lbFecha.Click += lbFecha_Click;
            // 
            // fecha
            // 
            fecha.Location = new Point(432, 193);
            fecha.Name = "fecha";
            fecha.Size = new Size(180, 23);
            fecha.TabIndex = 12;
            fecha.ValueChanged += fecha_ValueChanged;
            // 
            // lbAsistencia
            // 
            lbAsistencia.AutoSize = true;
            lbAsistencia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbAsistencia.Location = new Point(432, 219);
            lbAsistencia.Name = "lbAsistencia";
            lbAsistencia.Size = new Size(75, 19);
            lbAsistencia.TabIndex = 13;
            lbAsistencia.Text = "Asistencia";
            // 
            // checkPresente
            // 
            checkPresente.AutoSize = true;
            checkPresente.Location = new Point(436, 241);
            checkPresente.Name = "checkPresente";
            checkPresente.Size = new Size(71, 19);
            checkPresente.TabIndex = 14;
            checkPresente.Text = "Presente";
            checkPresente.UseVisualStyleBackColor = true;
            checkPresente.CheckedChanged += checkPresente_CheckedChanged_1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(148, 357);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 25);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrarAsistencia
            // 
            btnRegistrarAsistencia.BackColor = SystemColors.HotTrack;
            btnRegistrarAsistencia.ForeColor = SystemColors.ControlLightLight;
            btnRegistrarAsistencia.Location = new Point(341, 357);
            btnRegistrarAsistencia.Name = "btnRegistrarAsistencia";
            btnRegistrarAsistencia.Size = new Size(100, 25);
            btnRegistrarAsistencia.TabIndex = 16;
            btnRegistrarAsistencia.Text = "Registrar";
            btnRegistrarAsistencia.UseVisualStyleBackColor = false;
            btnRegistrarAsistencia.Click += btnRegistrarAsistencia_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.ForeColor = SystemColors.ControlLightLight;
            btnSalir.Location = new Point(529, 357);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(100, 25);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // checkAusente
            // 
            checkAusente.AutoSize = true;
            checkAusente.Location = new Point(513, 241);
            checkAusente.Name = "checkAusente";
            checkAusente.Size = new Size(69, 19);
            checkAusente.TabIndex = 18;
            checkAusente.Text = "Ausente";
            checkAusente.UseVisualStyleBackColor = true;
            checkAusente.CheckedChanged += checkAusente_CheckedChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(checkAusente);
            Controls.Add(btnSalir);
            Controls.Add(btnRegistrarAsistencia);
            Controls.Add(btnLimpiar);
            Controls.Add(checkPresente);
            Controls.Add(lbAsistencia);
            Controls.Add(fecha);
            Controls.Add(lbFecha);
            Controls.Add(cargo);
            Controls.Add(lbCargo);
            Controls.Add(documento);
            Controls.Add(lbDocumento);
            Controls.Add(segApellido);
            Controls.Add(lbSegApellido);
            Controls.Add(pApellido);
            Controls.Add(lbPApellido);
            Controls.Add(nombre);
            Controls.Add(lbNombre);
            Controls.Add(lbRegistroAsistencia);
            Name = "Form1";
            Text = " ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbRegistroAsistencia;
        private Label lbNombre;
        private TextBox nombre;
        private Label lbPApellido;
        private TextBox pApellido;
        private Label lbSegApellido;
        private TextBox segApellido;
        private Label lbDocumento;
        private TextBox documento;
        private Label lbCargo;
        private ComboBox cargo;
        private Label lbFecha;
        private DateTimePicker fecha;
        private Label lbAsistencia;
        private CheckBox checkPresente;
        private Button btnLimpiar;
        private Button btnRegistrarAsistencia;
        private Button btnSalir;
        private CheckBox checkAusente;
    }
}

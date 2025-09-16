namespace WinFormsApp1
{
    partial class formListaAsistencia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvListaAsistencia = new DataGridView();
            lbListaEmpleados = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvListaAsistencia).BeginInit();
            SuspendLayout();
            // 
            // dgvListaAsistencia
            // 
            dgvListaAsistencia.BackgroundColor = SystemColors.Control;
            dgvListaAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaAsistencia.Location = new Point(48, 82);
            dgvListaAsistencia.Name = "dgvListaAsistencia";
            dgvListaAsistencia.Size = new Size(713, 327);
            dgvListaAsistencia.TabIndex = 0;
            // 
            // lbListaEmpleados
            // 
            lbListaEmpleados.AutoSize = true;
            lbListaEmpleados.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbListaEmpleados.ForeColor = SystemColors.HotTrack;
            lbListaEmpleados.Location = new Point(256, 29);
            lbListaEmpleados.Name = "lbListaEmpleados";
            lbListaEmpleados.Size = new Size(290, 25);
            lbListaEmpleados.TabIndex = 1;
            lbListaEmpleados.Text = "Lista de Empleados registrados.";
            // 
            // formListaAsistencia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbListaEmpleados);
            Controls.Add(dgvListaAsistencia);
            Name = "formListaAsistencia";
            Text = "Form2";
            Load += formListaAsistencia_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListaAsistencia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvListaAsistencia;
        private Label lbListaEmpleados;
    }
}
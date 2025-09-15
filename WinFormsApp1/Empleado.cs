using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Empleado
    {
        public string nombre {get; set;}
        public string primerApellido {get; set;}
        public string segApellido {get; set;}
        public string documento {get; set;}
        public string cargo {get; set;}
        public DateTime fecha {get; set;}
        public bool asistencia {get; set;}


        public Empleado(){
            nombre = "";
            primerApellido = "";
            segApellido = "";
            documento= "";
            cargo = "";
            fecha = DateTime.Now;
            asistencia = false;
        }

        public Empleado(string empNombre, string empPrimerApellido, string empSegApellido, string empDocumento, string empCargo, DateTime empFecha, bool empAsistencia) {
            nombre = empNombre;
            primerApellido = empPrimerApellido;
            segApellido = empSegApellido;
            documento = empDocumento;
            cargo = empCargo;
            fecha = empFecha;
            asistencia = empAsistencia;
        }

        public string ObtenerInformacion()
        {
            string estado = asistencia ? "Presente" : "Ausente";
            return $"{nombre} {primerApellido} {segApellido} - {documento} - {cargo} - {estado}";
        }


    }
}

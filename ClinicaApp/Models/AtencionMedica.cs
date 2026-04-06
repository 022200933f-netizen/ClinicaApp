using System;

namespace ClinicaApp.Models
{
    public class AtencionMedica
    {
        public string Tipo { get; set; }        // General, Especialidad, Emergencia
        public int Edad { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
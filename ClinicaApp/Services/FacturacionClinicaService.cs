using ClinicaApp.Models;
using System;

namespace ClinicaApp.Services
{
    public class FacturacionClinicaService
    {
        public decimal CalcularCosto(AtencionMedica atencion)
        {
            // Validaciones
            if (atencion.Edad < 0)
                throw new ArgumentException("Edad inválida");

            // Costo Base
            decimal costoBase;
            switch (atencion.Tipo)
            {
                case "General":
                    costoBase = 50;
                    break;
                case "Especialidad":
                    costoBase = 120;
                    break;
                case "Emergencia":
                    costoBase = 200;
                    break;
                default:
                    throw new ArgumentException("Tipo inválido");
            }

            decimal costoFinal = costoBase;

            // Recargo Nocturno (20:00 - 05:59)
            int hora = atencion.FechaHora.Hour;
            if (hora >= 20 || hora < 6)
            {
                costoFinal += costoBase * 0.25m;
            }

            // Descuentos
            if (atencion.Edad > 60)
            {
                costoFinal -= costoFinal * 0.15m;
            }
            else if (atencion.Edad < 12)
            {
                costoFinal -= costoFinal * 0.10m;
            }

            return costoFinal;
        }
    }
}
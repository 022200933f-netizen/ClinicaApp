using System;

namespace ClinicaApp.Services
{
    public class PagoPersonalService
    {
        public decimal CalcularPago(string cargo, int horasExtra, bool turnoNoche, int tardanzas, int faltas)
        {
            // 1. Sueldo base según cargo
            decimal sueldoBase = cargo switch
            {
                "Enfermero" => 1500m,
                "Técnico" => 1200m,
                "Médico" => 3000m,
                _ => throw new ArgumentException("Cargo inválido")
            };

            // 2. Horas extra (máximo 30)
            if (horasExtra > 30)
                throw new ArgumentException("Máximo 30 horas extra permitidas");

            decimal monto = sueldoBase + (horasExtra * 20m);

            // 3. Bono nocturno (15% sobre el monto acumulado)
            if (turnoNoche)
                monto *= 1.15m;

            // 4. Descuentos (se aplican al final)
            if (tardanzas > 0)
                monto *= 0.95m;                    // -5%

            if (faltas > 3)
                monto *= 0.90m;                    // -10% adicional

            return Math.Round(monto, 2);           // Redondeo a 2 decimales
        }
    }
}
using ClinicaApp.Interfaces;
using System;

namespace ClinicaApp.Services
{
    public class FacturacionHospitalService
    {
        private readonly IPacienteRepository _pacienteRepo;
        private readonly IDeudaRepository _deudaRepo;

        public FacturacionHospitalService(
            IPacienteRepository pacienteRepo,
            IDeudaRepository deudaRepo)
        {
            _pacienteRepo = pacienteRepo;
            _deudaRepo = deudaRepo;
        }

        public decimal CalcularPagoFinal(int pacienteId, decimal montoBase)
        {
            if (montoBase < 0)
                throw new ArgumentException("El monto base no puede ser negativo");

            bool tieneSeguro = _pacienteRepo.TieneSeguro(pacienteId);
            bool tieneDeuda = _deudaRepo.TieneDeuda(pacienteId);

            decimal montoFinal = montoBase;

            if (tieneSeguro)
                montoFinal *= 0.5m;

            if (tieneDeuda)
                montoFinal *= 1.2m;

            return montoFinal;
        }
    }
}
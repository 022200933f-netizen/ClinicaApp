using ClinicaApp.Interfaces;

namespace ClinicaApp.Services
{
    public class EvaluacionCirugiaService
    {
        private readonly IHistorialRepository _historialRepo;
        private readonly ISeguroRepository _seguroRepo;
        private readonly IEvaluacionRepository _evaluacionRepo;

        public EvaluacionCirugiaService(
            IHistorialRepository historialRepo,
            ISeguroRepository seguroRepo,
            IEvaluacionRepository evaluacionRepo)
        {
            _historialRepo = historialRepo;
            _seguroRepo = seguroRepo;
            _evaluacionRepo = evaluacionRepo;
        }

        public bool PuedeOperarse(int pacienteId)
        {
            bool tieneCobertura = _seguroRepo.TieneCobertura(pacienteId);
            bool aprobadoMedico = _evaluacionRepo.AprobadoPorMedico(pacienteId);
            bool enfermedadesGraves = _historialRepo.TieneEnfermedadesGraves(pacienteId);

            // Solo puede operarse si cumple las 3 condiciones
            return tieneCobertura && aprobadoMedico && !enfermedadesGraves;
        }
    }
}
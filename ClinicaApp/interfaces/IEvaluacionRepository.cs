namespace ClinicaApp.Interfaces
{
    public interface IEvaluacionRepository
    {
        bool AprobadoPorMedico(int pacienteId);
    }
}
namespace ClinicaApp.Interfaces
{
    public interface IDeudaRepository
    {
        bool TieneDeuda(int pacienteId);
    }
}
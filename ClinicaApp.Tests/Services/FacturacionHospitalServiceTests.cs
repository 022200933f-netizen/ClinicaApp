using ClinicaApp.Interfaces;
using ClinicaApp.Services;
using Moq;
using Xunit;

namespace ClinicaApp.Tests.Services
{
    public class FacturacionHospitalServiceTests
    {
        private readonly FacturacionHospitalService _servicio;
        private readonly Mock<IPacienteRepository> _mockPaciente;
        private readonly Mock<IDeudaRepository> _mockDeuda;

        public FacturacionHospitalServiceTests()
        {
            _mockPaciente = new Mock<IPacienteRepository>();
            _mockDeuda = new Mock<IDeudaRepository>();
            _servicio = new FacturacionHospitalService(_mockPaciente.Object, _mockDeuda.Object);
        }

        [Fact]
        public void PacienteConSeguro_NoDeuda_Aplica50Porciento()
        {
            _mockPaciente.Setup(r => r.TieneSeguro(1)).Returns(true);
            _mockDeuda.Setup(r => r.TieneDeuda(1)).Returns(false);

            var resultado = _servicio.CalcularPagoFinal(1, 100m);

            Assert.Equal(50m, resultado);
            _mockPaciente.Verify(r => r.TieneSeguro(1), Times.Once());
            _mockDeuda.Verify(r => r.TieneDeuda(1), Times.Once());
        }

        [Fact]
        public void PacienteSinSeguro_ConDeuda_Aplica20Porciento()
        {
            _mockPaciente.Setup(r => r.TieneSeguro(1)).Returns(false);
            _mockDeuda.Setup(r => r.TieneDeuda(1)).Returns(true);

            var resultado = _servicio.CalcularPagoFinal(1, 100m);

            Assert.Equal(120m, resultado);
            _mockPaciente.Verify(r => r.TieneSeguro(1), Times.Once());
            _mockDeuda.Verify(r => r.TieneDeuda(1), Times.Once());
        }

        [Fact]
        public void PacienteConSeguroYDeuda_AplicaDescuentoYRecargo()
        {
            _mockPaciente.Setup(r => r.TieneSeguro(1)).Returns(true);
            _mockDeuda.Setup(r => r.TieneDeuda(1)).Returns(true);

            var resultado = _servicio.CalcularPagoFinal(1, 100m);

            Assert.Equal(60m, resultado);   // 100 * 0.5 * 1.2 = 60
            _mockPaciente.Verify(r => r.TieneSeguro(1), Times.Once());
            _mockDeuda.Verify(r => r.TieneDeuda(1), Times.Once());
        }

        [Fact]
        public void MontoBaseNegativo_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => _servicio.CalcularPagoFinal(1, -50m));
        }
    }
}
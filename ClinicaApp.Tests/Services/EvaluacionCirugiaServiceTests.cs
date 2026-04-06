using ClinicaApp.Interfaces;
using ClinicaApp.Services;
using Moq;
using Xunit;

namespace ClinicaApp.Tests.Services
{
    public class EvaluacionCirugiaServiceTests
    {
        private readonly EvaluacionCirugiaService _servicio;
        private readonly Mock<IHistorialRepository> _mockHistorial;
        private readonly Mock<ISeguroRepository> _mockSeguro;
        private readonly Mock<IEvaluacionRepository> _mockEvaluacion;

        public EvaluacionCirugiaServiceTests()
        {
            _mockHistorial = new Mock<IHistorialRepository>();
            _mockSeguro = new Mock<ISeguroRepository>();
            _mockEvaluacion = new Mock<IEvaluacionRepository>();

            _servicio = new EvaluacionCirugiaService(
                _mockHistorial.Object,
                _mockSeguro.Object,
                _mockEvaluacion.Object);
        }

        [Fact]
        public void Caso1_PacienteApto_TodasCondicionesCumplen()
        {
            _mockSeguro.Setup(r => r.TieneCobertura(100)).Returns(true);
            _mockEvaluacion.Setup(r => r.AprobadoPorMedico(100)).Returns(true);
            _mockHistorial.Setup(r => r.TieneEnfermedadesGraves(100)).Returns(false);

            bool resultado = _servicio.PuedeOperarse(100);

            Assert.True(resultado);
            _mockSeguro.Verify(r => r.TieneCobertura(100), Times.Once());
            _mockEvaluacion.Verify(r => r.AprobadoPorMedico(100), Times.Once());
            _mockHistorial.Verify(r => r.TieneEnfermedadesGraves(100), Times.Once());
        }

        [Fact]
        public void Caso2_PacienteSinSeguro_NoPuedeOperarse()
        {
            _mockSeguro.Setup(r => r.TieneCobertura(101)).Returns(false);
            _mockEvaluacion.Setup(r => r.AprobadoPorMedico(101)).Returns(true);
            _mockHistorial.Setup(r => r.TieneEnfermedadesGraves(101)).Returns(false);

            bool resultado = _servicio.PuedeOperarse(101);
            Assert.False(resultado);
        }

        [Fact]
        public void Caso3_PacienteNoAprobadoPorMedico_NoPuedeOperarse()
        {
            _mockSeguro.Setup(r => r.TieneCobertura(102)).Returns(true);
            _mockEvaluacion.Setup(r => r.AprobadoPorMedico(102)).Returns(false);
            _mockHistorial.Setup(r => r.TieneEnfermedadesGraves(102)).Returns(false);

            bool resultado = _servicio.PuedeOperarse(102);
            Assert.False(resultado);
        }

        [Fact]
        public void Caso4_PacienteConEnfermedadGrave_NoPuedeOperarse()
        {
            _mockSeguro.Setup(r => r.TieneCobertura(103)).Returns(true);
            _mockEvaluacion.Setup(r => r.AprobadoPorMedico(103)).Returns(true);
            _mockHistorial.Setup(r => r.TieneEnfermedadesGraves(103)).Returns(true);

            bool resultado = _servicio.PuedeOperarse(103);
            Assert.False(resultado);
        }
    }
}
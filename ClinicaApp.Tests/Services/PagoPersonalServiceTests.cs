using ClinicaApp.Services;
using Xunit;

namespace ClinicaApp.Tests.Services
{
    public class PagoPersonalServiceTests
    {
        private readonly PagoPersonalService _servicio;

        public PagoPersonalServiceTests()
        {
            _servicio = new PagoPersonalService();
        }

        [Fact]
        public void Caso1_Pago_SinCondicionesAdicionales()
        {
            var resultado = _servicio.CalcularPago("Enfermero", 0, false, 0, 0);
            Assert.Equal(1500m, resultado);
        }

        [Fact]
        public void Caso2_Pago_ConHorasExtra()
        {
            var resultado = _servicio.CalcularPago("Técnico", 10, false, 0, 0);
            Assert.Equal(1400m, resultado);   // 1200 + 10*20 = 1400
        }

        [Fact]
        public void Caso3_Pago_ConTurnoNocturno()
        {
            var resultado = _servicio.CalcularPago("Médico", 0, true, 0, 0);
            Assert.Equal(3450m, resultado);   // 3000 * 1.15 = 3450
        }

        [Fact]
        public void Caso4_Pago_ConDescuentos()
        {
            var resultado = _servicio.CalcularPago("Enfermero", 0, false, 2, 5);
            Assert.Equal(1282.50m, resultado); // 1500 * 0.95 * 0.90 = 1282.50
        }

        // Desafío extra: Validación de entrada inválida
        [Fact]
        public void HorasExtraExcedidas_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                _servicio.CalcularPago("Médico", 35, false, 0, 0));
        }
    }
}
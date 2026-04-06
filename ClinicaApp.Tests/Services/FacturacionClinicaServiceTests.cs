using ClinicaApp.Models;
using ClinicaApp.Services;
using Xunit;                    // ← Muy importante

namespace ClinicaApp.Tests.Services
{
    public class FacturacionClinicaServiceTests
    {
        private readonly FacturacionClinicaService _servicio;

        public FacturacionClinicaServiceTests()
        {
            _servicio = new FacturacionClinicaService();
        }

        [Fact]
        public void General_SinRecargos_NiDescuentos()
        {
            var atencion = new AtencionMedica
            {
                Tipo = "General",
                Edad = 30,
                FechaHora = new DateTime(2026, 1, 1, 10, 0, 0)
            };

            var resultado = _servicio.CalcularCosto(atencion);
            Assert.Equal(50, resultado);
        }

        [Fact]
        public void Emergencia_Nocturna_AplicaRecargo()
        {
            var atencion = new AtencionMedica
            {
                Tipo = "Emergencia",
                Edad = 40,
                FechaHora = new DateTime(2026, 1, 1, 22, 0, 0)
            };

            var resultado = _servicio.CalcularCosto(atencion);
            Assert.Equal(250, resultado);
        }

        [Fact]
        public void AdultoMayor_AplicaDescuento()
        {
            var atencion = new AtencionMedica
            {
                Tipo = "Especialidad",
                Edad = 70,
                FechaHora = new DateTime(2026, 1, 1, 10, 0, 0)
            };

            var resultado = _servicio.CalcularCosto(atencion);
            Assert.Equal(102, resultado);
        }

        [Fact]
        public void Niño_AplicaDescuento()
        {
            var atencion = new AtencionMedica
            {
                Tipo = "General",
                Edad = 10,
                FechaHora = DateTime.Now
            };

            var resultado = _servicio.CalcularCosto(atencion);
            Assert.Equal(45, resultado);
        }

        [Fact]
        public void EdadNegativa_LanzaExcepcion()
        {
            var atencion = new AtencionMedica
            {
                Tipo = "General",
                Edad = -1,
                FechaHora = DateTime.Now
            };

            Assert.Throws<ArgumentException>(() => _servicio.CalcularCosto(atencion));
        }
    }
}
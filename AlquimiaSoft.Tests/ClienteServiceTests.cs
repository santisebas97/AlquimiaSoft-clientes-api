using AlquimiaSoft.Datos.Repositories;
using AlquimiaSoft.Modelo;
using AlquimiaSoft.Modelo.DTOs;
using Alquimisoft.Negocio;
using Moq;

namespace Alquimiasoft.Tests
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _mockClienteRepository;
        private readonly Mock<IDireccionRepository> _mockDireccionRepository;
        private readonly ClienteService _clienteService;

        public ClienteServiceTests()
        {
            _mockClienteRepository = new Mock<IClienteRepository>();
            _mockDireccionRepository = new Mock<IDireccionRepository>();
            _clienteService = new ClienteService(_mockClienteRepository.Object);
        }

        [Fact]
        public async Task CreateAsync_DeberiaCrearCliente_CuandoDatosValidos()
        {
            // Arrange
            var dto = new CrearClienteDto
            {
                TipoIdentificacion = "Cedula",
                NumeroIdentificacion = "1805123456",
                Nombres = "Daniel Sandoval",
                Email = "daniel@test.com",
                Celular = "0999999999",
                DireccionMatriz = new CrearDireccionDto
                {
                    Provincia = "Tungurahua",
                    Ciudad = "Ambato",
                    DireccionTexto = "Calle principal",
                    EsMatriz = true
                }
            };

            var clienteGuardado = new Cliente
            {
                Id = 1,
                TipoIdentificacion = dto.TipoIdentificacion,
                NumeroIdentificacion = dto.NumeroIdentificacion,
                Nombres = dto.Nombres,
                Email = dto.Email,
                Celular = dto.Celular,
                Direcciones = new List<Direccion>
                {
                    new Direccion
                    {
                        Id = 1,
                        Provincia = dto.DireccionMatriz.Provincia,
                        Ciudad = dto.DireccionMatriz.Ciudad,
                        DireccionTexto = dto.DireccionMatriz.DireccionTexto,
                        EsMatriz = true
                    }
                }
            };

            _mockClienteRepository
    .Setup(r => r.ExistePorIdentificacionAsync(It.IsAny<string>(), It.IsAny<int?>()))
    .ReturnsAsync(false);

            _mockClienteRepository
                .Setup(r => r.CreateAsync(It.IsAny<Cliente>()))
                .ReturnsAsync(clienteGuardado);

            // Act
            var resultado = await _clienteService.CreateAsync(dto);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(dto.Nombres, resultado.Nombres);
            Assert.Equal(dto.DireccionMatriz.Provincia, resultado.Provincia);
        }

        [Fact]
        public async Task CreateAsync_DeberiaLanzarExcepcion_CuandoIdentificacionDuplicada()
        {
            // Arrange
            var dto = new CrearClienteDto
            {
                TipoIdentificacion = "Cedula",
                NumeroIdentificacion = "1805123456",
                Nombres = "Daniel Sandoval",
                Email = "daniel@test.com",
                Celular = "0999999999",
                DireccionMatriz = new CrearDireccionDto
                {
                    Provincia = "Tungurahua",
                    Ciudad = "Ambato",
                    DireccionTexto = "Calle principal",
                    EsMatriz = true
                }
            };

            _mockClienteRepository
    .Setup(r => r.ExistePorIdentificacionAsync(It.IsAny<string>(), It.IsAny<int?>()))
    .ReturnsAsync(true);

            // Act & Assert
            var excepcion = await Assert.ThrowsAsync<Exception>(
                () => _clienteService.CreateAsync(dto));

            Assert.Equal("Ya existe un cliente con ese número de identificación", excepcion.Message);
        }

        [Fact]
        public async Task DeleteAsync_DeberiaLanzarExcepcion_CuandoClienteNoExiste()
        {
            // Arrange
            _mockClienteRepository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Cliente?)null);

            // Act & Assert
            var excepcion = await Assert.ThrowsAsync<Exception>(
                () => _clienteService.DeleteAsync(99));

            Assert.Equal("cliente no encontrado", excepcion.Message);
        }
    }
}

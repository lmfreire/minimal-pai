using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.entidades;
using MinimalApi.Dominio.Servicos;
using MinimalApi.infraestrutura.db;

namespace Test.Domain.Servicos;

[TestClass]
public sealed class AdministradorServicoTest
{
  private static DbContexto CreateDbContext()
  {
    var connectionString = "Host=localhost;Port=5433;Database=meubanco;Username=admin;Password=senha123";
    var options = new DbContextOptionsBuilder<DbContexto>()
        .UseNpgsql(connectionString)
        .Options;

    return new DbContexto(options);
  }

  [TestMethod]
  public void TestandoSalvarAdministrador()
  {
    //Arrange
    var administrador = new Administrador();
    administrador.Email = "Administrador Teste";
    administrador.Senha = "Senha Teste";
    administrador.Perfil = "Admin";

    var _context = CreateDbContext();
    _context.Database.ExecuteSqlRaw(
        "DELETE FROM \"MinhasEntidades\" WHERE \"Email\" = {0}",
        "Administrador Teste"
    );
    var administradorServico = new AdministradorServico(_context);

    //Act
    administradorServico.Incluir(administrador);

    //Assert
    Assert.AreEqual(3, administradorServico.Todos(1).Count());
  }
}
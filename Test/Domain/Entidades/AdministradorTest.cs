using MinimalApi.Dominio.entidades;

namespace Test.Domain.Entidades;

[TestClass]
public sealed class AdministradorTest
{
  [TestMethod]
  public void TestarGetSetPropriedades()
  {
    //Arrange
    var administrador = new Administrador();

    //Act
    administrador.Id = 1;
    administrador.Email = "Administrador Teste";
    administrador.Senha = "Senha Teste";
    administrador.Perfil = "Admin";

    //Assert
    Assert.AreEqual(1, administrador.Id);
    Assert.AreEqual("Administrador Teste", administrador.Email);
    Assert.AreEqual("Senha Teste", administrador.Senha);
    Assert.AreEqual("Admin", administrador.Perfil);
  }
}

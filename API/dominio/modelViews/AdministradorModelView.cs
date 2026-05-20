using MinimalApi.dominio.enums;

namespace MinimalApi.Dominio.ModelViews;

public record AdministradorModelView
{
  public int Id { get; set; }
  public string Email { get;set; }
  public String Perfil { get;set; }
}
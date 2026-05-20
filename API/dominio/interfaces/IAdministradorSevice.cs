using MinimalApi.Dominio.entidades;
using MinimalApi.dtos;

namespace MinimalApi.Dominio.Interfaces;

public interface IAdministradorService
{
  Administrador? Login(LoginDTO loginDTO);
  Administrador Incluir(Administrador administradorDTO);
  Administrador? ObterPorId(int id);
  List<Administrador> Todos(int? pagina);
}
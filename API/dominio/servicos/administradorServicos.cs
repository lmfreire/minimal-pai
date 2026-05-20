using System.Data.Common;
using MinimalApi.Dominio.entidades;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.dtos;
using MinimalApi.infraestrutura.db;

namespace MinimalApi.Dominio.Servicos;

public class AdministradorServico : IAdministradorService
{
  private readonly DbContexto _dbContexto;
  public AdministradorServico(DbContexto contexto)
  {
    _dbContexto = contexto;
  }

  public Administrador Incluir(Administrador administradorDTO)
  {
    _dbContexto.MinhasEntidades.Add(administradorDTO);
    _dbContexto.SaveChanges();
    return administradorDTO;
  }

  public Administrador? Login(LoginDTO loginDTO)
  {
    var adm =  _dbContexto.MinhasEntidades.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
    return adm;
    
  }

  public Administrador? ObterPorId(int id)
  {
    var adm = _dbContexto.MinhasEntidades.Where(a => a.Id == id).FirstOrDefault();
    return adm;
  }

  public List<Administrador> Todos(int? pagina)
  {
    int pageSize = 10;
    int pageNumber = pagina ?? 1;
    return _dbContexto.MinhasEntidades.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
  }
}
using MinimalApi.Dominio.entidades;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.dtos;
using MinimalApi.infraestrutura.db;

namespace MinimalApi.Dominio.Servicos;

public class VeiculoServico : IVeiculoService
{
  private readonly DbContexto _dbContexto;
  public VeiculoServico(DbContexto contexto)
  {
    _dbContexto = contexto;
  }

  public void Apagar(Veiculo veiculoDTO)
  {
    _dbContexto.Veiculos.Remove(veiculoDTO);
    _dbContexto.SaveChanges();
  }

  public void Atualizar(Veiculo veiculoDTO)
  {
    _dbContexto.Veiculos.Update(veiculoDTO);
    _dbContexto.SaveChanges();
  }

  public Veiculo? BuscaPorId(int id)
  {
    return _dbContexto.Veiculos.Find(id);
  }

  public void Incluir(Veiculo veiculoDTO)
  {
    _dbContexto.Veiculos.Add(veiculoDTO);
    _dbContexto.SaveChanges();
  }

  public object? Incluir(VeiculoDTO veiculoDTO)
  {
    throw new NotImplementedException();
  }

  public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
  {
    var query = _dbContexto.Veiculos.AsQueryable();

    if (!string.IsNullOrEmpty(nome))
    {
      query = query.Where(v => v.Nome.Contains(nome));
    }

    if (!string.IsNullOrEmpty(marca))
    {
      query = query.Where(v => v.Marca.Contains(marca));
    }

    if (pagina == null || pagina < 1)
    {
      pagina = 1;
    }

    int itensPorPagina = 10;

    return query.Skip((int)((pagina - 1) * itensPorPagina)).Take(itensPorPagina).ToList();
  }
}
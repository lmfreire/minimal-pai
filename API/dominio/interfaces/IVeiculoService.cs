using MinimalApi.Dominio.entidades;
using MinimalApi.dtos;

namespace MinimalApi.Dominio.Interfaces;

public interface IVeiculoService
{
  List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null);
  Veiculo? BuscaPorId(int id);
  void Incluir(Veiculo veiculoDTO);
  void Atualizar(Veiculo veiculoDTO);
  void Apagar(Veiculo veiculoDTO);
  object? Incluir(VeiculoDTO veiculoDTO);
}
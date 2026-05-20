using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.entidades;

namespace MinimalApi.infraestrutura.db;

public class DbContexto : DbContext
{
  public DbContexto(DbContextOptions<DbContexto> options) : base(options)
  {
  }

  // Adicione aqui seus DbSets
  public DbSet<Administrador> MinhasEntidades { get; set; } = default!;
  public DbSet<Veiculo> Veiculos { get; set; } = default!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Seed de Administrador padrão
    modelBuilder.Entity<Administrador>().HasData(
      new Administrador
      {
        Id = 1,
        Email = "admin@teste.com",
        Senha = "123456",
        Perfil = "Administrador"
      }
    );
  }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    if (!optionsBuilder.IsConfigured)
    {
      // Configuração padrão para PostgreSQL (se não estiver configurado via DI)
      optionsBuilder.UseNpgsql("Host=localhost;Database=meubanco;Username=admin;Password=senha123");
    }
  }
}
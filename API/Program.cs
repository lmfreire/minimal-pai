using MinimalApi.infraestrutura.db;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Interfaces;
using MinimalApi.Dominio.Servicos;
using MinimalApi.dtos;
using Microsoft.AspNetCore.Mvc;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.Dominio.entidades;
using MinimalApi.dominio.enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authorization;

#region Builder
var builder = WebApplication.CreateBuilder(args);

var key = builder.Configuration.GetSection("Jwt").ToString();
if (string.IsNullOrEmpty(key))
{
  key = "minimal-api-secret";
}

builder.Services.AddAuthentication(option =>
{
  option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
  option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
  option.TokenValidationParameters = new TokenValidationParameters
  {
    ValidateLifetime = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
    ValidateIssuer = false,
    ValidateAudience = false,
  };
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<IAdministradorService, AdministradorServico>();
builder.Services.AddScoped<IVeiculoService, VeiculoServico>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "JWT Authorization header using the Bearer scheme.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("bearer", document)] = []
        });
});

// Configurar DbContexto com PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<DbContexto>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();
#endregion

#region Home
app.MapGet("/", () => Results.Json(new Home())).AllowAnonymous().WithTags("Home");
#endregion

#region Administradores
string GerarTokenJwt(Administrador administrador)
{
  if (string.IsNullOrEmpty(key))
  {
    return string.Empty;
  }

  var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
  var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
  var claims = new List<Claim>()
  {
    new Claim("Email", administrador.Email),
    new Claim(ClaimTypes.Role, administrador.Perfil),
    new Claim("Perfil", administrador.Perfil)
  };

  var token = new JwtSecurityToken(
    claims: claims,
    expires: DateTime.Now.AddDays(1),
    signingCredentials: credentials
  );

  return new JwtSecurityTokenHandler().WriteToken(token);

}
app.MapPost("/administradores/login", ([FromBody] LoginDTO loginDTO, IAdministradorService administradorService) =>
{
  var administrador = administradorService.Login(loginDTO); 
  if(administrador != null)
  {
    string token = GerarTokenJwt(administrador);
    var adm = new AdministradorLogado
    {
      Email = administrador.Email,
      Perfil = administrador.Perfil,
      Token = token
    }; 
    return Results.Ok(adm);
  }
  else
  {
    return Results.Unauthorized();
  }
}).AllowAnonymous().WithTags("Administradores");

app.MapPost("/administradores", ([FromBody] AdministradorDTO administradorDTO, IAdministradorService administradorService) =>
{
  var validacao = new ErrosDeValidacao{
    Mensagens = new List<string>()
  };
  
  if (string.IsNullOrEmpty(administradorDTO.Email))
  {
    validacao.Mensagens.Add("O email é obrigatório.");
  }
  if (string.IsNullOrEmpty(administradorDTO.Senha))
  {
    validacao.Mensagens.Add("A senha é obrigatória.");
  }
  if (string.IsNullOrEmpty(administradorDTO.Perfil.ToString()) || administradorDTO.Perfil == null)
  {
    validacao.Mensagens.Add("O perfil é obrigatório.");
  }

  if (validacao.Mensagens.Count > 0)
  {
    return Results.BadRequest(validacao);
  }
  var administrador = new Administrador
  {
    Email = administradorDTO.Email,
    Senha = administradorDTO.Senha,
    Perfil = administradorDTO.Perfil.ToString() ?? Perfil.Editor.ToString()
  };
  administradorService.Incluir(administrador);
  return Results.Created($"/administradores/{administrador.Id}", administrador);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin"})
.WithTags("Administradores");

app.MapGet("/administradores", ([FromQuery] int? pagina, IAdministradorService administradorService) =>
{
  var administradores = new List<AdministradorModelView>();
  var _administradorService = administradorService.Todos(pagina);
  foreach (var adm in _administradorService)
  {
    administradores.Add(new AdministradorModelView
    {
      Id = adm.Id,
      Email = adm.Email,
      Perfil = adm.Perfil
    });
  }
  return Results.Ok(administradores);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin"})
.WithTags("Administradores");

app.MapGet("/administradores/{id}", ([FromRoute] int id, IAdministradorService administradorService) =>
{
  var administradores = new List<AdministradorModelView>();
  var _administradorService = administradorService.ObterPorId(id);
  
  if (_administradorService == null)
  {
    return Results.NotFound();
  }

  administradores.Add(new AdministradorModelView
  {
    Id = _administradorService.Id,
    Email = _administradorService.Email,
    Perfil = _administradorService.Perfil
  });
  
  return Results.Ok(_administradorService);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin"})
.WithTags("Administradores");
#endregion

#region Veiculos
ErrosDeValidacao ValidaDTO(VeiculoDTO veiculoDTO)
{
  var validacao = new ErrosDeValidacao{
    Mensagens = new List<string>()
  };
  if (string.IsNullOrEmpty(veiculoDTO.Nome))
  {
    validacao.Mensagens.Add("O nome do veículo é obrigatório.");
  }

  if (string.IsNullOrEmpty(veiculoDTO.Marca))
  {
    validacao.Mensagens.Add("A marca do veículo é obrigatória.");
  }

  if (veiculoDTO.Ano <= 1950)
  {
    validacao.Mensagens.Add("O ano do veículo deve ser um número maior que 1950.");
  }

  return validacao;
}
app.MapPost("/veiculos", ([FromBody] VeiculoDTO veiculoDTO, IVeiculoService veiculoService) =>
{

  var validacao = ValidaDTO(veiculoDTO);
  if (validacao.Mensagens.Count > 0)
  {
    return Results.BadRequest(validacao);
  }

  var veiculo = new Veiculo
  {
    Nome = veiculoDTO.Nome,
    Marca = veiculoDTO.Marca,
    Ano = veiculoDTO.Ano
  };
  veiculoService.Incluir(veiculo);

  return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin,Editor"})
.WithTags("Veiculo");

app.MapGet("/veiculos", ([FromQuery] int? pagina, string? nome, string? marca, IVeiculoService veiculoService) =>
{
  var veiculos = veiculoService.Todos(pagina, nome, marca);
  return Results.Ok(veiculos);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin,Editor"})
.WithTags("Veiculo");

app.MapGet("/veiculos/{id}", ([FromRoute] int id, IVeiculoService veiculoService) =>
{
  var veiculo = veiculoService.BuscaPorId(id);
  if (veiculo == null)
  {
    return Results.NotFound();
  }
  return Results.Ok(veiculo);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin,Editor"})
.WithTags("Veiculo");

app.MapPut("/veiculos/{id}", ([FromRoute] int id, [FromBody] VeiculoDTO veiculoDTO, IVeiculoService veiculoService) =>
{
  var validacao = ValidaDTO(veiculoDTO);
  if (validacao.Mensagens.Count > 0)
  {
    return Results.BadRequest(validacao);
  }

  var veiculoExistente = veiculoService.BuscaPorId(id);
  if (veiculoExistente == null)
  {
    return Results.NotFound();
  }

  veiculoExistente.Nome = veiculoDTO.Nome;
  veiculoExistente.Marca = veiculoDTO.Marca;
  veiculoExistente.Ano = veiculoDTO.Ano;

  veiculoService.Atualizar(veiculoExistente);
  return Results.Ok(veiculoExistente);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin"})
.WithTags("Veiculo");

app.MapDelete("/veiculos/{id}", ([FromRoute] int id, IVeiculoService veiculoService) =>
{
  var veiculoExistente = veiculoService.BuscaPorId(id);
  if (veiculoExistente == null)
  {
    return Results.NotFound();
  }

  veiculoService.Apagar(veiculoExistente);
  return Results.NoContent();
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute{Roles = "Admin"})
.WithTags("Veiculo");
#endregion

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.Run();
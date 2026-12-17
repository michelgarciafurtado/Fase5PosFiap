using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Aplicacao.UseCases;
using ConexaoSolidaria.Dominio.Interfaces;
using ConexaoSolidaria.Infra.Autenticacao;
using ConexaoSolidaria.Infra.Conexao;
using ConexaoSolidaria.Infra.Repositorios;
using ConexaoSolidaria.WebApi.Converters;
using ConexaoSolidaria.WebApi.Handlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbConexao>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ICampanhaRepository, CampanhaRepository>();
builder.Services.AddScoped<IDoacaoRepository, DoacaoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IUsuarioUseCase, UsuarioUseCase>();
builder.Services.AddScoped<ICampanhaUseCase, CampanhaUseCase>();
builder.Services.AddScoped<IDoacaoUseCase, DoacaoUseCase>();

builder.Services.AddScoped<IServicoToken, ServicoToken>();
builder.Services.AddScoped<IServicoHashSenha, ServicoHashSenha>();

builder.Services.Configure<ConfiguracaoJwt>(builder.Configuration.GetSection("Jwt"));

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured.");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT audience is not configured.");

var KeyBytes= Convert.FromBase64String(jwtKey);

if(KeyBytes.Length < 32)
{
    throw new InvalidOperationException("JWT key must be at least 256 bits (32 bytes) long.");
}


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(KeyBytes),

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter());
    });
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ConexaoSolidaria API",
        Version = "v1",
        Description = "API de gerenciamento de campanhas e doações."
    });

    options.AddSecurityDefinition("Bearer",
      new OpenApiSecurityScheme
      {
          Type = SecuritySchemeType.Http,
          Scheme = "bearer",
          BearerFormat = "JWT",
          In = ParameterLocation.Header,
          Description = "Informe o token JWT."
      });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())

{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
             "/swagger/v1/swagger.json",
             "ConexaoSolidaria API v1");

        options.RoutePrefix = "swagger";


    });

    
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


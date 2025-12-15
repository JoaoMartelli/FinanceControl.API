using FinanceControl.Core.Interfaces;
using FinanceControl.Core.Repositorys;
using FinanceControl.Core.Repositorys.Context;
using FinanceControl.Core.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

DatabaseConfiguration.ConnectionString = builder.Configuration.GetConnectionString("FinanceControlConnection") 
    ?? throw new InvalidOperationException("ConnectionString 'FinanceControlConnection' não encontrada no appsettings.json");

builder.Services.AddControllers();

builder.Services.AddDbContext<FinanceControlContext>(options =>
    options.UseSqlServer(DatabaseConfiguration.ConnectionString));

builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();

builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FinanceControllApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FinanceControllApp");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

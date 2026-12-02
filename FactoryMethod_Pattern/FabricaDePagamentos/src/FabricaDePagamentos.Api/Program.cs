using FabricaDePagamentos.Core.Factory;
using FabricaDePagamentos.Core.Factory.Interfaces;
using FabricaDePagamentos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Injeção de dependência: a fábrica (Core) recebe as implementações da Infrastructure
builder.Services.AddInfrastructure();
builder.Services.AddScoped<iFactory, PagamentoFactory>();

// Controllers: ApiPagamentos e WebHookPagamentos
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

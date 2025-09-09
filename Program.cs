using Microsoft.EntityFrameworkCore;
using wattpad.Models;

var builder = WebApplication.CreateBuilder(args);

// Pega a string de conexão da variável de ambiente
var sqlConn = Environment.GetEnvironmentVariable("SQL_CONNECTION");

// Verifica se está vazia ou nula para evitar erro
if (string.IsNullOrEmpty(sqlConn))
{
    throw new Exception("Variável de ambiente 'SQL_CONNECTION' não definida.");
}

// Registra o contexto do EF Core no container de DI (Injeção de Dependência)
builder.Services.AddDbContext<wattpadDbContext>(options =>
{
    options.UseSqlServer(sqlConn);
});

// Cria a aplicação com as configurações dos serviços feitas
var app = builder.Build();

// Aqui você pode configurar middlewares, endpoints etc.

// Exemplo simples para teste:
app.MapGet("/", () => "API Wattpad rodando!");

// Inicializa a aplicação web
app.Run();

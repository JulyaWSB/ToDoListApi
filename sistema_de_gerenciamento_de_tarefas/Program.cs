using sistema_de_gerenciamento_de_tarefas.Aplication.Services;
using sistema_de_gerenciamento_de_tarefas.Domain.Interfaces.Task;
using sistema_de_gerenciamento_de_tarefas.Infrastructure;
using sistema_de_gerenciamento_de_tarefas.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // necessário para Swagger
builder.Services.AddSwaggerGen();           // necessário para Swagger

// Injeção de dependência
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddSingleton<DapperContext>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    return new DapperContext(configuration);
});
var app = builder.Build();

// Ativar Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
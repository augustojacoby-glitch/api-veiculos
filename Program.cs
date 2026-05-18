using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// configura o banco sqlite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=veiculos.db"));

var app = builder.Build();

// cria o banco automatico se nao existir
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// rota inicial da api
app.MapGet("/", () => "API de Veículos - Minimal API com .NET");

// mostra se a api ta rodando
app.MapGet("/status", () => new
{
    status = "online",
    mensagem = "API funcionando",
    dataHora = DateTime.Now
});

// listar todos os veiculos do banco
app.MapGet("/veiculos", async (AppDbContext db) =>
    await db.Veiculos.ToListAsync());

// buscar um veiculo pelo id
app.MapGet("/veiculos/{id:int}", async (int id, AppDbContext db) =>
    await db.Veiculos.FindAsync(id) is Veiculo veiculo
        ? Results.Ok(veiculo)
        : Results.NotFound());

// cadastrar um novo veiculo
app.MapPost("/veiculos", async (Veiculo veiculo, AppDbContext db) =>
{
    db.Veiculos.Add(veiculo);
    await db.SaveChangesAsync();
    return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
});

// atualizar dados de um veiculo
app.MapPut("/veiculos/{id:int}", async (int id, Veiculo veiculoAlterado, AppDbContext db) =>
{
    var veiculo = await db.Veiculos.FindAsync(id);

    if (veiculo is null) return Results.NotFound();

    veiculo.Modelo = veiculoAlterado.Modelo;
    veiculo.Marca = veiculoAlterado.Marca;
    veiculo.Preco = veiculoAlterado.Preco;
    veiculo.Disponivel = veiculoAlterado.Disponivel;
    veiculo.DataCadastro = veiculoAlterado.DataCadastro;

    await db.SaveChangesAsync();
    return Results.Ok(veiculo);
});

// deletar um veiculo do banco
app.MapDelete("/veiculos/{id:int}", async (int id, AppDbContext db) =>
{
    var veiculo = await db.Veiculos.FindAsync(id);

    if (veiculo is null) return Results.NotFound();

    db.Veiculos.Remove(veiculo);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
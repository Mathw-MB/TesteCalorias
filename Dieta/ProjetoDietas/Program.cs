using ProjetoDietas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CsvHelper;
using System.Globalization;
using System.Text;
using CsvHelper.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();
var app = builder.Build();

// ======== POPULAR BANCO COM O CSV DO TACO ========
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDataContext>();
    ctx.Database.EnsureCreated();

   if (!ctx.Alimentos.Any())
    {
        var config = new CsvConfiguration(new CultureInfo("pt-BR"))
        {
            // O delimitador correto
            Delimiter = ";",
            
            // A configuração mais importante: diz para não ler a primeira linha como cabeçalho
            HasHeaderRecord = false,
        };

        using (var reader = new StreamReader("taco.csv", Encoding.UTF8))
        using (var csv = new CsvReader(reader, config))
        {
            // O resto do código permanece o mesmo
            csv.Context.RegisterClassMap<AlimentoMap>();
            var alimentos = csv.GetRecords<Alimento>().ToList();

            ctx.Alimentos.AddRange(alimentos);
            ctx.SaveChanges();
        }
        Console.WriteLine("✅ Banco de dados populado com os dados do TACO!");
    }
}

// Seus endpoints da API virão aqui...
app.MapGet("/", () => "API de Dietas - Base TACO");

// Exemplo de endpoint que você pode adicionar para testar
app.MapGet("/api/alimentos", (AppDataContext ctx) => {
    return Results.Ok(ctx.Alimentos.Take(10).ToList());
});


app.Run();
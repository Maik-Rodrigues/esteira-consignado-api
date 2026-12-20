using System.Text.Json.Serialization;
using EsteiraConsignado.Api;
using EsteiraConsignado.Api.Dados;
using EsteiraConsignado.Api.Dominio;

// Limites do simulador. Não são os limites oficiais do consignado.
const decimal ValorMaximo = 1_000_000m;
const int ParcelasMaximas = 120;
const decimal TaxaMaxima = 0.10m;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RepositorioPropostas>();

// Mostra o status como texto ("Digitada"), e não como número (0).
builder.Services.ConfigureHttpJsonOptions(opcoes =>
    opcoes.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.MapPost("/propostas", (NovaProposta dados, RepositorioPropostas repositorio) =>
{
    if (!Cpf.EhValido(dados.Cpf))
        return Results.BadRequest(new { erro = "CPF inválido." });

    if (dados.Valor > ValorMaximo || dados.Parcelas > ParcelasMaximas || dados.TaxaMensal > TaxaMaxima)
        return Results.BadRequest(new { erro = "Valor, parcelas ou taxa acima do limite." });

    try
    {
        var proposta = new Proposta
        {
            Cpf = dados.Cpf!,
            Valor = dados.Valor,
            Parcelas = dados.Parcelas,
            TaxaMensal = dados.TaxaMensal,
            ValorParcela = TabelaPrice.CalcularParcela(dados.Valor, dados.Parcelas, dados.TaxaMensal)
        };

        repositorio.Adicionar(proposta);
        return Results.Created($"/propostas/{proposta.Id}", proposta);
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new { erro = "Valor e parcelas devem ser maiores que zero, e a taxa não pode ser negativa." });
    }
});

app.MapGet("/propostas/{id}", (int id, RepositorioPropostas repositorio) =>
{
    Proposta? proposta = repositorio.BuscarPorId(id);

    if (proposta == null)
        return Results.NotFound(new { erro = "Proposta não encontrada." });

    return Results.Ok(proposta);
});

app.Run();

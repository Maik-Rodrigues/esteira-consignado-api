using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EsteiraConsignado.Tests;

public class EndpointsTests(WebApplicationFactory<Program> fabrica)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _http = fabrica.CreateClient();

    [Fact]
    public async Task Cria_e_depois_busca_a_proposta()
    {
        var criacao = await _http.PostAsJsonAsync("/propostas",
            new { cpf = "529.982.247-25", valor = 1000, parcelas = 12, taxaMensal = 0.01 });

        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);

        var proposta = await _http.GetFromJsonAsync<JsonElement>(criacao.Headers.Location);
        Assert.Equal(88.85m, proposta.GetProperty("valorParcela").GetDecimal());
        Assert.Equal("Digitada", proposta.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("11111111111", 1000, 12, 0.01)]
    [InlineData(null, 1000, 12, 0.01)]
    [InlineData("52998224725", -500, 12, 0.01)]
    [InlineData("52998224725", 1000, 0, 0.01)]
    [InlineData("52998224725", 1000, 12, -0.01)]
    [InlineData("52998224725", 1000001, 12, 0.01)]
    [InlineData("52998224725", 1000, 121, 0.01)]
    [InlineData("52998224725", 1000, 12, 0.11)]
    public async Task Dados_invalidos_devolvem_400(string? cpf, double valor, int parcelas, double taxaMensal)
    {
        var resposta = await _http.PostAsJsonAsync("/propostas", new { cpf, valor, parcelas, taxaMensal });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Proposta_que_nao_existe_devolve_404()
    {
        var resposta = await _http.GetAsync("/propostas/999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}

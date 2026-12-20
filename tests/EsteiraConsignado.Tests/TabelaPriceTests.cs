using EsteiraConsignado.Api.Dominio;

namespace EsteiraConsignado.Tests;

public class TabelaPriceTests
{
    [Fact]
    public void Calcula_parcela_com_juros()
    {
        Assert.Equal(88.85m, TabelaPrice.CalcularParcela(1000m, 12, 0.01m));
        Assert.Equal(528.71m, TabelaPrice.CalcularParcela(10000m, 24, 0.02m));
    }

    [Fact]
    public void Sem_juros_divide_o_valor_pelas_parcelas() =>
        Assert.Equal(100m, TabelaPrice.CalcularParcela(1200m, 12, 0m));

    [Theory]
    [InlineData(0, 12, 0.01)]
    [InlineData(1000, 0, 0.01)]
    [InlineData(1000, 12, -0.01)]
    public void Recusa_dados_invalidos(double valor, int parcelas, double taxa) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => TabelaPrice.CalcularParcela((decimal)valor, parcelas, (decimal)taxa));
}

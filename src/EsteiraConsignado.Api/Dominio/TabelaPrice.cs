namespace EsteiraConsignado.Api.Dominio;

public static class TabelaPrice
{
    /// <summary>Calcula a parcela fixa. Taxa em fração: 0.018 equivale a 1,8% ao mês.</summary>
    public static decimal CalcularParcela(decimal valor, int parcelas, decimal taxaMensal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(valor);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(parcelas);
        ArgumentOutOfRangeException.ThrowIfNegative(taxaMensal);

        // Sem juros, a fórmula dividiria por zero.
        if (taxaMensal == 0)
            return Arredondar(valor / parcelas);

        // Fórmula: valor * i / (1 - (1 + i)^-n)
        // O laço evita Math.Pow, que trabalha com double.
        decimal fator = 1;
        for (int i = 0; i < parcelas; i++)
            fator *= 1 + taxaMensal;

        return Arredondar(valor * taxaMensal / (1 - 1 / fator));
    }

    private static decimal Arredondar(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}

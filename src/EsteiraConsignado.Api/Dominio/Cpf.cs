namespace EsteiraConsignado.Api.Dominio;

public static class Cpf
{
    /// <summary>Confere os dois dígitos verificadores. Aceita CPF com ou sem pontuação.</summary>
    public static bool EhValido(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        string numeros = cpf.Replace(".", "").Replace("-", "").Trim();

        if (numeros.Length != 11 || !numeros.All(char.IsAsciiDigit))
            return false;

        // CPFs como 111.111.111-11 passam no cálculo, mas não são válidos.
        if (numeros.Distinct().Count() == 1)
            return false;

        return CalcularDigito(numeros, 9) == numeros[9] - '0'
            && CalcularDigito(numeros, 10) == numeros[10] - '0';
    }

    // Os pesos diminuem até 2: começam em 10 no primeiro dígito e em 11 no segundo.
    private static int CalcularDigito(string numeros, int quantidade)
    {
        int soma = 0;
        for (int i = 0; i < quantidade; i++)
            soma += (numeros[i] - '0') * (quantidade + 1 - i);

        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}

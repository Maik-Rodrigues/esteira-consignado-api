namespace EsteiraConsignado.Api;

/// <summary>Dados que a API recebe para criar uma proposta.</summary>
public record NovaProposta(string? Cpf, decimal Valor, int Parcelas, decimal TaxaMensal);

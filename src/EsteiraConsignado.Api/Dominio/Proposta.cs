namespace EsteiraConsignado.Api.Dominio;

public class Proposta
{
    public int Id { get; set; }
    public string Cpf { get; set; } = "";
    public decimal Valor { get; set; }
    public int Parcelas { get; set; }
    public decimal TaxaMensal { get; set; }
    public decimal ValorParcela { get; set; }
    public StatusProposta Status { get; set; } = StatusProposta.Digitada;
}

namespace EsteiraConsignado.Api.Dominio;

public enum StatusProposta
{
    Digitada,
    EmAnalise,
    Aprovada,
    Recusada,
    Paga
}

public static class StatusPropostaRegras
{
    /// <summary>Digitada → EmAnalise → Aprovada → Paga, ou EmAnalise → Recusada.</summary>
    public static bool PodeMudarPara(this StatusProposta atual, StatusProposta novo) =>
        (atual, novo) switch
        {
            (StatusProposta.Digitada, StatusProposta.EmAnalise) => true,
            (StatusProposta.EmAnalise, StatusProposta.Aprovada) => true,
            (StatusProposta.EmAnalise, StatusProposta.Recusada) => true,
            (StatusProposta.Aprovada, StatusProposta.Paga) => true,
            _ => false
        };
}

using EsteiraConsignado.Api.Dominio;

namespace EsteiraConsignado.Tests;

public class StatusPropostaTests
{
    [Fact]
    public void Permite_somente_as_mudancas_da_esteira()
    {
        var permitidas = new HashSet<(StatusProposta, StatusProposta)>
        {
            (StatusProposta.Digitada, StatusProposta.EmAnalise),
            (StatusProposta.EmAnalise, StatusProposta.Aprovada),
            (StatusProposta.EmAnalise, StatusProposta.Recusada),
            (StatusProposta.Aprovada, StatusProposta.Paga)
        };

        foreach (var atual in Enum.GetValues<StatusProposta>())
            foreach (var novo in Enum.GetValues<StatusProposta>())
                Assert.Equal(permitidas.Contains((atual, novo)), atual.PodeMudarPara(novo));
    }
}

using EsteiraConsignado.Api.Dominio;

namespace EsteiraConsignado.Tests;

public class CpfTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    [InlineData("11144477735")]
    public void Aceita_cpf_com_digitos_corretos(string cpf) => Assert.True(Cpf.EhValido(cpf));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("5299822472")]
    [InlineData("52998224715")] // primeiro dígito verificador errado
    [InlineData("52998224724")] // segundo dígito verificador errado
    [InlineData("11111111111")]
    [InlineData("5299822472a")]
    public void Recusa_cpf_invalido(string? cpf) => Assert.False(Cpf.EhValido(cpf));
}

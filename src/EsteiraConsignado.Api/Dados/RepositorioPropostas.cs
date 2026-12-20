using EsteiraConsignado.Api.Dominio;

namespace EsteiraConsignado.Api.Dados;

/// <summary>Guarda as propostas em memória. Elas somem quando a API é reiniciada.</summary>
public class RepositorioPropostas
{
    private readonly Dictionary<int, Proposta> _propostas = new();
    private readonly Lock _trava = new();

    public void Adicionar(Proposta proposta)
    {
        // A API atende vários pedidos ao mesmo tempo. A trava evita ids repetidos.
        lock (_trava)
        {
            proposta.Id = _propostas.Count + 1;
            _propostas.Add(proposta.Id, proposta);
        }
    }

    public Proposta? BuscarPorId(int id)
    {
        lock (_trava)
        {
            return _propostas.GetValueOrDefault(id);
        }
    }
}

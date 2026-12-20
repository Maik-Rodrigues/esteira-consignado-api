# Esteira de Consignado API

API em C# que simula o início do caminho de uma proposta de crédito consignado. É um projeto de estudo e usa somente dados fictícios.

## O que ela faz

| Endpoint | Função | Respostas |
|---|---|---|
| `POST /propostas` | Valida os dados, calcula a parcela e cria a proposta | 201 ou 400 |
| `GET /propostas/{id}` | Busca uma proposta | 200 ou 404 |

As propostas ficam em memória e somem quando a API é reiniciada.

## Regras

- O CPF precisa ter dígitos verificadores válidos.
- A parcela é calculada pela Tabela Price, com `decimal`.
- O status segue a ordem: `Digitada → EmAnalise → Aprovada → Paga`. Uma proposta em análise também pode ser `Recusada`. Essa regra está pronta e testada, mas ainda não tem endpoint.

## Como rodar

Requer o [SDK do .NET 10](https://dotnet.microsoft.com/download).

```
dotnet run --project src/EsteiraConsignado.Api --launch-profile http
```

Com a API rodando, use o arquivo [propostas.http](src/EsteiraConsignado.Api/propostas.http) para testar. No VS Code, ele precisa da extensão REST Client.

Exemplo de envio para `POST /propostas`:

```json
{ "cpf": "529.982.247-25", "valor": 1000, "parcelas": 12, "taxaMensal": 0.01 }
```

Resposta:

```json
{
  "id": 1,
  "cpf": "529.982.247-25",
  "valor": 1000,
  "parcelas": 12,
  "taxaMensal": 0.01,
  "valorParcela": 88.85,
  "status": "Digitada"
}
```

## Testes

```
dotnet test
```

## Próximas etapas

- [x] Regras de negócio e testes
- [x] Endpoints para criar e buscar propostas
- [ ] Endpoint para mudar o status
- [ ] Banco de dados

## Uso de IA

Este projeto foi desenvolvido com a ajuda do Claude Code.

# Esteira de Consignado API

API em C# que simula o caminho de uma proposta de crédito consignado. É um projeto de estudo e usa somente dados fictícios.

> **Em desenvolvimento.** As regras de negócio estão prontas. Os endpoints e o banco de dados são as próximas etapas.

## Regras

- O CPF precisa ter dígitos verificadores válidos.
- A parcela é calculada pela Tabela Price, com `decimal`.
- O status segue a ordem: `Digitada → EmAnalise → Aprovada → Paga`. Uma proposta em análise também pode ser `Recusada`.

## Como rodar os testes

Requer o [SDK do .NET 10](https://dotnet.microsoft.com/download).

```
dotnet test
```

## Próximas etapas

- [x] Regras de negócio e testes
- [ ] Banco de dados SQLite
- [ ] Endpoints para criar, buscar, filtrar e mudar o status

## Uso de IA

Este projeto foi desenvolvido com a ajuda do Claude Code.

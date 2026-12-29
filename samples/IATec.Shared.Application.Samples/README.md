# IATec.Shared.Application.Samples

Exemplo executável dos contratos de paginação da library `IATec.Shared.Application`.

## Métodos e tipos demonstrados

| API | Uso |
|---|---|
| `FilterParams` | Classe específica da feature herda os parâmetros comuns e define o filtro próprio |
| `Page<T>.Set` | Cria o envelope paginado com o total e as linhas da página |

## Boas práticas demonstradas

- `FilterParams` é herdado por um filtro específico, sem duplicar `Page`, `Limit`, `OrderBy` ou `OrderDirection`.
- A propriedade de ordenação usa `nameof` em vez de um nome de propriedade duplicado como string.
- `Page<T>` recebe uma coleção concreta e não nula.
- A paginação é base zero (`Page = 0`).

Execute com:

```bash
dotnet run --project samples/IATec.Shared.Application.Samples
```

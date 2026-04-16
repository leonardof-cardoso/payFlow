# PayFlow - API de Pagamentos

API feita em **.NET 8** que processa pagamentos escolhendo automaticamente entre dois provedores.

## O que faz (resumido)

1. Recebe uma requisição `POST /payments` com um valor
2. Escolhe o provedor baseado no valor (FastPay < R$100, SecurePay >= R$100)
3. Se o provedor escolhido não responder, tenta o outro (fallback)
4. Calcula a taxa de cada provedor
5. Retorna o pagamento processado

## Estrutura (entenda assim)

| Arquivo | O que faz |
|---------|-----------|
| `PaymentsController.cs` | Recebe o POST da internet |
| `PaymentService.cs` | A lógica: qual provedor usar, tentar outro se falhar |
| `FastPayProvider.cs` | Envia para o FastPay (para valores pequenos) |
| `SecurePayProvider.cs` | Envia para o SecurePay (para valores grandes) |
| `Models/*.cs` | As estruturas dos dados (request, response) |

## Como rodar

```bash
# No terminal, na raiz do projeto:
dotnet run --project src/PayFlow.Api/PayFlow.Api.csproj
```

A API fica em `

## Testando

Pelo PowerShell:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:8080/payments `
  -ContentType 'application/json' `
  -Body '{"amount":120.50,"currency":"BRL"}'
```

Resposta:
```json
{
  "id": 1,
  "provider": "SecurePay",
  "grossAmount": 120.50,
  "fee": 4.01,
  "netAmount": 116.49
}
```

## Regras

- **FastPay**: valor < R$100 | taxa 3,49%
- **SecurePay**: valor >= R$100 | taxa 2,99% + R$0,40
- **Fallback**: se um cair, tenta o outro

## Com Dockerhttp://localhost:8080`

```bash
docker compose up --build
```

> Separei porque cada provedor tem um contrato diferente. O FastPay usa `transaction_amount`, `payer.email` e `installments`. O SecurePay usa `amount_cents`, `currency_code` e `client_reference`. Entao deixei cada classe responsavel por montar seu proprio payload, e o service ficou responsavel so pela regra de negocio.

## O que eu melhoraria em um projeto real

Em um projeto real eu melhoraria:

- salvaria os pagamentos em banco de dados;
- chamaria os provedores via `HttpClient`;
- adicionaria logs;
- adicionaria tratamento de erro mais detalhado;
- criaria health check para saber se o provedor esta disponivel;
- adicionaria autenticacao na API.

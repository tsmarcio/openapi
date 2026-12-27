![OpenAPI · Integração com a BrasilAPI](imagens/capa.svg)

![OpenAPI](https://img.shields.io/badge/OpenAPI-3.0-6BA539?style=for-the-badge&logo=openapiinitiative&logoColor=white)
![JSON](https://img.shields.io/badge/JSON-000000?style=for-the-badge&logo=json&logoColor=white)
![Swagger UI](https://img.shields.io/badge/Swagger_UI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)
![C#/.NET](https://img.shields.io/badge/C%23%2F.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![BrasilAPI](https://img.shields.io/badge/BrasilAPI-dados_públicos_do_Brasil-009C3B?style=for-the-badge)

# OpenAPI — Integração com a BrasilAPI (cópia de estudo)

Este repositório guarda a **especificação OpenAPI da BrasilAPI** (`openapi.json`) e mostra, com exemplos que funcionam, como eu integro sistemas com **dados públicos do Brasil** sem reinventar a roda: em vez de montar e manter tabelas próprias de CEP, CNPJ, bancos, feriados ou FIPE, o sistema consulta a fonte pública pelo contrato da API — com endereço, formato de resposta e erros descritos antes de escrever a primeira linha de código.

É o tipo de integração que entra direto nos meus projetos: cadastro de clientes preenchendo endereço pelo CEP e conferindo empresa pelo CNPJ, sistemas web validando dados na entrada e automações consultando feriados, taxas e bancos. Aqui o estudo está aplicado e demonstrado em **JavaScript** e **C#/.NET**, as duas frentes em que trabalho.

> ⚠️ **Cópia de estudo, com a fonte declarada:** a BrasilAPI **não é minha** — é um serviço público de terceiros, e este repositório **não é a API**, é a especificação dela guardada para estudo e integração. A fonte oficial e atualizada é [brasilapi.com.br](https://brasilapi.com.br/); confira lá antes de usar em produção, porque esta cópia pode estar desatualizada.

## 🛠️ Ferramentas
- OpenAPI
- Swagger UI
- Swagger Codegen / OpenAPI Generator
- BrasilAPI (especificação de estudo)
- GitHub

## 💻 Linguagens usadas
- JSON
- JavaScript (exemplo de consumo)
- C# (exemplo de consumo)
- Markdown (README)

## Consultas que a especificação cobre

Endpoints reais do arquivo [`openapi.json`](openapi.json) deste repositório (todos `GET`, sem chave de acesso):

| Endpoint | Para que serve |
|---|---|
| `/cep/v2/{cep}` | Endereço completo a partir do CEP |
| `/cnpj/v1/{cnpj}` | Dados de uma empresa a partir do CNPJ |
| `/banks/v1` | Lista de todos os bancos do Brasil |
| `/ddd/v1/{ddd}` | Estado e cidades de um DDD |
| `/feriados/v1/{ano}` | Feriados nacionais de um ano |
| `/fipe/preco/v1/{codigoFipe}` | Preço de veículo pela tabela FIPE |
| `/ibge/uf/v1` | Todos os estados do Brasil |
| `/taxas/v1` | Taxas de juros e índices oficiais |
| `/pix/v1/participants` | Participantes do Pix |
| `/registrobr/v1/{domain}` | Situação de um domínio .br |
| `/cptec/v1/clima/previsao/{cityCode}` | Previsão do tempo de uma cidade |

A especificação completa tem mais consultas — câmbio, corretoras da CVM, ISBN, NCM, municípios do IBGE e clima/ondas do CPTEC/INPE, entre outras.

## Exemplos de consumo

Dois exemplos reais, comentados e com tratamento de erro, consultando o CEP da Praça da Sé (`01001000`). Sem chave, sem token.

**JavaScript (Node 18+)** — arquivo completo em [`exemplos/consulta-cep.js`](exemplos/consulta-cep.js):

```js
const resposta = await fetch("https://brasilapi.com.br/api/cep/v2/01001000");
if (!resposta.ok) {
  console.error(`A BrasilAPI respondeu com erro ${resposta.status}.`);
} else {
  const endereco = await resposta.json();
  console.log(`${endereco.street}, ${endereco.neighborhood} — ${endereco.city}/${endereco.state}`);
}
```

**C#/.NET** — arquivo completo em [`exemplos/ConsultaCep.cs`](exemplos/ConsultaCep.cs):

```csharp
using var http = new HttpClient { BaseAddress = new Uri("https://brasilapi.com.br/api/") };
var endereco = await http.GetFromJsonAsync<Endereco>("cep/v2/01001000");
Console.WriteLine($"{endereco.Logradouro}, {endereco.Bairro} — {endereco.Cidade}/{endereco.Uf}");
```

## Como usar a especificação

- **Explorar visualmente:** abra o `openapi.json` no [Swagger UI](https://editor.swagger.io/) e teste cada consulta pela tela, sem escrever código.
- **Gerar cliente pronto:** com o [OpenAPI Generator](https://openapi-generator.tech/) ou o Swagger Codegen, a especificação vira código de integração na linguagem do projeto — o contrato manda, o código obedece.
- **Conferir a fonte oficial:** a documentação viva da BrasilAPI está em [brasilapi.com.br](https://brasilapi.com.br/). Antes de usar em produção, compare com a oficial — esta cópia é de estudo e pode estar desatualizada.

---

**Márcio Teles** — Analista de Sistemas Sênior · [Portfólio](https://tsmarcio.github.io/powerbi-portfolio/) · [GitHub](https://github.com/tsmarcio)

Documentação de boas práticas em `docs/boas-praticas/`.

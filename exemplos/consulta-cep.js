// Exemplo de consumo da BrasilAPI em JavaScript (Node 18 ou mais novo).
// Consulta o endereço de um CEP usando o endpoint descrito na
// especificação OpenAPI deste repositório: GET /cep/v2/{cep}
// Não precisa de chave nem token: é uma API pública.
//
// Como rodar:  node exemplos/consulta-cep.js
// Para outro CEP, troque o valor da constante abaixo.

const cep = "01001000"; // Praça da Sé, São Paulo/SP

async function consultarCep(cep) {
  const url = `https://brasilapi.com.br/api/cep/v2/${cep}`;

  let resposta;
  try {
    resposta = await fetch(url);
  } catch (erro) {
    // Cai aqui se não houver internet ou o serviço não responder.
    console.error("Não foi possível falar com a BrasilAPI:", erro.message);
    process.exitCode = 1;
    return;
  }

  if (!resposta.ok) {
    // CEP inexistente ou inválido volta como erro HTTP (ex.: 404).
    console.error(`A BrasilAPI respondeu com erro ${resposta.status} para o CEP ${cep}.`);
    process.exitCode = 1;
    return;
  }

  const endereco = await resposta.json();

  console.log(`CEP:        ${endereco.cep}`);
  console.log(`Logradouro: ${endereco.street ?? "(não informado)"}`);
  console.log(`Bairro:     ${endereco.neighborhood ?? "(não informado)"}`);
  console.log(`Cidade/UF:  ${endereco.city}/${endereco.state}`);
}

await consultarCep(cep);

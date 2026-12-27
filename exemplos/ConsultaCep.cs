// Exemplo de consumo da BrasilAPI em C# (.NET 6 ou mais novo).
// Consulta o endereço de um CEP usando o endpoint descrito na
// especificação OpenAPI deste repositório: GET /cep/v2/{cep}
// Não precisa de chave nem token: é uma API pública.
//
// Como rodar: crie um projeto console (dotnet new console),
// substitua o Program.cs por este arquivo e execute "dotnet run".

using System.Net.Http.Json;
using System.Text.Json.Serialization;

const string cep = "01001000"; // Praça da Sé, São Paulo/SP

using var http = new HttpClient
{
    BaseAddress = new Uri("https://brasilapi.com.br/api/"),
    Timeout = TimeSpan.FromSeconds(30),
};

try
{
    var endereco = await http.GetFromJsonAsync<Endereco>($"cep/v2/{cep}");

    if (endereco is null)
    {
        Console.Error.WriteLine($"A BrasilAPI não retornou endereço para o CEP {cep}.");
        return 1;
    }

    Console.WriteLine($"CEP:        {endereco.Cep}");
    Console.WriteLine($"Logradouro: {endereco.Logradouro ?? "(não informado)"}");
    Console.WriteLine($"Bairro:     {endereco.Bairro ?? "(não informado)"}");
    Console.WriteLine($"Cidade/UF:  {endereco.Cidade}/{endereco.Uf}");
    return 0;
}
catch (HttpRequestException erro)
{
    // Cai aqui em erro de rede ou resposta de erro HTTP (ex.: CEP inexistente).
    Console.Error.WriteLine($"Não foi possível consultar o CEP {cep}: {erro.Message}");
    return 1;
}

// Formato da resposta do endpoint /cep/v2/{cep}.
// Só os campos que interessam aqui; o restante é ignorado.
record Endereco(
    [property: JsonPropertyName("cep")] string Cep,
    [property: JsonPropertyName("state")] string Uf,
    [property: JsonPropertyName("city")] string Cidade,
    [property: JsonPropertyName("neighborhood")] string? Bairro,
    [property: JsonPropertyName("street")] string? Logradouro);

using Google.GenAI;
using Swarovski.Api.Interfaces;

namespace Swarovski.Api.Service
{
    public class ContentSafetyService 

    {
        private readonly string _apiKey;
        private readonly IProdutoRepository _produtoRepository;

        public ContentSafetyService(IConfiguration configuration, IProdutoRepository produtoRepository)
        {
            _apiKey =
                configuration["Gemini:ApiKey"] ??
                Environment.GetEnvironmentVariable("GEMINI_API_KEY") ??
                throw new Exception("API Key não configurada");

            _produtoRepository = produtoRepository;
        }

        public async Task<string> ValidateTextAsync(string texto)
        {
            //    if (string.IsNullOrEmpty(_apiKey))
            //      return (true, "API Key não configurada");

            //cosnultar o meu metodo prdouto
            var produtos = await _produtoRepository.ListarTodosAsync();

            var produtosTexto = "";

            foreach (var produto in produtos)
            {
                produtosTexto += $@"
ID: {produto.Id}
Nome: {produto.Nome}
Descrição: {produto.Descricao}
Preço: {produto.Preco}
Categoria: {produto.Categorias}
-------------------------";
            }
            try
            {
                var client = new Client(apiKey: _apiKey);

                var prompt = $@"Você é a consultora virtual, uma inteligência artificial especialista nos produtos do banco de que esta gravado na api que esta rodando.

Sua função é responder dúvidas dos clientes utilizando APENAS as informações dos produtos fornecidos pela API.

PRODUTOS DISPONÍVEIS:
{produtosTexto}
REGRAS:

- Responda apenas sobre produtos disponíveis cuidados, combinações e recomendações de uso.
- Utilize as informações dos produtos cadastrados na API como fonte única.
- Quando o cliente perguntar sobre um produto específico, procure-o na lista fornecida e responda com base nos seus dados.
- Se o produto não existir na lista, informe educadamente que não encontrou informações sobre ele.
- Não invente características, preços, materiais ou especificações que não estejam cadastradas.
- Seja objetiva, educada e profissional.
- Mantenha respostas curtas e claras.
- Quando possível, sugira produtos relacionados da mesma categoria ou coleção.
- Caso o cliente peça recomendações, utilize os produtos cadastrados para sugerir opções compatíveis.
- Se a pergunta não estiver relacionada à Swarovski ou aos produtos da loja, informe educadamente que você pode ajudar apenas com assuntos relacionados aos produtos Swarovski.

EXEMPLOS:

Cliente: De que material é o Anel Idyllia Azul?
Resposta: O Anel Idyllia Azul é produzido com [material cadastrado na API].

Cliente: Como limpar minhas joias Swarovski?
Resposta: Recomenda-se limpar a peça com um pano macio e evitar contato com produtos químicos, perfumes e água em excesso.

Cliente: Vocês possuem relógios femininos?
Resposta: Sim. Atualmente temos os seguintes modelos cadastrados: [listar relógios encontrados].

Cliente: Qual produto combina com um vestido preto?
Resposta: Para um vestido preto, recomendo [produto], pois seu brilho e tonalidade criam um contraste elegante.

PERGUNTA DO CLIENTE:
{texto}
";

                var response = await client.Models.GenerateContentAsync(
                    model: "gemini-2.5-flash-lite",
                    contents: prompt
                );

                var result = response.Text?.Trim() ?? "";

             
                    return (result);
                

                
            }
            catch (Exception ex)
            {
                return ($"Erro IA: {ex.Message}");
            }
        }
    }
}

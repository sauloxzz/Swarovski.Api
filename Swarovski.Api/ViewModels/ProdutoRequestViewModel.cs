using System.ComponentModel.DataAnnotations;

namespace Swarovski.Api.ViewModels
{
    public class ProdutoRequestViewModel
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório")]
        public required string Nome { get; set; }
        public string? Descricao { get; set; }
        [Required(ErrorMessage = "O preço do produto é obrigatório")]
        public required decimal Preco { get; set; }
        public required List<string> Categorias { get; set; } = new();
        public List<string>? Imagens { get; set; } = new();
    }
}

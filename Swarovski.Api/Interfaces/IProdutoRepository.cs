using Swarovski.Api.ViewModels;

namespace Swarovski.Api.Interfaces
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<ProdutoResponseViewModel>> ListarTodosAsync();
        Task<ProdutoResponseViewModel?> BuscarPorIdAsync(int id);
        Task<ProdutoResponseViewModel> CadastrarAsync(ProdutoRequestViewModel bolo);
        Task<bool> AtualizarAsync(int id, ProdutoResponseViewModel produto);
        Task<bool> RemoverAsync(int id);
    }
}

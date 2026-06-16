using Swarovski.Api.Domains;
using Swarovski.Api.ViewModels;

namespace Swarovski.Api.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarEmailEsenhaAsync(LoginViewModel login);
    }
}

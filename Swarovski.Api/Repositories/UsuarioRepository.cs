using Microsoft.EntityFrameworkCore;
using Swarovski.Api.Context;
using Swarovski.Api.Domains;
using Swarovski.Api.Interfaces;
using Swarovski.Api.Utils;
using Swarovski.Api.ViewModels;

namespace Swarovski.Api.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SwarovskiContext _context;
        public UsuarioRepository(SwarovskiContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ValidarEmailEsenhaAsync(LoginViewModel login)
        {
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Email == login.Email);

                if (usuario == null)
                    return null;

                if (SenhaUtils.EstaHashada(usuario.Senha))
                {
                    if (SenhaUtils.VerificarSenha(login.Senha, usuario.Senha))
                        return usuario;

                    return null;
                }
                else
                {
                    if (usuario.Senha == login.Senha)
                    {
                        usuario.Senha = SenhaUtils.HashSenha(login.Senha);
                        await _context.SaveChangesAsync();
                        return usuario;
                    }

                    return null;
                }
            }
        }
        
    }
}

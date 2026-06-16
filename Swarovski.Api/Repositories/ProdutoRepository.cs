using Microsoft.EntityFrameworkCore;
using Swarovski.Api.Context;
using Swarovski.Api.Domains;
using Swarovski.Api.Interfaces;
using Swarovski.Api.ViewModels;

namespace Swarovski.Api.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly SwarovskiContext _context;

        public ProdutoRepository(SwarovskiContext context)
        {
            _context = context;
        }

        public async Task<bool> AtualizarAsync(int id, ProdutoResponseViewModel ProdutoAtualizado)
        {

            var produto = await _context.Produtos
                .Include(p => p.Categoria)
                .Include(p => p.ProdutoImagens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produto == null)
                throw new KeyNotFoundException("Produto não encontrado");

            produto.Nome = ProdutoAtualizado.Nome ?? produto.Nome;
            produto.Descricao = ProdutoAtualizado.Descricao;
            produto.Preco = ProdutoAtualizado.Preco;
           

            produto.Categoria.Clear();

            var categorias = await ObterCategoriasAsync(ProdutoAtualizado.Categorias);

            foreach (var categoria in categorias)
            {
                produto.Categoria.Add(categoria);
            }

            if (produto.ProdutoImagens.Any())
            {
                _context.ProdutoImagens.RemoveRange(produto.ProdutoImagens);
                produto.ProdutoImagens.Clear();
            }

            if (ProdutoAtualizado.Imagens != null)
            {
                foreach (var imagem in ProdutoAtualizado.Imagens)
                {
                    produto.ProdutoImagens.Add(new ProdutoImagen
                    {
                        CaminhoImagem = imagem,
                    });
                }
            }

            await _context.SaveChangesAsync();

            return true;

        }




        public async Task<ProdutoResponseViewModel?> BuscarPorIdAsync(int id)
        {
            var Produto = await _context.Produtos
                .Include (p => p.Categoria)
                .Include(p => p.ProdutoImagens)
                .FirstOrDefaultAsync(p => p.Id == id);

            return Produto == null ? null : MapToResponse(Produto);

        }




        public async Task<ProdutoResponseViewModel> CadastrarAsync(ProdutoRequestViewModel produto)
        {
            var novoProduto = new Produto
            {
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco
            };

            novoProduto.Categoria = await ObterCategoriasAsync(produto.Categorias);
            novoProduto.ProdutoImagens = produto.Imagens?
                .Select(img => new ProdutoImagen { CaminhoImagem = img })
                .ToList() ?? new List<ProdutoImagen>();

            _context.Produtos.Add(novoProduto);
            await _context.SaveChangesAsync();

            return MapToResponse(novoProduto);
        }





        public async Task<IEnumerable<ProdutoResponseViewModel>> ListarTodosAsync()
        {
            var Produtos = await _context.Produtos.Include(p => p.Categoria).Include(p => p.ProdutoImagens).ToListAsync();

            return Produtos.Select(MapToResponse);
        }







        public async Task<bool> RemoverAsync(int id)
        {
            var produto = await _context.Produtos
               .Include(p => p.Categoria)
               .Include(p => p.ProdutoImagens)
               .FirstOrDefaultAsync(b => b.Id == id);

            if (produto == null)
                throw new KeyNotFoundException("Produto não encontrado");

            if (produto.ProdutoImagens.Any())
                _context.ProdutoImagens.RemoveRange(produto.ProdutoImagens);

            if (produto.Categoria.Any())
                produto.Categoria.Clear();

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return true;
        }


        private static ProdutoResponseViewModel MapToResponse(Produto produto)
        {
            return new ProdutoResponseViewModel
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Categorias = produto.Categoria.Select(c => c.Nome).ToList(),
                Imagens = produto.ProdutoImagens.Select(i => i.CaminhoImagem).ToList(),
            };
        }


        private async Task<List<Categoria>> ObterCategoriasAsync(IEnumerable<string>? categorias)
        {
            var lista = new List<Categoria>();

            if (categorias == null)
                return lista;

            foreach (var nome in categorias
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
            )
            {
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Nome == nome);

                if (categoria == null)
                {
                    categoria = new Categoria
                    {
                        Nome = nome,
                    };
                    _context.Categorias.Add(categoria);
                }

                lista.Add(categoria);
            }

            return lista;

        }








    }
}

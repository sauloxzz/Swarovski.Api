using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Swarovski.Api.Domains;

public partial class Produto
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Preco { get; set; }

    [InverseProperty("Produto")]
    public virtual ICollection<ProdutoImagen> ProdutoImagens { get; set; } = new List<ProdutoImagen>();

    [ForeignKey("ProdutoId")]
    [InverseProperty("Produtos")]
    public virtual ICollection<Categoria> Categoria { get; set; } = new List<Categoria>();
}

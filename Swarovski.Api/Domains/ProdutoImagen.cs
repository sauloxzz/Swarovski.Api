using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Swarovski.Api.Domains;

public partial class ProdutoImagen
{
    [Key]
    public int Id { get; set; }

    public int ProdutoId { get; set; }

    [StringLength(255)]
    public string CaminhoImagem { get; set; } = null!;

    [ForeignKey("ProdutoId")]
    [InverseProperty("ProdutoImagens")]
    public virtual Produto Produto { get; set; } = null!;
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GestaoLojaAPI.Entities
{
    public class Produto
    {
        public int Id { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Nome required")]
        public string? Nome { get; set; } // ponto de interrogação quer dizer que pode ser nulo o valor

        [StringLength(200)]
        [Required(ErrorMessage = "Detalhe required")]
        public string? Detalhe { get; set; }

        [StringLength(200)]
        public string? UrlImage { get; set; }
        public byte[]? Imagem { get; set; }

        [Required(ErrorMessage = "Preco required")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "Promocao required")]
        public bool Promocao { get; set; }

        [Required(ErrorMessage = "Mais vendido required")]
        public bool MaisVendido { get; set; }

        [Required(ErrorMessage = "Em Stock required")]
        public decimal EmStock { get; set; }

        [Required(ErrorMessage = "Disponivel required")]
        public bool Disponivel { get; set; }
        public string? Origem { get; set; }

        [Required(ErrorMessage = "CategoriaId required")]
        public int CategoriaId { get; set; }
        public Categoria categoria { get; set; }

        [JsonIgnore]
        public int? ModoEntregaId { get; set; }
        public ModoEntrega modoentrega {  get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }


    }
}

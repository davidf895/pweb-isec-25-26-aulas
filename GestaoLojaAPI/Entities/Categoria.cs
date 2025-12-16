using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoLojaAPI.Entities
{
    public class Categoria
    {

        public int Id { get; set; }

        
        [Required(ErrorMessage = "Nome required")]
        public string? Nome { get; set; }
        //[Required(ErrorMessage = "Ordem required")]
        public int? Ordem { get; set; }
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; }

        [NotMapped] //para não ser convertido em entidade na db, tem que ficar em cima de cada entidade diferente, pudemos meter em vez de notmapped
        //foreign key, ranges, valor obrigatorio, etc
        public IFormFile? ImagemFile { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestaoLojaAPI.Entities
{
    public class ModoEntrega
    {
        public int ID { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Nome required")]
        public string? Nome { get; set; }

        [StringLength(200)]
        public string? Detalhe { get; set; }

        [JsonIgnore]
        public ICollection<Produto>? produtos { get; set; }
    }
}

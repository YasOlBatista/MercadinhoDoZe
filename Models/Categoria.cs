using System.ComponentModel.DataAnnotations;

namespace MercadinhoDoZe.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(100, ErrorMessage = "O nome do produto deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; }
    }
}

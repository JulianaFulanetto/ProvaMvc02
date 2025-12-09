using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prova02.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "O Nome do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Nome")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O Fabricante do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Fabricante")]
        public string? Fabricante { get; set; }

        [Required(ErrorMessage = "O Modelo do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Modelo")]
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "O Referência do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Referência")]
        public string? Referencia { get; set; }

        [Required(ErrorMessage = "A Localização do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Localização")]
        public string? Localizacao { get; set; }

        [Display(Name = "Observações")]
        [DataType(DataType.MultilineText)]
        public string? Observacao { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "O Estoque Atual não pode ser negativo")]
        [Display(Name = "Estoque Atual")]
        public int EstoqueAtual { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "O Estoque Mínimo não pode ser negativo")]
        [Display(Name = "Estoque Mínimo")]
        public int EstoqueMinimo { get; set; }

    }
}

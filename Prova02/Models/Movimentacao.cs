using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prova02.Models
{
    public class Movimentacao
    {
        public int MovimentacaoId { get; set; }

        // Relacionamento com o Produto
        [Required(ErrorMessage = "O Produto é obrigatório")]
        [Display(Name = "Produto")]
        public int ProdutoId { get; set; }

        public Produto? Produto { get; set; }

        //Relacionamento com a Tabela de usuários (Identity Framework)
        public string? UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }

        [Required(ErrorMessage = "O Produto é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "Digite uma quantidade válida")]
        public int Quantidade { get; set; }

        [Required]
        [AllowedValues("E", "S", ErrorMessage = "Selecione o Tipo de Movimentações entre Entradas ou Saidas")]
        [Display(Name = "Tipo de Movimentação")]
        public string? Tipo { get; set; } //Tipo de movimentação (ENTRADA ou SAIDA)  

        [Required(ErrorMessage = "O Ordem de Serviço do produto é obrigatório")]
        [StringLength(100)]
        [Display(Name = "Ordem de Serviço")]
        public string? OrdemServico { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroUsuarios.Models
{
    [Table("chamados")]
    public class Chamado
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("cliente_id")]
        public int ClienteId { get; set; }

        [Column("fornecedor_id")]
        public int? FornecedorId { get; set; }

        [Required]
        [Column("data")]
        public DateTime Data { get; set; }

        [Required]
        [Column("horario")]
        public TimeSpan Horario { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(100)]
        public string Status { get; set; } = string.Empty;

        [Column("descricao")]
        [MaxLength(500)]
        public string? Descricao { get; set; }

        [Column("acompanhamento")]
        [MaxLength(500)]
        public string? Acompanhamento { get; set; }

        [Column("obs")]
        [MaxLength(500)]
        public string? Obs { get; set; }

        [Column("orcamento")]
        [MaxLength(100)]
        public string? Orcamento { get; set; }

        [Column("reajuste")]
        [MaxLength(100)]
        public string? Reajuste { get; set; }

        [Column("obs_reajuste")]
        [MaxLength(500)]
        public string? ObsReajuste { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}

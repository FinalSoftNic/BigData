using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoBigData.Models
{
    [Table("Tarjetas")]
    public class Tarjeta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdTarjeta { get; set; }

        [Required]
        [MaxLength(30)]
        public string NumeroTarjeta { get; set; }

        [Required]
        [MaxLength(30)]
        public string? TipoTarjeta { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LimiteCredito { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoUtilizado { get; set; } = 0.00m;

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "ACTIVA";

        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        public Cliente? Cliente { get; set; }
    }
}
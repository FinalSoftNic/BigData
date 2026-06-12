using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoBigData.Models
{
    [Table("Movimientos")]
    public class Movimiento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdMovimiento { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string? TipoMovimiento { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        [ForeignKey("Cuenta")]
        public int IdCuenta { get; set; }

        public Cuenta? Cuenta { get; set; }
    }
}
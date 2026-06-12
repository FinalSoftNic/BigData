using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoBigData.Models
{
    [Table("Transferencias")]
    public class Transferencia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdTransferencia { get; set; }

        [ForeignKey("CuentaOrigen")]
        public int IdCuentaOrigen { get; set; }

        [ForeignKey("CuentaDestino")]
        public int IdCuentaDestino { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public DateTime FechaTransferencia { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "COMPLETADA";

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        public Cuenta? CuentaOrigen { get; set; }
        public Cuenta? CuentaDestino { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoBigData.Models
{
    [Table("Cuentas")]
    public class Cuenta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCuenta { get; set; }

        [Required]
        [MaxLength(20)]
        public string? NumeroCuenta { get; set; }

        [Required]
        [MaxLength(50)]
        public string? TipoCuenta { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Saldo { get; set; } = 0.00m;

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "ACTIVA";

        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        public Cliente? Cliente { get; set; }
        public ICollection<Movimiento> Movimientos { get; set; }
        public ICollection<Transferencia> TransferenciasOrigen { get; set; }
        public ICollection<Transferencia> TransferenciasDestino { get; set; }
    }
}
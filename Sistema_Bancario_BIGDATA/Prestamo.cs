using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BancoBigData.Models
{
    [Table("Prestamos")]
    public class Prestamo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPrestamo { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal TasaInteres { get; set; }

        public int PlazoMeses { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CuotaMensual { get; set; }

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "ACTIVO";

        public DateTime FechaPrestamo { get; set; } = DateTime.Now;

        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        public Cliente? Cliente { get; set; }
    }
}
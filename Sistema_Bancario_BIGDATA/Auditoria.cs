using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoBigData.Models
{
    [Table("Auditoria")]
    public class Auditoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdAuditoria { get; set; }

        [Required]
        [MaxLength(100)]
        public string? UsuarioSistema { get; set; }

        [Required]
        [MaxLength(100)]
        public string? TablaAfectada { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Operacion { get; set; }

        public DateTime? Fecha { get; set; } = DateTime.Now;

        public string? Registro { get; set; }
    }
}
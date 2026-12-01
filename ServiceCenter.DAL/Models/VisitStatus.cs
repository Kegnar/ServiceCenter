using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("visit_statuses")]
    public class VisitStatus
    {
        [Key]
        [Column("id")]
        public short Id { get; set; }

        [Column("name")]
        [MaxLength(32)]
        [Required]
        public string Name { get; set; } = null!;
    }
}

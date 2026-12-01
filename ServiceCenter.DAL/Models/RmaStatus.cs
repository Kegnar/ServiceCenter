using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.DAL.Models
{
    [Table("rma_statuses")]
    public class RmaStatus
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [MaxLength(32)]
        [Required]
        public string Name { get; set; } = null!;

    }
}

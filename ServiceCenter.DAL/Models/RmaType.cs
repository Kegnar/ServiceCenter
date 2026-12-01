using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenter.DAL.Models
{
    [Table("rma_types")]
    public class RmaType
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

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("media_categories")]
    public class MediaCategory
    {
        [Key]
        [Column("id")]
        public short Id { get; set; }

        [Column("name")]
        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = null!;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("device_types")]
    public class DeviceType
    {
        [Key]
        [Column("type_id")]
        public int TypeId { get; set; }

        [Column("name")]
        [MaxLength(64)]
        [Required]
        public string Name { get; set; } = null!;

    }
}
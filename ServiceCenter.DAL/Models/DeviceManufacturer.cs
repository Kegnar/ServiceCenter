using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("device_manufacturers")]
    public class DeviceManufacturer
    {
        [Key]
        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }

        [Column("name")]
        [MaxLength(64)]
        [Required]
        public string Name { get; set; } = null!;

    }
}

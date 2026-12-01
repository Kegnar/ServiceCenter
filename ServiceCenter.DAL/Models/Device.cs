using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("devices")]
    public class Device
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("serial_number")]
        [MaxLength(128)]
        public string? SerialNumber { get; set; }

        [Column("imei1")]
        [MaxLength(15)]
        public string? Imei1 { get; set; }

        [Column("date_sold")]
        public DateOnly? DateSold { get; set; }

        [Column("type_id")]
        public int? TypeId { get; set; }

        [Column("manufacturer_id")]
        public int? ManufacturerId { get; set; }

        [Column("device_model")]
        [Required]
        [MaxLength(128)]
        public string DeviceModel { get; set; } = string.Empty;

        //NaviProps

        [ForeignKey(nameof(TypeId))] public virtual DeviceType? DeviceType { get; set; }
        [ForeignKey(nameof(ManufacturerId))] public virtual DeviceManufacturer? DeviceManufacturer { get; set; }

    }
}

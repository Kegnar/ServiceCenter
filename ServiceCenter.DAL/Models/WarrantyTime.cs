using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("warranty_time")]
    public class WarrantyTime
    {
        // Составной ключ в dbcontext

        [Column("type_id")]
        public int TypeId { get; set; }

        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }

        [Column("warranty_month")]
        public short WarrantyMonthCount { get; set; }

        [Column("extended_warranty_month")]
        public short? ExtendedWarrantyMonthCount { get; set; }

        [Column("extended_warranty_parts")]
        [MaxLength(1024)]
        public string? ExtendedWarrantyParts { get; set; }

        //NaviProps

        [ForeignKey(nameof(TypeId))] 
        public virtual DeviceType DeviceType { get; set; } = null!;

        [ForeignKey(nameof(ManufacturerId))] 
        public virtual DeviceManufacturer DeviceManufacturer { get; set; } = null!;
    }
}

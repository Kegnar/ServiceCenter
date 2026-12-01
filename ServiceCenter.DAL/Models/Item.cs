using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCenter.DAL.Models
{
    [Table("items")]
    public class Item
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [MaxLength(256)]
        [Required]
        public string Name { get; set; } = null!;

        [Column("sku")] 
        [MaxLength(32)] 
        public string? Sku { get; set; }

        [Column("is_serialized")] 
        public bool IsSerialized { get; set; } = false;

        [Column("is_service")] 
        public bool IsService { get; set; } = false;

        [Column("price")]
        [Precision(19,2)]
        public decimal Price { get; set; } = 0.00m;

        [Column("warranty_time")] 
        public short WarrantyTime { get; set; } = 0;

        [Column("is_hidden")]
        public bool IsHidden { get; set; } = true;

        [Column("is_deleted")] 
        public bool IsDeleted { get; set; } = false;

        [Column("notice")] 
        [MaxLength(1024)]
        public string? Notice { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceCenter.DAL.Models
{
    [Table("serialized_items")]
    public class SerializedItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("item_id")] 
        public int ItemId { get; set; }

        [Column("serial_number")]
        [MaxLength(128)]
        [Required]
        public string SerialNumber { get; set; } = null!;

        [Column("status")] 
        public int StatusId { get; set; }

        [Column("supply_item_id")]
        public int? SupplyItemId { get; set; } //on delete set null

        [Column("rma_id")] 
        public int? RmaId { get; set; }

        //NaviProps
        [ForeignKey(nameof(ItemId))] public virtual Item Item { get; set; } = null!;
        [ForeignKey(nameof(StatusId))] public virtual ItemStatus ItemStatus { get; set; } = null!;





    }
}

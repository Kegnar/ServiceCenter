using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCenter.DAL.Models
{
    [Table("supply_order_items")]
    public class SupplyOrderItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("supply_order_id")] 
        public int? SupplyOrderId { get; set; } // on delete cascade

        [Column("item_id")] 
        public int ItemId { get; set; }
        
        [Column("quantity")]
        public int Quantity { get; set; } //check >0

        [Column("purchase_price")]
        [Precision(19,2)]
        public decimal PurchasePrice { get; set; }

        // NaviProps
        [ForeignKey(nameof(SupplyOrderId))] public virtual int SupplyOrder { get; set; } //TODO: поправить на SupplyOrder

    }
}

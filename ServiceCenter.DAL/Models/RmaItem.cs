using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCenter.DAL.Models
{
    [Table("rma_items")]
    public class RmaItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("rma_id")]
        [Required]
        public int RmaId { get; set; }

        [Column("item_id")]
        [Required]
        public int ItemId { get; set; }

        [Column("quantity_ordered")] 
        public short QuantityOrdered { get; set; } = 1; //check qty>0

        [Column("quantity_consumed")] 
        public short QuantityConsumed { get; set; } = 0;

        [Column("price_sold")]
        [Precision(19,2)]
        [Required]
        public decimal PriceSold { get; set; }

        [Column("purchase_price_fact")]
        [Precision(19,2)]
        
        public decimal? PurchasePriceFact { get; set; }

        [Column("added_by_employee_id")]
        public int AddedByEmployeeId { get; set; }
        [Column("serialized_item_id")] 
        public int? SerializedItemId { get; set; } //on delete set null

        //NaviProps
        [ForeignKey(nameof(RmaId))] public virtual Rma Rma { get; set; } = null!;
        [ForeignKey(nameof(ItemId))] public virtual Item Item { get; set; }= null!;
        [ForeignKey(nameof(AddedByEmployeeId))] public virtual Employee AddedByEmployee { get; set; }=null!;
        [ForeignKey(nameof(SerializedItemId))] public virtual SerializedItem? SerializedItem { get; set; }

    }
}

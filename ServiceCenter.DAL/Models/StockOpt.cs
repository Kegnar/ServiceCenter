using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCenter.DAL.Models;

[Table("stock_opt")]
public class StockOpt
{
    [Column("item_id")]
    [Key]
    public int ItemId { get; set; } // on delete cascade

    [Column("quantity")]
    public int Quantity { get; set; } //check >=0

    [Column("purchase_price")]
    [Precision(19, 2)]
    public decimal PurchasePrice { get; set; } = 0.00m;

    //NaviProps

    [ForeignKey(nameof(ItemId))] 
    public virtual Item Item { get; set; } = null!;
}
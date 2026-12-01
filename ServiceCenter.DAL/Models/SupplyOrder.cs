using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("supply_orders")]
    public class SupplyOrder
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("is_applied")]
        public bool IsApplied { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //NaviProps
        [ForeignKey(nameof(SupplierId))] public virtual Counterparty Supplier { get; set; } = null!;
        [ForeignKey(nameof(EmployeeId))] public virtual Employee Employee { get; set; } = null!;
    }
}

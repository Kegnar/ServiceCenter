using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ServiceCenter.DAL.Models
{
    [Table("general_ledger")]
    public class GeneralLedger
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("debit_account_id")]
        [MaxLength(16)]
        public string DebitAccountId { get; set; } = null!;

        [MaxLength(16)]
        [Column("credit_account_id")]
        public string CreditAccountId { get; set; } = null!;

        [Column("payment_point_id")]
        public int? PaymentPointId { get; set; }

        [Column("payment_method_id")]
        public int? PaymentMethodId { get; set; }

        [Column("amount")]
        [Precision(19, 2)]
        public decimal Amount { get; set; } //check >0

        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("counterparty_id")]
        public int? CounterpartyId { get; set; }

        [Column("rma_id")]
        public int? RmaId { get; set; } //on delete set null

        [Column("notice")]
        [MaxLength(1024)]
        public string? Notice { get; set; }

        [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //NaviProps

        [ForeignKey(nameof(DebitAccountId))] public virtual Account DebitAccount { get; set; } = null!;
        [ForeignKey(nameof(CreditAccountId))] public virtual Account CreditAccount { get; set; } = null!;
        [ForeignKey(nameof(PaymentPointId))] public virtual PaymentPoint? PaymentPoint { get; set; }
        [ForeignKey(nameof(PaymentMethodId))] public virtual PaymentMethod? PaymentMethod { get; set; }
        [ForeignKey(nameof(EmployeeId))] public virtual Employee Employee { get; set; }= null!;
        [ForeignKey(nameof(CounterpartyId))] public virtual Counterparty? Counterparty { get; set; }
        [ForeignKey(nameof(RmaId))] public virtual Rma? Rma { get; set; }
    }
}

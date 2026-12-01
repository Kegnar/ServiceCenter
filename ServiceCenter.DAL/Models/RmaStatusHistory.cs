using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("rma_status_history")]
    public class RmaStatusHistory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("rma_id")]
        public int RmaId { get; set; } // on delete cascade

        [Column("status_id")] 
        public int? StatusId { get; set; } // on delete set null

        [Column("changed_at")]
        public DateTime ChangedAt { get; set; }= DateTime.UtcNow;

        [Column("changed_by_employee_id")]
        public int ChangedByEmployeeId { get; set; }

        [Column("comment")] 
        public string? Comment { get; set; }

        //NaviProps

        [ForeignKey(nameof(RmaId))] 
        public virtual Rma Rma { get; set; } = null!;
        
        [ForeignKey(nameof(StatusId))] 
        public virtual RmaStatus? RmaStatus { get; set; }

        [ForeignKey(nameof(ChangedByEmployeeId))]
        public virtual Employee Employee { get; set; } = null!;

    }
}

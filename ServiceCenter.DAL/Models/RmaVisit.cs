using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models;
[Table("rma_visits")]
public class RmaVisit
{
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("rma_id")]
        public int RmaId { get; set; }
        
        [Column("employee_id")]
        public int EmployeeId { get; set; }
        
        [Column("scheduled_at")] 
        public DateTime ScheduledAt { get; set; }
        
        [Column("actual_arrival_at")] 
        public DateTime? ActualArrivalAt { get; set; }
        
        [Column("visit_address")]
        [MaxLength(512)]
        [Required] 
        public string VisitAddress { get; set; } = null!;
        
        [Column("report")] 
        [MaxLength(1024)]
        public string? Report { get; set; }
        
        [Column("status")] 
        public short StatusId { get; set; }


    //NaviProps

    [ForeignKey(nameof(RmaId))] public virtual Rma Rma { get; set; } = null!;
    [ForeignKey(nameof(EmployeeId))] public virtual Employee Employee { get; set; } = null!;
    [ForeignKey(nameof(StatusId))] public virtual VisitStatus VisitStatus { get; set; } = null!;

}
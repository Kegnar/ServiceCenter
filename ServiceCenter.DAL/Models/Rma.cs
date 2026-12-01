using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
 
    [Table("rma")]
    public class Rma
    {
        [Key] 
        [Column("id")] 
        public int Id { get; set; }

        [Column("device_id")] 
        public int? DeviceId { get; set; } 

        [Column("counterparty_id")] 
        public int CounterpartyId { get; set; }

        [Column("brought_by_person_id")] 
        public int? BroughtByPersonId { get; set; }

        [Column("accepted_by_employee_id")] 
        public int AcceptedByEmployeeId { get; set; }

        [Column("master_employee_id")] 
        public int? MasterEmployeeId { get; set; }

        [Column("rma_type_id")] 
        public int? RmaTypeId { get; set; }

        [Column("warranty_state")] 
        public bool WarrantyState { get; set; } = false;

        [Column("is_field_service")] 
        public bool IsFieldService { get; set; } = false;

        [Column("external_rma_id")]
        [MaxLength(64)]
        public string? ExternalRmaId { get; set; }

        [Column("defect_description")]
        [MaxLength(1024)]
        [Required]
        public string DefectDescription { get; set; } = null!;

        [Column("accessories")]
        [MaxLength(252)]
        public string? Accessories { get; set; }

        [Column("notice")] 
        [MaxLength(1024)] 
        public string? Notice { get; set; }

        [Column("status_id")] 
        public int? StatusId { get; set; }

        [Column("created_at")] 
        [Required] 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("closed_at")] 
        public DateTime? ClosedAt { get; set; }

        //NaviProps

        [ForeignKey(nameof(DeviceId))] 
        public virtual Device? Device { get; set; }

        [ForeignKey(nameof(CounterpartyId))] 
        public virtual Counterparty Counterparty { get; set; } = null!;

        [ForeignKey(nameof(BroughtByPersonId))]
        public virtual Person? Person { get; set; }

        [ForeignKey(nameof(AcceptedByEmployeeId))] //DeleteBehavior.Restrict
        public virtual Employee AcceptedByEmployee { get; set; } = null!;

        [ForeignKey(nameof(MasterEmployeeId))] //DeleteBehavior.Restrict
        public virtual Employee? MasterEmployee { get; set; }

        [ForeignKey(nameof(RmaTypeId))] 
        public virtual RmaType? RmaType { get; set; }

        [ForeignKey(nameof(StatusId))] 
        public virtual RmaStatus? RmaStatus { get; set; }
    }
}
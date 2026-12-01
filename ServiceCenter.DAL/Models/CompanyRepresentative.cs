using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("company_representatives")]
    public class CompanyRepresentative
    {

        //Составной первичный ключ описать в dbcontext
       
        [Column("company_id")]
        public int CompanyId { get; set; }

        [Column("person_id")]
        public int PersonId { get; set; }

        [Column("role")]
        [MaxLength(64)]
        public string? Role { get; set; }

        [Column("is_main_contact")] 
        public bool IsMainContact { get; set; } = false;

        [Column("is_active")] public bool IsActive { get; set; } = true;

        //NaviProps

        [ForeignKey(nameof(CompanyId))] 
        public virtual Company Company { get; set; } = null!;
        
        [ForeignKey(nameof(PersonId))] 
        public virtual Person Person { get; set; }= null!;
    }
}

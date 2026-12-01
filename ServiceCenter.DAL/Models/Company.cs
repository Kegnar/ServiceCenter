using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("companies")]
    public class Company
    {
        [Key]
        [Column("counterparty_id")]
        public int CounterpartyId { get; set; }

        [Column("small_name")]
        [MaxLength(64)]
        [Required]
        public string SmallName { get; set; } = null!;

        [Column("legal_name")]
        [MaxLength(1024)]
        [Required]
        public string LegalName { get; set; } = null!;

        [Column("legal_address")]
        [MaxLength(512)]
        [Required]
        public string LegalAddress { get; set; } = null!;

        [Column("address")]
        [MaxLength(512)]
        public string? Address { get; set; }

        [Column("phone")]
        [MaxLength(32)]
        [Required]
        public string Phone { get; set; }= null!;

        [Column("email")]
        [MaxLength(128)]
        [Required]
        public string Email { get; set; }=null!;

        [Column("tax_number")]
        [MaxLength(12)]
        [Required]
        public string TaxNumber { get; set; } = null!;

        [Column("ogrn_number")]
        [MaxLength(15)]
        [Required]
        public string OgrnNumber { get; set; } = null!;

        [Column("kpp_number")]
        [MaxLength(9)]
        public string? KppNumber { get; set; }

        [Column("chairman_id")] 
        public int? ChairmanId { get; set; }

        //NaviProps
        public virtual Counterparty Counterparty { get; set; } = null!;
        public virtual Person? Chairman { get; set; }


    }
}

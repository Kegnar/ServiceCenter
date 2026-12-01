using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("persons")]
    public class Person
    {
        [Key]
        [Column("counterparty_id")]

        public int CounterpartyId { get; set; }

        [Column("first_name")]
        [MaxLength(64)]
        [Required]
        public string FirstName { get; set; } = null!;

        [Column("middle_name")]
        [MaxLength(64)]
        public string? MiddleName { get; set; }

        [Column("last_name")]
        [MaxLength(128)]
        [Required]
        public string LastName { get; set; } = null!;

        [Column("address")]
        [MaxLength(512)]
        [Required]
        public string? Address { get; set; }

        [Column("phone")]
        [MaxLength(32)]
        [Required]
        public string Phone { get; set; } = null!;

        [Column("email")]
        [MaxLength(128)]
        public string? Email { get; set; }

        [Column("notice")]
        [MaxLength(1024)]
        public string? Notice { get; set; }



        //NaviProps

        public virtual Counterparty Counterparty { get; set; } = null!;

    }
}

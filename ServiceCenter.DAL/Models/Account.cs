using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("accounts")]
    public class Account
    {
        [Key] [Column("id")] 
        [MaxLength(16)] 
        public string Id { get; set; } = null!;

        [Column("name")]
        [Required]
        [MaxLength(128)]
        public string Name { get; set; } = null!;

        [Column("parent_id")]
        [MaxLength(16)]
        public string? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual Account? ParentAccount { get; set; }

        public virtual ICollection<Account> SubAccounts { get; set; } = new List<Account>();
    }
}

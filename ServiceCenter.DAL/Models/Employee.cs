using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("employees")]
    public class Employee
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("position_id")] 
        public short PositionId { get; set; }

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

        [Column("phone")]
        [MaxLength(32)]
        [Required]
        public string Phone { get; set; }= null!;

        [Column("email")]
        [MaxLength(128)]
        [Required]
        public string Email { get; set; }= null!;

        [Column("login")]
        [MaxLength(32)]
        [Required]
        public string Login { get; set; } = null!;

        [Column("password_hash")]
        [MaxLength(255)]
        [Required]
        public string PasswordHash { get; set; } = null!;

        [Column("notice")]
        [MaxLength(1024)]
        public string? Notice { get; set; }

        [Column("is_active")] public bool IsActive { get; set; } = true;

        //NaviProps

        [ForeignKey(nameof(PositionId))] public virtual Position Position { get; set; } = null!;
    }
}

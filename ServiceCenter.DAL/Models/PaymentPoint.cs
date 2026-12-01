using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models;

[Table("payment_points")]
public class PaymentPoint
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [MaxLength(128)]
    [Required]
    public string Name { get; set; } = null!;


    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}
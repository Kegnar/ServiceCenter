using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models;

[Table("payment_methods")]
public class PaymentMethod
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")] [MaxLength(64)]
    [Required]
    public string Name { get; set; } = null!;
}
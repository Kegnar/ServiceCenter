using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models;

[Table("counterparties")]
public class Counterparty
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("is_company")]
    public bool IsCompany { get; set; } = false;

    [Column("notice")]
    [MaxLength(1024)]
    public string? Notice { get; set; }


    [Column("is_deleted")]
    public bool IsDeleted { get; set; } = false;

    // NaviProps

    public virtual Person? Person { get; set; }
    public virtual Company? Company { get; set; }
}


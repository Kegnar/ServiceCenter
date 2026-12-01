using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.DAL.Models
{
    [Table("positions")]
    public class Position
    {
        [Key]
        [Column("id")]
        public short Id { get; set; }

        [Column("name")]
        [MaxLength(64)]
        public string Name { get; set; } = null!;
    }
}
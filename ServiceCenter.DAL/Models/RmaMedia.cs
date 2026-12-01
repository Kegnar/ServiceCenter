using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace ServiceCenter.DAL.Models
{
    [Table("rma_media")]
    public class RmaMedia
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("rma_id")] 
        public int RmaId { get; set; }
        [Column("added_by_employee_id")] 
        public int AddedByEmployeeId { get; set; }

        [Column("media_category_id")]
        public short MediaCategoryId { get; set; }

        [Column("file_path")]
        [Required]
        [MaxLength(512)]
        public string Filepath { get; set; } = null!;

        [Column("file_type")]
        [MaxLength(32)]
        [Required]
        public string FileType { get; set; }=null!;

        [Column("file_size_bytes")] 
        public long FileSizeBytes { get; set; }

        [Column("comment")]
        [MaxLength(1024)]
        public string? Comment { get; set; }

        [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //NaviProps
        [ForeignKey(nameof(RmaId))] 
        public virtual Rma Rma { get; set; } = null!;

        [ForeignKey(nameof(AddedByEmployeeId))]
        public virtual Employee AddedByEmployee { get; set; } = null!;

        [ForeignKey(nameof(MediaCategoryId))] public virtual MediaCategory MediaCategory{ get; set; }=null!;



    }

    
}

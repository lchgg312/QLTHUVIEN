namespace QLTVIEN.LegacyModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("THELOAI")]
    public partial class THELOAI
    {
        public THELOAI()
        {
            SACHes = new HashSet<SACH>();
        }

        [Key]
        [StringLength(10)]
        public string MaTheLoai { get; set; }

        [StringLength(100)]
        public string TenTheLoai { get; set; }

        public virtual ICollection<SACH> SACHes { get; set; }
    }
}

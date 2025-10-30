namespace QLTVIEN.LegacyModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SACH")]
    public partial class SACH
    {
        [Key]
        [StringLength(10)]
        public string MaSach { get; set; }

        [StringLength(100)]
        public string TenSach { get; set; }

        [StringLength(100)]
        public string TacGia { get; set; }

        [StringLength(10)]
        public string MaTheLoai { get; set; }

        public virtual THELOAI THELOAI { get; set; }
    }
}

using QLTVIEN.LegacyModels;
using System.Data.Entity;

namespace QLTVIEN.Models
{
    public class LibraryContextDB : DbContext
    {
        // Use connection string name "QLThuVienConn" in App.config
        public LibraryContextDB()
            : base("name=QLThuVienConn")
        {
            // Do not let EF try to create/modify the database automatically
            Database.SetInitializer<LibraryContextDB>(null);
        }

        public virtual DbSet<SACH> SACHes { get; set; }
        public virtual DbSet<THELOAI> THELOAIs { get; set; }
        public virtual DbSet<sysdiagram> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // The POCO attributes on your models should be sufficient.
            base.OnModelCreating(modelBuilder);
        }
    }
}
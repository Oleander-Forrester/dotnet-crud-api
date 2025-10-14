using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api.Models.Entities
{
    public class Produk
    {
        public int Id { get; set; }
        [Required] public string Nama { get; set; }

        [Required]
        public decimal Harga { get; set; }
        
        [Required]
        public int Stock { get; set; } 
        
        public ICollection<TransactionItem> TransactionItem { get; set; }

        // Foreign Key
        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }
        public DateTime TanggalDibuat { get; set; }
    }
}
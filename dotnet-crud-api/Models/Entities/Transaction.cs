using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_crud_api.Models.Entities
{
    public class Transaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public DateTime TransactionDate { get; set; }
    
        [Required]
        public string CustomerName { get; set; }
    
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }
    
        [Required]
        public string Status { get; set; } = "PENDING";
    
        public ICollection<TransactionItem> Items { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
namespace dotnet_crud_api.Models.DTOs;

public class TransactionRequestDto
{
    [Required]
    public string CustomerName { get; set; }
    // Asumsi tanggal diisi dari client, tapi bisa juga diisi otomatis di server
    public DateTime? TransactionDate { get; set; } 
    [Required]
    public List<TransactionItemRequestDto> Items { get; set; }
}
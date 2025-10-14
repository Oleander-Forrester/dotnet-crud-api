using System.ComponentModel.DataAnnotations;
namespace dotnet_crud_api.Models.DTOs;

public class TransactionItemRequestDto
{
    [Required]
    public int ProductId { get; set; }
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity harus lebih dari 0")]
    public int Quantity { get; set; }
}
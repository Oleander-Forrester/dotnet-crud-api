using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dotnet_crud_api.Data;
using dotnet_crud_api.Models.DTOs;
using dotnet_crud_api.Models.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace dotnet_crud_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly AplikasiDbContext _context;
        
        public TransactionController(AplikasiDbContext context) 
        {
            _context = context;
        }
        // GET: api/<TransactionController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Items)
                .ToListAsync();
        
            return Ok(transactions);
        }

        // GET api/<TransactionController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Items)
                .ThenInclude(ti => ti.Product)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }

        // POST api/<TransactionController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TransactionRequestDto request)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var newTransaction = new Transaction
                {
                    CustomerName = request.CustomerName,
                    TransactionDate = request.TransactionDate ?? DateTime.UtcNow, 
                    Status = "PENDING",
                    Items = new List<TransactionItem>()
                };

                decimal totalAmount = 0;

                foreach (var itemDto in request.Items)
                {
                    var product = await _context.Produk.FindAsync(itemDto.ProductId);

                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        return NotFound($"Product ID {itemDto.ProductId} tidak ditemukan.");
                    }

                    if (itemDto.Quantity > product.Stock)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest($"Stock {product.Nama} ({product.Stock}) tidak cukup untuk kuantitas {itemDto.Quantity}.");
                    }

                    decimal subTotal = product.Harga * itemDto.Quantity;
                    totalAmount += subTotal;

                    product.Stock -= itemDto.Quantity;
                    _context.Produk.Update(product);

                    newTransaction.Items.Add(new TransactionItem
                    {
                        ProductId = itemDto.ProductId,
                        Quantity = itemDto.Quantity,
                        SubTotal = subTotal
                    });
                }

                newTransaction.TotalAmount = totalAmount;

                _context.Transactions.Add(newTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return CreatedAtAction(nameof(Get), new { id = newTransaction.Id }, newTransaction);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Terjadi kesalahan saat memproses transaksi: {ex.Message}");
            }
        }

        // PUT api/<TransactionController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Transaction transactionUpdate)
        {
            if (id != transactionUpdate.Id) 
                return BadRequest("ID Transaksi tidak cocok.");

            var existingTransaction = await _context.Transactions
                .Include(t => t.Items)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (existingTransaction == null) 
                return NotFound();

            string oldStatus = existingTransaction.Status;

            existingTransaction.CustomerName = transactionUpdate.CustomerName;
            existingTransaction.Status = transactionUpdate.Status;

            if (oldStatus != "CANCELLED" && existingTransaction.Status == "CANCELLED")
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    foreach (var item in existingTransaction.Items)
                    {
                        var product = await _context.Produk.FindAsync(item.ProductId); 
                        if (product != null)
                        {
                            product.Stock += item.Quantity;
                            _context.Produk.Update(product); 
                        }
                    }
            
                    _context.Transactions.Update(existingTransaction);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Gagal membatalkan transaksi dan mengembalikan stok: {ex.Message}");
                }
            }
            else
            {
                _context.Transactions.Update(existingTransaction);
                await _context.SaveChangesAsync();
            }
    
            return NoContent();
        }

        // DELETE api/<TransactionController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transactionToDelete = await _context.Transactions
                .Include(t => t.Items)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transactionToDelete == null) 
                return NotFound();

            if (transactionToDelete.Status == "PAID")
            {
                return BadRequest("Transaksi PAID tidak dapat dihapus.");
            }

            // Mulai transaksi database untuk memastikan stok dikembalikan sebelum dihapus
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Kembalikan Stok Produk
                foreach (var item in transactionToDelete.Items)
                {
                    var product = await _context.Produk.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock += item.Quantity;
                        _context.Produk.Update(product);
                    }
                }

                // Hapus Transaksi (Detail dan Header)
                _context.TransactionItem.RemoveRange(transactionToDelete.Items);
                _context.Transactions.Remove(transactionToDelete);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Gagal menghapus transaksi dan mengembalikan stok: {ex.Message}");
            }
        }
    }
}

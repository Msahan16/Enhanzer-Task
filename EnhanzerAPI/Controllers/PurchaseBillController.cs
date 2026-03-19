using Microsoft.AspNetCore.Mvc;
using EnhanzerAPI.Data;
using EnhanzerAPI.Models;

namespace EnhanzerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseBillController : ControllerBase
    {
        private readonly EnhanzerDbContext _context;
        private readonly ILogger<PurchaseBillController> _logger;

        public PurchaseBillController(EnhanzerDbContext context, ILogger<PurchaseBillController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddPurchaseBillItem([FromBody] AddPurchaseBillRequest request)
        {
            try
            {
                // Calculate Total Cost: (Standard Cost × Quantity) – Discount%
                decimal discountAmount = (request.StandardCost * request.Quantity) * (request.Discount / 100);
                decimal totalCost = (request.StandardCost * request.Quantity) - discountAmount;

                // Calculate Total Selling: Standard Price × Quantity
                decimal totalSelling = request.StandardPrice * request.Quantity;

                var billItem = new PurchaseBillItem
                {
                    Item = request.Item,
                    Batch = request.Batch,
                    StandardCost = request.StandardCost,
                    StandardPrice = request.StandardPrice,
                    Quantity = request.Quantity,
                    Discount = request.Discount,
                    TotalCost = totalCost,
                    TotalSelling = totalSelling
                };

                _context.PurchaseBillItems.Add(billItem);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Item added successfully", id = billItem.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding purchase bill item: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("items")]
        public IActionResult GetPurchaseBillItems()
        {
            try
            {
                var items = _context.PurchaseBillItems.ToList();
                var totalItems = items.Count;
                var totalQuantity = items.Sum(x => x.Quantity);

                return Ok(new
                {
                    success = true,
                    items = items,
                    totalItems = totalItems,
                    totalQuantity = totalQuantity
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting purchase bill items: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("locations")]
        public IActionResult GetLocations()
        {
            try
            {
                var locations = _context.LocationDetails.ToList();
                return Ok(new { success = true, locations = locations });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting locations: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("reset")]
        public async Task<IActionResult> ResetBillItems()
        {
            try
            {
                _context.PurchaseBillItems.RemoveRange(_context.PurchaseBillItems);
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Bill items reset" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error resetting bill items: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    public class AddPurchaseBillRequest
    {
        public string Item { get; set; }
        public string Batch { get; set; }
        public decimal StandardCost { get; set; }
        public decimal StandardPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Discount { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace EshopApi.DTOs
{
    public class ProductDTO
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int? Size { get; set; }

        [StringLength(150)]
        public string? Varienty { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Price { get; set; }

        [StringLength(150)]
        public string? Status { get; set; }

        public List<OrderItemSummaryDTO>? OrderItems { get; set; }
    }

    public class OrderItemSummaryDTO
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int Quantity { get; set; }
    }
}
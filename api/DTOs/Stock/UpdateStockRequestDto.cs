using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.DTOs.Stock
{
    public class UpdateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol can't be longer than 10 characters")]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [MaxLength(50, ErrorMessage = "Company Name can't be longer than 50 characters")]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Purchase price must be a positive value")]
        public decimal Purchase { get; set; }

        [Required]
        [Range(0.001, 100)]
        public decimal LastDiv { get; set; }

        [Required]
        [MaxLength(15, ErrorMessage = "Industry can't be longer than 15 characters")]
        public string Industry { get; set; } = string.Empty;

        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "Market Cap must be a non-negative value")]
        public long MarcetCap { get; set; }
    }
}
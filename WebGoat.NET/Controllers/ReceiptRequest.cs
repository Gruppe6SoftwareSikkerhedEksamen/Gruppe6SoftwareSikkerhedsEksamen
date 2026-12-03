using System.ComponentModel.DataAnnotations;
using WebGoatCore.Validation;

namespace WebGoatCore.ViewModels
{
    public class ReceiptRequest
    {
        [Required(ErrorMessage = "An order ID is required.")]
        [ValidOrderId]
        public string? Id { get; set; }
    }
}
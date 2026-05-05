using System.ComponentModel.DataAnnotations.Schema;
using BooksSpring2026;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BooksSpr2026_sec02.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        public string CustomerName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }

        public string State {  get; set; }

        public string PostalCode { get; set; }

        public string Phone {  get; set; }

        public decimal OrderTotal { get; set; }

        [ValidateNever]
        public string OrderStatus { get; set; }
        [ValidateNever]
        public string PaymentStatus { get; set; }
        [ValidateNever]
        public DateOnly OrderDate { get; set; }

        public DateOnly ShippingDate { get; set; }
        public string? Carrier { get; set; }

        public string? TrackingNumber {  get; set; }
    }
}
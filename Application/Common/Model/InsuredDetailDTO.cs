using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplicationMVC.Models
{
    public class InsuredDetailDTO
    {
        public int Id { get; set; }

        [Required]
        public string PolicyNo { get; set; }

        [Required]
        public string InsuredName { get; set; }

        [Required]
        [RegularExpression(@"^[789]\d{9}$",
            ErrorMessage = "Mobile number must start with 7,8 or 9")]
        public string MobileNo { get; set; }

        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

       
        public string? Address { get; set; }

        [Required]
        public DateTime? DateOfLoss { get; set; }

       

        [Required]
        public string State { get; set; }

        [Required]
        public string City { get; set; }

        public List<SelectListItem> States { get; set; } = new();
        public List<SelectListItem> Cities { get; set; } = new();
    }
}
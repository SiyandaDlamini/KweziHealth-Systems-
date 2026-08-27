using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{
    /// Domain model representing Administrator credentials for ESOP authentication.
    public class SystemAdmin
    {
        /// Administrator Username.
        [Required(ErrorMessage = "Username is required.")]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        /// Administrator Password.
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;
    }
}

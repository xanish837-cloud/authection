using System.ComponentModel.DataAnnotations;

namespace capitalshopsMVC.Entity
{
    public class RegisterEntity
    {
        [Required]
        public string UserName { get; set; }
        [Required,DataType(DataType.EmailAddress)]

        public string Email { get; set; }
        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string FullName { get; set; }
    }
}

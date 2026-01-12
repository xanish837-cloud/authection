using Microsoft.AspNetCore.Identity;

namespace capitalshopsMVC.Models
{
    public class User:IdentityUser
    {
        public bool status { get; set; }
        public string FullName { get; set; }
    }
}

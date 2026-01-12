using capitalshopsMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_SHOP.Models;

namespace MVC_SHOP.Data
{
    public class ShopDbContext : IdentityDbContext<User>
    {
        public ShopDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Card> Card { get; set; }
    }
}

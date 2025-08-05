using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Products
    {
        public Products()
        {
            CartItem = new HashSet<CartItem>();
            WishListItem = new HashSet<WishListItem>();
        }

        public int ProductsId { get; set; }
        public string Title { get; set; }
        public string ProvidedCompany { get; set; }
        public int? CategoryId { get; set; }
        public double? Price { get; set; }
        public string Description { get; set; }
        public DateTime? AddingDate { get; set; }
        public int? Quantity { get; set; }
        public string Image { get; set; }

        public virtual Category Category { get; set; }
        public virtual ICollection<CartItem> CartItem { get; set; }
        public virtual ICollection<WishListItem> WishListItem { get; set; }
    }
}

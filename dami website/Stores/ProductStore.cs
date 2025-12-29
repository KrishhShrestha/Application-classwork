using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dami_website.Models;

namespace dami_website.Stores
{
    public static class ProductStore
    {
        public static List<ProductItem> Products { get; } = new();

    }
}

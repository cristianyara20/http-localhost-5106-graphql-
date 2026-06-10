using System.Collections.Generic;

namespace AdventureGraphQL.Api.Data.Entities
{
    /// <summary>Production.ProductSubcategory</summary>
    public class ProductSubcategory
    {
        public int ProductSubcategoryID { get; set; }
        public int ProductCategoryID { get; set; }
        public string Name { get; set; } = null!;
        public Guid rowguid { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegación
        public ProductCategory ProductCategory { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}

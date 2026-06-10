using System.Collections.Generic;

namespace AdventureGraphQL.Api.Data.Entities
{
    /// <summary>Production.ProductCategory</summary>
    public class ProductCategory
    {
        public int ProductCategoryID { get; set; }
        public string Name { get; set; } = null!;
        public Guid rowguid { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegación: una categoría tiene muchas subcategorías
        public ICollection<ProductSubcategory> ProductSubcategories { get; set; } = new List<ProductSubcategory>();
    }
}

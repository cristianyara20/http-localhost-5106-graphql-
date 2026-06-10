using System.Collections.Generic;

namespace AdventureGraphQL.Api.Data.Entities
{
    /// <summary>Sales.Customer</summary>
    public class Customer
    {
        public int CustomerID { get; set; }
        public int? PersonID { get; set; }
        public int? StoreID { get; set; }
        public int? TerritoryID { get; set; }
        public string AccountNumber { get; set; } = null!;
        public Guid rowguid { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navegación: un cliente tiene muchas órdenes
        public ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();
    }
}

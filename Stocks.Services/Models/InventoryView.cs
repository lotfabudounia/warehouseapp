using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Models
{
    public class InventoryView
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long ItemId { get; set; }
        public long Quantity { get; set; }
        public long Price { get; set; }
        public System.DateTime CreationDate { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public int MovementId { get; set; }
        public string BarCode { get; set; }
        public string CompanyBarCode { get; set; }
        public string Note { get; set; }
        public long SuppliedQuantity { get; set; }
        public Nullable<long> InventoryName { get; set; }
        public string ItemsId { get; set; }
        public string MovmentId { get; set; }
        public long Qty { get; set; }
        public Nullable<int> InventoryTypeId { get; set; }
        public string AttributeNames { get; set; }
        public string MensurationMovementName { get; set; }
        public string MensurationRequestName { get; set; }
        public long QuantityforMovementUnit { get; set; }
        public long TotalQuantityMovementUnit { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class WareHouse
    { 
        public int WarehouseId { get; set; } 
        public string Name { get; set; }
        public int TypeId { get; set; }
        public int BranchId { get; set; }
        public int CityId { get; set; }
        public Boolean IsOwned { get; set; }
        public string SubEntityName { get; set; }
         
        public int Id { get; set; }
        public string Value { get; set; }
    }
}

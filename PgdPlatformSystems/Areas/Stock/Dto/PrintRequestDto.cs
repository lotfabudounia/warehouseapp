using System;
using System.Collections.Generic;

namespace PgdPlatformSystems.Areas.Stock.Dto
{
    public class PrintRequestDto
    {

        public int? requestNumber { get; set; }
        public DateTime? requestDate { get; set; }
        public string? warehouseName { get; set; }
        public string? requestedPart { get; set; }
        public string? requestedJustification { get; set; }
        public string? managerName { get; set; }
        public string? managerGrade { get; set; }
        public List<PrintRequestItemDto> requestItems { get; set; } = new List<PrintRequestItemDto>();

    }

    public class PrintRequestItemDto
    {
        public string ? itemName { get; set; }
        public string ? itemUnit { get; set; }
        public decimal ? requestedQuantity { get; set; }
        public decimal ? balance { get; set; }
        public decimal ? acceptedQuantity { get; set; }
        public decimal ? previouslySpent { get; set; }
        public string ? recipIdentidentityNumber { get; set; }
        public string ? recipientName { get; set; }
    }
}

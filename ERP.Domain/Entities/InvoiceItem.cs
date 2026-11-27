using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class InvoiceItem
{
    public int IdInvoice { get; set; }
    public int LineNumber { get; set; }
    public int IdProduct { get; set; }
    public int IdTax { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public   Invoice Invoice { get; set; } = null!;
    public   Product Product { get; set; } = null!;
    public   Tax Tax { get; set; } = null!;
}

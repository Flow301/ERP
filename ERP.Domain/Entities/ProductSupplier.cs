using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class ProductSupplier
{
    public int IdProduct { get; set; }
    public int IdSupplier { get; set; }

    public   Product Product { get; set; } = null!;
    public   Supplier Supplier { get; set; } = null!;
}


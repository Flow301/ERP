using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class Warehouse
{
    public int IdWarehouse { get; set; }
    public string WarehouseName { get; set; } = null!;
    public string? Address { get; set; }
    public   ICollection<Product> Products { get; set; } = new List<Product>();
}


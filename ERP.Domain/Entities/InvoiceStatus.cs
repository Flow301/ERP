using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class InvoiceStatus
{
    public int IdInvoiceStatus { get; set; }
    public string InvoiceStatusDescription { get; set; } = null!;
    public   ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}


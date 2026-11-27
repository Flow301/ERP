using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class PaymentType
{
    public int IdPaymentType { get; set; }
    public string PaymentTypeDescription { get; set; } = null!;
    public   ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}


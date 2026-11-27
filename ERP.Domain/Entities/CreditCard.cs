using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class CreditCard
{
    public int IdCreditCard { get; set; }
    public string CreditCardName { get; set; } = null!;
    public  ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}


using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;

public class Customer
{
    public string IdCustomer { get; set; } = null!;
    public int IdProvince { get; set; }
    public string FirstName { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string? LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Address { get; set; } = null!;

    public   Province Province { get; set; } = null!;
    public   ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}


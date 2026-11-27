using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities;
 public class Role
{
    public int IdRole { get; set; }
    public string RoleName { get; set; } = null!;
    public   ICollection<User> Users { get; set; } = new List<User>();
}


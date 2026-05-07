using System;
using System.Collections.Generic;

namespace ReposAPI.MODEL;

public partial class Customer
{
    public int CustomerNumber { get; set; }

    public string CustomerName { get; set; } = null!;

    public string ContactLastName { get; set; } = null!;

    public string ContactFirstName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int? SalesRepEmployeeNumber { get; set; }

    public decimal? CreditLimit { get; set; }

    public int? AddressId { get; set; }

    public virtual CustomerAddress? Address { get; set; }

    public virtual CustomerAddress? CustomerAddress { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Employee? SalesRepEmployeeNumberNavigation { get; set; }
}

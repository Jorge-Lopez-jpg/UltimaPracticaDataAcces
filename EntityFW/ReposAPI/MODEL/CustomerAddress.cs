using System;
using System.Collections.Generic;

namespace ReposAPI.MODEL;

public partial class CustomerAddress
{
    public int AddressId { get; set; }

    public int CustomerNumber { get; set; }

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string Country { get; set; } = null!;

    public virtual Customer CustomerNumberNavigation { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}

using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Subscription
{
    public int IdSubscription { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public decimal? Price { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual User? User { get; set; }
}

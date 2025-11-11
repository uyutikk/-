using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Publisher
{
    public int IdPublisher { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}

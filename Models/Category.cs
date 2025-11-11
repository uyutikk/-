using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Category
{
    public int IdCategory { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}

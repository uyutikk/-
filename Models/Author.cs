using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Author
{
    public int IdAuthor { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? MiddleName { get; set; }

    public int? BirthYear { get; set; }

    public int? DeathYear { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}

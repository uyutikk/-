using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Favorite
{
    public int IdFavorites { get; set; }

    public int? UserId { get; set; }

    public int? BookId { get; set; }

    public DateOnly? DateAdded { get; set; }

    public virtual Book? Book { get; set; }

    public virtual User? User { get; set; }
}

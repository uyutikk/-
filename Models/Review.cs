using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Review
{
    public int IdReview { get; set; }

    public int? UserId { get; set; }

    public int? BookId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public virtual Book? Book { get; set; }

    public virtual User? User { get; set; }
}

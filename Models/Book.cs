using System;
using System.Collections.Generic;

namespace ElectronicLibraryAdmin.Models;

public partial class Book
{
    public int IdBook { get; set; }

    public string? Title { get; set; }

    public string? Annotation { get; set; }

    public decimal? Rating { get; set; }

    public DateOnly? WritingDate { get; set; }

    public int? NumberOfPages { get; set; }

    public int? AgeLimit { get; set; }

    public int? AuthorId { get; set; }

    public int? GenreId { get; set; }

    public int? CategoryId { get; set; }

    public int? PublisherId { get; set; }

    public virtual Author? Author { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual Genre? Genre { get; set; }

    public virtual Publisher? Publisher { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}

using System;
using System.Linq;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string ISBN, string Title, string[] _Authors,
        DateTime PublicationDate, decimal _Price)
    {
        this.ISBN = ISBN;
        this.Title = Title;
        this.Authors = _Authors;
        this.PublicationDate = PublicationDate;
        this.Price = _Price;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN} | Title: {Title} | Authors: {string.Join(", ", Authors)} | Date: {PublicationDate.ToShortDateString()} | Price: {Price}";
    }
}
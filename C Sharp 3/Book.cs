namespace C_Sharp_3;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Author { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }
    public Book(string iSBN, string title, string[] author, DateTime publicationDate, decimal price)
    {
        ISBN = iSBN;
        Title = title;
        Author = author;
        PublicationDate = publicationDate;
        Price = price;
    }
public override string ToString()
    {
        return $"{Title} by {string.Join(", ", Author)} - ISBN: {ISBN}, Published on: {PublicationDate.ToShortDateString()}, Price: ${Price:F2}";
    }

}

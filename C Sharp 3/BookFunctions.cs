namespace C_Sharp_3;
public delegate string GetBook(Book b);

public class BookFunctions
{
    public static string GetTitle(Book B)
    {
        return $"{B.Title}";    
    }
    public static string GetPrice(Book B) 
    {
      return $"${B.Price}";
    }

    public static string GetAuthor(Book B) 
    {
      return $"{string.Join(", ", B.Author)}";
    }

}

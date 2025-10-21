namespace C_Sharp_3;

public class LibraryEngine
{
    public static void ProcessBooks(List<Book> BList , GetBook gb)
    {
        foreach (Book b in  BList)
        {
            Console.WriteLine(gb(b));
        }
    }

}

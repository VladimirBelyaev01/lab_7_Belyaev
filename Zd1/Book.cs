public class Book
{
    public string Title;
    public string Author;
    public int Year;
    public bool IsAvailable;

    public Book()
    {
        Title = "Неизвестно";
        Author = "Неизвестен";
        Year = 0;
        IsAvailable = false;
    }

    public Book(string title, string author, int year, bool isAvailable)
    {
        Title = title;
        Author = author;
        Year = year;
        IsAvailable = isAvailable;
    }

    public void PrintInfo()
    {
        string otvet;
        if (IsAvailable)
        {
            otvet = "Да";
        }
        else
        {
            otvet = "Нет";
        }
            Console.WriteLine($"Название: {Title}, Автор: {Author}, Год: {Year}, Доступна: {otvet}");
    }
}

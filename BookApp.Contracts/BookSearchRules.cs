namespace BookApp.Contracts;

public static class BookSearchRules
{
    public const int MaxQueryLength = 100;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    public const int MaxPage = 1000;

    public const string QueryLengthMessage = "Search text can be at most 100 characters long";
}

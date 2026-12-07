namespace BookApp.Contracts;

public static class BookSearchQueryString
{
    public static string ToQueryString(this BookSearchRequest request)
    {
        var parameters = new List<string>();

        var query = request.Query?.Trim();
        if (!string.IsNullOrEmpty(query))
        {
            parameters.Add($"query={Uri.EscapeDataString(query)}");
        }

        if (request.SubjectId != null)
        {
            parameters.Add($"subjectId={request.SubjectId.Value}");
        }

        if (request.AvailableOnly)
        {
            parameters.Add("availableOnly=true");
        }

        parameters.Add($"sort={request.Sort}");
        parameters.Add($"page={request.Page}");
        parameters.Add($"pageSize={request.PageSize}");

        return string.Join("&", parameters);
    }
}

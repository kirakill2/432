namespace Exam5.Data;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    // Округлюємо вгору, бо остання сторінка може бути неповною
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

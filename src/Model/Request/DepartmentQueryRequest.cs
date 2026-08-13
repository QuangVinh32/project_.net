namespace Project3.Model.Request;

public class DepartmentQueryRequest
{
    public string? Search { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

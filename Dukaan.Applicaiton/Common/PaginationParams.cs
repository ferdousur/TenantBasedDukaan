namespace Dukaan.Application.Common;

public class PaginationParams
{
    public int PageNumber {get;set;} = 0; 
    private int _pageSize =10;

    public int PageSize
    {
        get => _pageSize; 
        set => _pageSize=(value > 100 || value <= 0) ? 10 : value;
    }
}
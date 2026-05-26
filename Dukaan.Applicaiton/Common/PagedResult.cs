namespace Dukaan.Application.Common;

public class PagedResult<T> 
{
    public ICollection<T> Items {get;set;}= [];
    //total Item Count
    public int TotalCount {get;set;}
    //per page how much item
    public int PageSize {get;set;}
    //which pagenumber user now
    public int PageNumber {get;set;}
    //what is the total page available
    public int TotalPages
    {
        get => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
    //is there any next page available 
    public bool HasNext
    {
        get=> PageNumber < TotalPages; 
    }
    //is theere any previous page available ? 
    public bool HasPrev
    {
        get=> PageNumber > 1; 
    }
}
namespace EShopApp.Common.GlobalResponse.Generics;

public class Pagination<T>
{

    public List<T> Data { get; set; }
    public int TotalDataCount { get; set; }
    public int Page { get; set; }
    public int Size { get; set; }
    public Pagination(List<T> data, int totalDataCount, int page, int size)
    {
        Data = data;
        TotalDataCount = totalDataCount;
        Page = page;
        Size = size;
    }

    public Pagination()
    {
        Data = new List<T>();
        TotalDataCount = 0;
    }


}

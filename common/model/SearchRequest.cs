namespace corr.integration.model.common;

public class SearchRequest
{
    public static int MAX_PAGE_SIZE = 100;
    public SearchRequest()
    {
        this.PageNumber = 1;
        this.PageSize = 10;
    }

    public List<SearchCriteria>? SearchCriterias { get; set; }
    public List<SortCriteria>? SortCriterias { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }
}

public enum CompanyType
{
    TYPE_PKG = 0,
    TYPE_CONS = 1
}

public class SearchCriteria
{
    private string? _column;
    public string? Column
    {
        get
        {
            return _column;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                this._column = null;
            }
            this._column = char.ToUpper(value[0]) + value.Substring(1);
        }
    }

    public string? Op { get; set; }
    public string? Value1 { get; set; }
    public string? Value2 { get; set; }
}

public class SortOrder
{
    public const string ASC = "asc";
    public const string DESC = "desc";
}

public class SortCriteria
{
    public SortCriteria()
    {
        this.Order = SortOrder.ASC;
    }
    private string? _column;
    public string? Column
    {
        get
        {
            return _column;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                this._column = null;
            }
            this._column = char.ToUpper(value[0]) + value.Substring(1);
        }
    }
    public string Order { get; set; } //asc or desc
}

public static class SearchOperations
{
    public const string EQUAL = "eq";
    public const string NOT_EQUAL = "ne";
    public const string GREATER_THAN = "gt";
    public const string LESS_THAN = "lt";
    public const string GREATER_THAN_EQUAL = "ge";
    public const string LESS_THAN_EQUAL = "le";
    public const string CONTAINS = "cn";
    public const string NOT_CONTAINS = "nc";
    public const string STARTS_WITH = "sw";
    public const string NOT_STARTS_WITH = "ns";
    public const string ENDS_WITH = "ew";
    public const string NOT_ENDS_WITH = "new";
    public const string BETWEEN = "bw";
    public const string NOT_BETWEEN = "nb";
}
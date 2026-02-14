namespace Search.API
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
    }

    public class SearchDto
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public object Value { get; set; }
        public object Value2 { get; set; } // for between
        public string Logic { get; set; } // AND / OR
        public List<SearchDto> Filters { get; set; } = new List<SearchDto>();
    }


    public class SearchRequest
    {
        public int Page { get; set; } = 1;            // Current page number
        public int PageSize { get; set; } = 10;       // Number of items per page
        public string SortBy { get; set; } = "Id";    // Property name to sort
        public string SortDirection { get; set; } = "asc";  // "asc" or "desc"
        public List<SearchDto> Filters { get; set; } = new List<SearchDto>(); // List of dynamic filters
    }


}



using DynamicSearchEngine;
using Microsoft.AspNetCore.Mvc;

namespace Search.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private static List<Employee> _employees = new List<Employee>
    {
        new Employee { Id=1, Name="Rahul", Department="IT", Age=28, Salary=40000 },
        new Employee { Id=2, Name="Amit", Department="HR", Age=35, Salary=60000 },
        new Employee { Id=3, Name="Rohit", Department="Finance", Age=30, Salary=50000 },
        new Employee { Id=4, Name="Ankit", Department="IT", Age=25, Salary=30000 },
        new Employee { Id=5, Name="Arjun", Department="Engineering", Age=32, Salary=70000 },
        new Employee { Id=6, Name="Ramesh", Department="IT", Age=40, Salary=80000 },
    };

        [HttpPost("search")]
        public IActionResult Search([FromBody] SearchRequest request)
        {
            var query = _employees.AsQueryable();

            // Build dynamic filter
            if (request.Filters?.Any() == true)
            {
                var searchFilter = request.Filters.Select(f => new FilterDto
                {
                    Field = f.Field,     
                    Operator = f.Operator,
                    Value = f.Value.ToString().ToUpper(),
                    Value2 = f.Value2.ToString().ToUpper(),
                    Logic = f.Logic,
                }).ToList();

                var predicate = DynamicFilterBuilder.BuildFilter<Employee>(searchFilter);
                query = query.Where(predicate);

            }


            // Sorting
            if (!string.IsNullOrEmpty(request.SortBy))
            {
                query = QueryHelpers.ApplySorting(query, request.SortBy, request.SortDirection);
            }

            // Pagination
            var page = request.Page <= 0 ? 1 : request.Page;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

           
            var items=query.GetPaged(page, pageSize);

            return Ok(new
            {
                page,
                pageSize,
                items.TotalCount,
                items.TotalPages,
                items.Items
            });
        }
    }
//{
//  "page": 1,
//  "pageSize": 10,
//  "sortBy": "salary",
//  "sortDirection": "desc",
//  "filters": [
//    {
//      "logic": "OR",  
//"field": "Name",
//          "operator": "startsWith",
//          "value": "R",
         
//"value2":"",
//      "filters": [


//      ]
//}
//  ]
//}

}

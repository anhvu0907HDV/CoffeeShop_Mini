
namespace CoffeeShop.Application.DTOs
{
    public abstract class FilterBaseDto
    {
        public string? Keyword { get; set; }
        public string? KeywordField { get; set; } = "Name";

        public string? SortBy { get; set; } = "CreatedAt";
        public bool Desc { get; set; } = true;

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}

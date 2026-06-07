using SampleRepo.Models;

namespace SampleRepo.Mappers;

public class ProductMapper
{
    // `p.Category` có thể null nếu Product được load mà không Include Category.
    // Sẽ throw NullReferenceException tại runtime.
    public string GetCategoryName(Product p) => p.Category.Name;

    public string GetCategoryNameSafe(Product p) => p.Category?.Name ?? "(unknown)";
}

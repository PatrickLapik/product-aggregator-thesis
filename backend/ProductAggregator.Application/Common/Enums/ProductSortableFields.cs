using System.ComponentModel.DataAnnotations;

namespace ProductAggregator.Application.Common.Enums;

public enum ProductSortableFields
{
    [Display(Name = "Price")]
    Price = 0,

    [Display(Name = "UnitPrice")]
    UnitPrice = 1,

    [Display(Name = "Title")]
    Title = 2,

    [Display(Name = "Importance")]
    Importance = 3,
}

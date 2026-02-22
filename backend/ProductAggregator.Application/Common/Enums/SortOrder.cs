using System.ComponentModel.DataAnnotations;

namespace ProductAggregator.Application.Common.Enums;

public enum SortOrder
{
    [Display(Name = "Asc")]
    Asc = 0,

    [Display(Name = "Desc")]
    Desc = 1,
}

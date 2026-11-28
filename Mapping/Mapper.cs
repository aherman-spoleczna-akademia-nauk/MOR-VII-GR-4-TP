using Mappery_Relacyjno_Obiektowe.Database.Entities;
using Mappery_Relacyjno_Obiektowe.DTOS;

namespace Mappery_Relacyjno_Obiektowe.Mapping;

public static class Mapper
{
    public static BrandDto MapBrand(this Brand brand)
    {
        return new BrandDto
        {
            BrandId = brand.Id,
            BrandName = brand.BrandName,
            IsActive = brand.IsActive
        };
    }
}

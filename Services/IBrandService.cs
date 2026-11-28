using Mappery_Relacyjno_Obiektowe.Commands;
using Mappery_Relacyjno_Obiektowe.DTOS;

namespace Mappery_Relacyjno_Obiektowe.Services;

public interface IBrandService
{
    Task<ApiResult> AddNewBrand(AddNewBrandCommand command);
    Task<IEnumerable<BrandDto>> GetAllBrands();
    Task<ApiResult> ChangeBrandVisibility(ChangeBrandVisibilityCommand command);
}

using Mappery_Relacyjno_Obiektowe.Commands;
using Mappery_Relacyjno_Obiektowe.Database;
using Mappery_Relacyjno_Obiektowe.Database.Entities;
using Mappery_Relacyjno_Obiektowe.DTOS;
using Mappery_Relacyjno_Obiektowe.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Mappery_Relacyjno_Obiektowe.Services;

public class BrandService : IBrandService
{
    private readonly MarketContext _db;

    public BrandService(MarketContext db)
    {
        _db = db;
    }

    public async Task<ApiResult> AddNewBrand(AddNewBrandCommand command)
    {
        using (var transation = await _db.Database.BeginTransactionAsync())
        {
            try
            {
                // sprawdzenie czy podano nazwę marki
                if (string.IsNullOrWhiteSpace(command.BrandName))
                    return new ApiResult { Success = false, Error = "Brak nazwy marki" };

                // sprawdzenie czy podana nazwa już istnieje
                var dbBrand = await _db.Brands
                    .FirstOrDefaultAsync(b => b.BrandName.ToLower() == command.BrandName.ToLower());

                if (dbBrand is not null)
                    return new ApiResult { Success = false, Error = "Nazwa marki już istnieje" };

                var brand = new Brand { BrandName = command.BrandName };
                _db.Brands.Add(brand);
                await _db.SaveChangesAsync();
                await transation.CommitAsync();
                return new ApiResult { Success = true, Data = $"Dodano nową markę, Id: {brand.Id.ToString()}" };
            }
            catch (Exception ex)
            {
                await transation.RollbackAsync();
                return new ApiResult { Success = false, Error = $"Wystąpił błąd: {ex.Message}" };
            }
        }


            
    }

    public async Task<IEnumerable<BrandDto>> GetAllBrands()
    {
        return await _db.Brands
            .Where(b => b.IsActive)
            .AsNoTracking()
            .OrderBy(b => b.BrandName)
            .Select(b => b.MapBrand()).ToListAsync();
    }

    public async Task<ApiResult> ChangeBrandVisibility(ChangeBrandVisibilityCommand command)
    {
        try
        {
            // walidacja czy podano prawidłowy Guid
            if (command.BrandId == Guid.Empty)
                return new ApiResult { Success = false, Error = "Nieprawidłowy BrandId" };

            var dbBrand = await _db.Brands
                .FirstOrDefaultAsync(b => b.Id == command.BrandId);

            if (dbBrand is null)
                return new ApiResult { Success = false, Error = "Brak marki o podanym Id" };

            dbBrand.IsActive = !dbBrand.IsActive;
            await _db.SaveChangesAsync();

            var info = dbBrand.IsActive ? "aktywny" : "ukryty";
            return new ApiResult { Success = true, Data = $"Zmieniono status na {info}" };
        }
        catch (Exception ex)
        {
            return new ApiResult { Success = false, Error = $"Wystąpił błąd: {ex.Message}" };
        }


    }
}

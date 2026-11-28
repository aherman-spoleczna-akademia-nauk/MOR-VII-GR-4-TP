using Mappery_Relacyjno_Obiektowe.Commands;
using Mappery_Relacyjno_Obiektowe.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mappery_Relacyjno_Obiektowe.Controllers;

[ApiController]
[Route("api/brands")]
public class BrandController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBrands()
    {
        var brands = await _brandService.GetAllBrands();
        // gdy lista marek jest pusta zwracamy 204 (NoContent)
        if (brands.Count() == 0)
            return NoContent();

        // zwracamy 200 (ok) i listę marek;
        return Ok(brands);
    }


    [HttpPost]
    public async Task<IActionResult> AddNewBrand(AddNewBrandCommand command)
    {
        // Dodajemy nową markę
        var result = await _brandService.AddNewBrand(command);
        if (result.Success)
        {
            // dodanie marki się powiodło: zwracamy 201 (Created)
            var info = result.Data as string;
            return Created("", info);
        }
        else
        {   
            if (result.Error == "Brak nazwy marki")
                // dodanie marki się nie powiodło z winy użytkownika (zwracamy 400 BadRequest)
                return BadRequest(result.Error);
            else
                // dodanie marki się nie powiodło z innych przyczyn (zwracamy 409 Conflict)
                return Conflict(result.Error);
        }
            
    }

    [HttpPut]
    public async Task<IActionResult> ChangeBrandVisibility(ChangeBrandVisibilityCommand command)
    {
        // Zmieniamy widocznośc marki (IsActive)
        var result = await _brandService.ChangeBrandVisibility(command);
        if (result.Success)
        {
            var info = result.Data as string;
            return Ok(info);
        }
        else
            return BadRequest(result.Error);
    }

}

using Microsoft.AspNetCore.Mvc;

namespace Mappery_Relacyjno_Obiektowe.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    [HttpGet]
    public async Task <IActionResult> Get()
    {
        // chcemy dostać listę produktów promowanych, zwierającą nazwę produktu, dwie ceny, 
        // nazwę kategorii, markę produktu i jedno zdjęcie
        return Ok("Tu będzie lista produktów");
    }


    [HttpPost]
    public async Task<IActionResult> Add()
    {
        return Ok("Tu będzie dodawany nowy produkt");
    }
}

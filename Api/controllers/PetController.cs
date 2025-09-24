using Api.models;
using Microsoft.AspNetCore.Mvc;

namespace Api.controllers;


[Route("api")]
[ApiController]
public class PetController : ControllerBase
{
    [HttpGet("pets")]
    [ProducesResponseType(typeof(List<Pet>), 200)]
    public ActionResult<List<Pet>> GetPets()
    {
        var pets = new List<Pet>
        {
            new Pet { Name = "Whiskers", Type = PetType.CAT },
            new Pet { Name = "Buddy", Type = PetType.DOG }
        };

        return Ok(pets);
    }
    
}
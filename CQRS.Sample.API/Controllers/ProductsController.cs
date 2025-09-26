using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Sample.API.Controllers;

public class ProductsController : ApiControllerBase
{
   private readonly ISender _sender;

   public ProductsController(ISender sender)
   {
      _sender = sender;
   }

   [HttpGet("{id:guid}")]
   public async Task<IActionResult> GetProductById(Guid id)
   {
      
   }
}
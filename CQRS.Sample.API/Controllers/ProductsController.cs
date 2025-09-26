using CQRS.Sample.Application.Commands.Products;
using CQRS.Sample.Application.Queries.Products;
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
      var query = new GetProductByIdQuery(id);
      var result = await _sender.Send(query);
      
      return HandleResult(result,Ok);
   }
   
   [HttpPost]
   public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
   {
      var result = await _sender.Send(command);
      
      return HandleResult(result,
         productId => CreatedAtAction(nameof(GetProductById), new {id = productId}, productId));
   }
}
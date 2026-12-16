using Microsoft.AspNetCore.Mvc;
using order_bff_csharp.models;
using order_bff_csharp.services;
namespace order_bff_csharp.controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController(OrderBffService orderBffService) : ControllerBase
{
    [HttpPost("/orders")]
    public IActionResult CreateOrder([FromBody]OrderRequest orderRequest)
    {
        return StatusCode(StatusCodes.Status201Created, orderBffService.CreateOrder(orderRequest));
    }
}
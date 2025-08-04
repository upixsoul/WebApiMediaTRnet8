using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApiMediaTRnet8.Application.Products;
using WebApiMediaTRnet8.Application.Products.Commands;
using WebApiMediaTRnet8.Application.Products.Queries;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiMediaTRnet8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController(IMediator mediator) : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var products = await mediator.Send(new GetAllProductsQuery());
            return Ok(products);
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public async Task<string> Get(string id)
        {
            var result = await mediator.Send(new CreateProductCommand(new CreateProductDto(id, 10)));
            var createdAction = CreatedAtAction("GetAsync", result);
            return $"Created {createdAction.Value.ToString()}";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

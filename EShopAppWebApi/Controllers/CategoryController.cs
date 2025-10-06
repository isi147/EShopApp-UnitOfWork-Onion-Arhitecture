using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopAppWebApi.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EShopAppWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles =$"{UserRoles.Admin},{UserRoles.Cashier}")]
    public class CategoryController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> AddCategory(AddCategoryCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            return Ok(await Sender.Send(new DeleteCategoryCommandRequest() { Id = id }));
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCategories([FromQuery] GetAllCategoryQueryRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var query = new GetByCategoryIdQueryRequest { Id = id };
            return Ok(await Sender.Send(query));
        }
        [HttpGet("GetCategoryWithProductById{id}")]
        public async Task<IActionResult> GetCategoryWithProductById(int id)
        {
            var query = new GetCategoryWithProductByIdQueryRequest { Id = id };
            return Ok(await Sender.Send(query));
        }

    }
}

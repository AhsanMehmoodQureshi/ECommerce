using Application.DTOs.ProductDto;
using Application.Interfaces;
using Infrastucture.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IAccount _account, IProduct _product) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateProductDto productDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var profile = await _account.GetAppUser();
            if (profile == null || profile?.UserID == null)
            {
                return NotFound("User Profile Id not found.");
            }
            else if (productDto.ImageFiles.IsNullOrEmpty())
            {
                return BadRequest("Please select images.");
            }
            else if (productDto.CategoryId == 0)
            {
                return BadRequest("Please enter valid category ID.");
            }
            var result = await _product.CreateProduct(productDto, profile.UserID);
            if (result != null)
            {
                return Created("Successfully Created ", new { result.Name, result.Description });
            }
            else
            {
                return BadRequest("Product Creation Failed.");
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] UpdateProductDto updateProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var profile = await _account.GetAppUser();
            if (profile == null || profile?.UserID == null)
            {
                return NotFound("User Prifle Id not found.");
            }
            var checkImages = await _product.checkImages(updateProduct);
            if (checkImages == false && updateProduct.ImageFiles.IsNullOrEmpty())
            {
                return BadRequest("Please upload at least 1 image.");
            }
            var result = await _product.UpdateProduct(updateProduct, profile.UserID);
            if (result != null)
            {
                return Accepted("Product Successfully Updated");
            }
            else
            {
                return BadRequest("Some thing went wrong.");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var result = await _product.ProductList();
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound("Product List Not Found.");
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int Id)
        {
            var result = await _product.DeleteProduct(Id);
            if (result)
            {
                return Ok("Product Successfully deleted.");
            }
            return BadRequest("Please enter valid ID.");
        }

    }
}

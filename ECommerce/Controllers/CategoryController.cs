using Application.DTOs.CategoryDto;
using Application.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _category;
        private readonly IAccount _account;

        public CategoryController(ICategory category, IAccount account)
        {
            _category = category;
            _account = account;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var profile = await _account.GetAppUser();

            if (profile?.UserID == null)
            {
                return BadRequest("User not found.");
            }
            var result = await _category.CreateCategory(categoryDto, profile.UserID);
            if (result != null)
            {
                return Created("Successfully Created ", new { categoryDto.Name, categoryDto.Description });
            }
            return BadRequest(result);

        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var profile = await _account.GetAppUser();
            if (profile?.UserID == null)
            {
                return BadRequest("User not found.");
            }
            var result = await _category.UpdateCategory(updateCategoryDto, profile.UserID);
            if (result != null)
            {
                return Created("Successfully Updated", new { updateCategoryDto.Name, updateCategoryDto.Description });
            }
            else if (result == null)
            {
                return NotFound("Invalid Category ID or category not found.");
            }
            return BadRequest(result);

        }
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var result = await _category.GetCategoryList();
            if (result == null || !result.Any())
            {
                return NotFound("Category List not found.");
            }
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest("Please enter valid category id.");
            }
            var success = await _category.DeleteCategory(id);
            if (!success)
            {
                return NotFound("Category not found enter valid category id.");
            }
            return Ok("Category deleted.");
        }
    }
}

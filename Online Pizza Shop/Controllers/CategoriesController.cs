using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categories>>> GetCategories()
        {
            var Categories = await _categoryRepository.GetAllCategoriesAsync();
            if (Categories.Count == 0)
                return NotFound("No Categories found.");

            return Ok(Categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categories>> GetCategories(int id)
        {
            var Category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (Category == null)
                return NotFound();

            return Ok(Category);
        }

        // PUT: api/Categories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategories(int id, CategoryDataDto categoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);  

            var updated = await _categoryRepository.UpdateCategoryAsync(id, categoryDto);
            if (updated is not null)
                return NotFound();

            return NoContent();
        }

        // POST: api/Categories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Categories>> PostCategories([FromBody] CategoryDataDto categoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdPizza = await _categoryRepository.AddCategoryAsync(categoryDto);
            return CreatedAtAction(nameof(GetCategories), new { id = createdPizza.Id }, createdPizza);
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategories(int id)
        {
            var deleted = await _categoryRepository.DeleteCategoryAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

    }
}

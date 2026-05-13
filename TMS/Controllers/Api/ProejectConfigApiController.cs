using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize]
    [ApiController]
    public class ProejectConfigApiController : BaseController
    {
        private readonly IProjectConfigurationService _projectConfigService;
        public ProejectConfigApiController(IProjectConfigurationService projectConfigService)
        {
            _projectConfigService = projectConfigService;
        }
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var res = await _projectConfigService.GetCategories();
            return Ok(res);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPost("categories")]
        public async Task<IActionResult> AddCategories([FromBody]CategoryForm form)
        {
            if(string.IsNullOrWhiteSpace(form.Name))
            {
                return BadRequest(new { success = false, Message = "Category name is required" });
            }
            int res = await _projectConfigService.AddCategory(form);
            if(res > 0)
            {
                return Ok(new {success=true, Message = "Category added successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new {success=false, Message = "Failed to add category" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPut("categories")]
        public async Task<IActionResult> UpdateCategories([FromBody]CategoryForm form)
        {
            if(form.Id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid category id" });
            }
            var existCat = await _projectConfigService.GetCategoryById(form.Id);
            if(existCat == null)
            {
                return BadRequest(new { success = false, Message = "Category not found" });
            }
            int res = await _projectConfigService.UpdateCategory(form);
            if (res > 0)
            {
                return Ok(new {success=true, Message = "Category updated successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new {success=false, Message = "Failed to update category" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("categories/{id:int}")]
        public async Task<IActionResult> DeleteCategories(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid category id" });
            }
            var existCat = await _projectConfigService.GetCategoryById(id);
            if(existCat == null)
            {
                return BadRequest(new { success = false, Message = "Category not found" });
            }
            int res = await _projectConfigService.DeleteCategory(id);
            if (res > 0)
            {
                return Ok(new {success=true, Message = "Category deleted successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new {success=false, Message = "Failed to delete category" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("categories/{id:int}")]
        public async Task<IActionResult> GetCategoriesById(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid category id" });
            }
            var existCat = await _projectConfigService.GetCategoryById(id);
           if(existCat == null)
            {
                return NotFound(new { success = false, Message = "Category not found" });
            }
            return Ok(existCat);
        }
        [HttpGet("subcategories")]
        public async Task<IActionResult> GetSubCategories()
        {
            var res = await _projectConfigService.GetSubCategories();
            return Ok(res);
        }
        [Authorize(Roles =$"{Roles.BusinessUser},{Roles.Developer}")]
        [HttpGet("tickets/subcategories/{id:int}")]
        public async Task<IActionResult> GetActiveSubCategories(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid category id" });
            }
            var res = await _projectConfigService.GetActiveSubCategoriesByCatId(id);
            return Ok(res);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPost("subcategories")]
        public async Task<IActionResult> AddSubCategories([FromBody] SubCategoryForm form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
            {
                return BadRequest(new { success = false, Message = "Name is required" });
            }
            if(form.CategoryId <= 0)
            {
                return BadRequest(new { success = false, Message = "Valid Category is required" });
            }
            int res = await _projectConfigService.AddSubCategory(form);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "SubCategory added successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to add subcategory" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPut("subcategories")]
        public async Task<IActionResult> UpdateSubCategories([FromBody]SubCategoryForm form)
        {
            if (form.Id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid category id" });
            }
            var existCat = await _projectConfigService.GetSubCategoryById(form.Id);
            if (existCat == null)
            {
                return NotFound(new { success = false, Message = "SubCategory not found" });
            }
            int res = await _projectConfigService.UpdateSubCategory(form);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "SubCategory updated successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to update subcategory" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("subcategories/{id:int}")]
        public async Task<IActionResult> DeleteSubCategories(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid subcategory id" });
            }
            var existCat = await _projectConfigService.GetSubCategoryById(id);
            if (existCat == null)
            {
                return NotFound(new { success = false, Message = "SubCategory not found" });
            }
            int res = await _projectConfigService.DeleteSubCategory(id);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "SubCategory deleted successfully", CategoryId = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to delete subcategory" });
            }
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("subcategories/{id:int}")]
        public async Task<IActionResult> GetSubCategoriesById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid subcategory id" });
            }
            var existCat = await _projectConfigService.GetSubCategoryById(id);
            if (existCat == null)
            {
                return NotFound(new { success = false, Message = "SubCategory not found" });
            }
            return Ok(existCat);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("assignment_groups")]
        public async Task<IActionResult> GetAssignmentGroups()
        {
            var res = await _projectConfigService.GetAssignmentGroups();
            return Ok(res);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("active_assignment_groups")]
        public async Task<IActionResult> GetActiveAssignmentGroups()
        {
            var res = await _projectConfigService.GetActiveAssignmentGroups();
            return Ok(res);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPost("assignment_groups")]
        public async Task<IActionResult> AddAssignmentGroup([FromBody] AssignmentGroupForm form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
            {
                return BadRequest(new { success = false, Message = "Name is required" });
            }
            int res = await _projectConfigService.AddAssignmentGroup(form);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Department added successfully", Id = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to add department" });
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("assignment_groups")]
        public async Task<IActionResult> UpdateAssignmentGroup([FromBody] AssignmentGroupForm form)
        {
            if (form.Id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid department id" });
            }
            var existing = await _projectConfigService.GetAssignmentGroupById(form.Id);
            if (existing == null)
            {
                return NotFound(new { success = false, Message = "Department not found" });
            }
            int res = await _projectConfigService.UpdateAssignmentGroup(form);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Department updated successfully", Id = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to update department" });
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("assignment_groups/{id:int}")]
        public async Task<IActionResult> DeleteAssignmentGroup(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid department id" });
            }
            var existing = await _projectConfigService.GetAssignmentGroupById(id);
            if (existing == null)
            {
                return NotFound(new { success = false, Message = "Department not found" });
            }
            int res = await _projectConfigService.DeleteAssignmentGroup(id);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Department deleted successfully", Id = res });
            }
            else
            {
                return BadRequest(new { success = false, Message = "Failed to delete department" });
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpGet("assignment_groups/{id:int}")]
        public async Task<IActionResult> GetAssignmentGroupById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { success = false, Message = "Invalid department id" });
            }
            var group = await _projectConfigService.GetAssignmentGroupById(id);
            if (group == null)
            {
                return NotFound(new { success = false, Message = "Department not found" });
            }
            return Ok(group);
        }

        [HttpGet("issue_types")]
        public async Task<IActionResult> GetIssueTypes()
        {
            var res = await _projectConfigService.GetIssueTypes();
            return Ok(res);
        }
    }
}

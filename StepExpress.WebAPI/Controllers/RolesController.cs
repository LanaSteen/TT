using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.WebAPI.Controllers
{
	/// <summary>
	/// Roles controller for managing user roles
	/// </summary>
	[ApiController]
	[Route("api/[controller]")]
	public class RolesController : ControllerBase
	{
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly ILogger<RolesController> _logger;

		public RolesController(
			RoleManager<IdentityRole> roleManager,
			UserManager<ApplicationUser> userManager,
			ILogger<RolesController> logger)
		{
			_roleManager = roleManager;
			_userManager = userManager;
			_logger = logger;
		}

		/// <summary>
		/// Get all roles
		/// </summary>
		/// <returns>List of roles</returns>
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public IActionResult GetAllRoles()
		{
			var roles = _roleManager.Roles.Select(r => new
			{
				id = r.Id,
				name = r.Name
			}).ToList();

			return Ok(roles);
		}

		/// <summary>
		/// Create a new role
		/// </summary>
		/// <param name="model">Role creation model</param>
		/// <returns>Created role</returns>
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> CreateRole([FromBody] CreateRoleModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
			if (roleExists)
			{
				return BadRequest(new { error = "Role already exists" });
			}

			var role = new IdentityRole(model.RoleName);
			var result = await _roleManager.CreateAsync(role);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			_logger.LogInformation($"Role {model.RoleName} created successfully");

			return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, new
			{
				id = role.Id,
				name = role.Name
			});
		}

		/// <summary>
		/// Get role by ID
		/// </summary>
		/// <param name="id">Role ID</param>
		/// <returns>Role details</returns>
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetRoleById(string id)
		{
			var role = await _roleManager.FindByIdAsync(id);

			if (role == null)
			{
				return NotFound(new { error = "Role not found" });
			}

			return Ok(new
			{
				id = role.Id,
				name = role.Name
			});
		}

		/// <summary>
		/// Delete a role
		/// </summary>
		/// <param name="id">Role ID</param>
		/// <returns>Delete result</returns>
		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteRole(string id)
		{
			var role = await _roleManager.FindByIdAsync(id);

			if (role == null)
			{
				return NotFound(new { error = "Role not found" });
			}

			var result = await _roleManager.DeleteAsync(role);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			_logger.LogInformation($"Role {role.Name} deleted");
			return Ok(new { message = "Role deleted successfully" });
		}

		/// <summary>
		/// Assign role to user
		/// </summary>
		/// <param name="model">Assignment model</param>
		/// <returns>Assignment result</returns>
		[HttpPost("assign")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var user = await _userManager.FindByIdAsync(model.UserId);
			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
			if (!roleExists)
			{
				return NotFound(new { error = "Role not found" });
			}

			var result = await _userManager.AddToRoleAsync(user, model.RoleName);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			_logger.LogInformation($"Role {model.RoleName} assigned to user {user.Email}");
			return Ok(new { message = $"Role {model.RoleName} assigned to user successfully" });
		}

		/// <summary>
		/// Remove role from user
		/// </summary>
		/// <param name="model">Removal model</param>
		/// <returns>Removal result</returns>
		[HttpPost("remove")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> RemoveRoleFromUser([FromBody] AssignRoleModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var user = await _userManager.FindByIdAsync(model.UserId);
			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			var result = await _userManager.RemoveFromRoleAsync(user, model.RoleName);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			_logger.LogInformation($"Role {model.RoleName} removed from user {user.Email}");
			return Ok(new { message = $"Role {model.RoleName} removed from user successfully" });
		}

		/// <summary>
		/// Get user's roles
		/// </summary>
		/// <param name="userId">User ID</param>
		/// <returns>List of user roles</returns>
		[HttpGet("user/{userId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetUserRoles(string userId)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			var roles = await _userManager.GetRolesAsync(user);
			return Ok(new { userId = userId, roles = roles });
		}
	}

	/// <summary>
	/// Model for creating a role
	/// </summary>
	public class CreateRoleModel
	{
		/// <summary>
		/// Role name
		/// </summary>
		public string RoleName { get; set; }
	}

	/// <summary>
	/// Model for assigning role to user
	/// </summary>
	public class AssignRoleModel
	{
		/// <summary>
		/// User ID
		/// </summary>
		public string UserId { get; set; }

		/// <summary>
		/// Role name
		/// </summary>
		public string RoleName { get; set; }
	}
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.WebAPI.Controllers
{
	/// <summary>
	/// Authentication controller for user registration and login
	/// </summary>
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly ILogger<AuthController> _logger;

		public AuthController(
			UserManager<ApplicationUser> userManager,
			SignInManager<ApplicationUser> signInManager,
			ILogger<AuthController> logger)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_logger = logger;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			var user = new ApplicationUser
			{
				UserName = model.Email,
				Email = model.Email,
				FirstName = model.FirstName,
				LastName = model.LastName,
				IsActive = true
			};

			var result = await _userManager.CreateAsync(user, model.Password);
			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}
			_logger.LogInformation($"User {user.Email} registered successfully");
			return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, new
			{
				id = user.Id,
				email = user.Email,
				firstName = user.FirstName,
				lastName = user.LastName
			});
		}

		/// <summary>
		/// Login a user
		/// </summary>
		/// <param name="model">Login credentials</param>
		/// <returns>Login result</returns>
		[HttpPost("login")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<IActionResult> Login([FromBody] LoginModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

			if (result.Succeeded)
			{
				_logger.LogInformation($"User {model.Email} logged in successfully");
				return Ok(new { message = "Login successful" });
			}

			if (result.IsLockedOut)
			{
				return Unauthorized(new { error = "Account is locked. Please try again later." });
			}

			if (result.RequiresTwoFactor)
			{
				return Ok(new { message = "Two-factor authentication required" });
			}

			_logger.LogWarning($"Failed login attempt for {model.Email}");
			return Unauthorized(new { error = "Invalid email or password" });
		}

		/// <summary>
		/// Logout the current user
		/// </summary>
		/// <returns>Logout result</returns>
		[HttpPost("logout")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public async Task<IActionResult> Logout()
		{
			await _signInManager.SignOutAsync();
			_logger.LogInformation("User logged out");
			return Ok(new { message = "Logout successful" });
		}

		/// <summary>
		/// Get user by ID
		/// </summary>
		/// <param name="id">User ID</param>
		/// <returns>User details</returns>
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> GetUserById(string id)
		{
			var user = await _userManager.FindByIdAsync(id);

			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			var roles = await _userManager.GetRolesAsync(user);

			return Ok(new
			{
				id = user.Id,
				email = user.Email,
				firstName = user.FirstName,
				lastName = user.LastName,
				isActive = user.IsActive,
				roles = roles
			});
		}

		/// <summary>
		/// Get all users
		/// </summary>
		/// <returns>List of users</returns>
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public IActionResult GetAllUsers()
		{
			var users = _userManager.Users.Select(u => new
			{
				id = u.Id,
				email = u.Email,
				firstName = u.FirstName,
				lastName = u.LastName,
				isActive = u.IsActive
			}).ToList();

			return Ok(users);
		}

		/// <summary>
		/// Update user profile
		/// </summary>
		/// <param name="id">User ID</param>
		/// <param name="model">Updated user details</param>
		/// <returns>Update result</returns>
		[HttpPut("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserModel model)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var user = await _userManager.FindByIdAsync(id);

			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			user.FirstName = model.FirstName ?? user.FirstName;
			user.LastName = model.LastName ?? user.LastName;
			user.IsActive = model.IsActive ?? user.IsActive;

			var result = await _userManager.UpdateAsync(user);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			return Ok(new { message = "User updated successfully" });
		}

		/// <summary>
		/// Delete a user
		/// </summary>
		/// <param name="id">User ID</param>
		/// <returns>Delete result</returns>
		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteUser(string id)
		{
			var user = await _userManager.FindByIdAsync(id);

			if (user == null)
			{
				return NotFound(new { error = "User not found" });
			}

			var result = await _userManager.DeleteAsync(user);

			if (!result.Succeeded)
			{
				return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
			}

			_logger.LogInformation($"User {user.Email} deleted");
			return Ok(new { message = "User deleted successfully" });
		}
	}

	/// <summary>
	/// Model for user registration
	/// </summary>
	public class RegisterModel
	{
		/// <summary>
		/// User's email address
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// User's password
		/// </summary>
		public string Password { get; set; }

		/// <summary>
		/// Password confirmation
		/// </summary>
		public string ConfirmPassword { get; set; }

		/// <summary>
		/// User's first name
		/// </summary>
		public string FirstName { get; set; }

		/// <summary>
		/// User's last name
		/// </summary>
		public string LastName { get; set; }
	}

	/// <summary>
	/// Model for user login
	/// </summary>
	public class LoginModel
	{
		/// <summary>
		/// User's email address
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// User's password
		/// </summary>
		public string Password { get; set; }

		/// <summary>
		/// Remember me flag
		/// </summary>
		public bool RememberMe { get; set; } = false;
	}

	/// <summary>
	/// Model for updating user information
	/// </summary>
	public class UpdateUserModel
	{
		/// <summary>
		/// User's first name (optional)
		/// </summary>
		public string? FirstName { get; set; }

		/// <summary>
		/// User's last name (optional)
		/// </summary>
		public string? LastName { get; set; }

		/// <summary>
		/// User's active status (optional)
		/// </summary>
		public bool? IsActive { get; set; }
	}
}

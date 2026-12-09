using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.TruckDTOs;

namespace StepExpress.WebAPI.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class TruckController : ControllerBase
	{
		private readonly ITruckService _truckService;

		public TruckController(ITruckService truckService)
		{
			_truckService = truckService;
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTrucks()
		{
			var trucks = await _truckService.GetAllTrucksAsync();
			return Ok(trucks);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetTruckById(int id)
		{
			var truck = await _truckService.GetTruckByIdAsync(id);
			if (truck == null)
			{
				return NotFound();
			}
			return Ok(truck);
		}

		[HttpPost]
		public async Task<IActionResult> CreateTruck(CreateTruckDto createTruckDto)
		{
			await _truckService.CreateTruckAsync(createTruckDto);
			return Created();
		}

		[HttpPut]
		public async Task<IActionResult> UpdateTruck(
			[FromQuery] int id, [FromBody] UpdateTruckDto updateTruckDto)
		{
			await _truckService.UpdateTruckAsync(id, updateTruckDto);
			return NoContent();
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTruckFromRouteparams(int id,
			[FromBody] UpdateTruckDto updateTruckDto)
		{
			await _truckService.UpdateTruckAsync(id, updateTruckDto);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTruck(int id)
		{
			await _truckService.DeleteTruckAsync(id);
			return NoContent();
		}
	}
}

using StepExpress.Domain.Models.DTOs.TruckDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
	public interface ITruckService
	{
		Task<ICollection<TruckDto>> GetAllTrucksAsync();
		Task<TruckDto> GetTruckByIdAsync(int id);
		Task CreateTruckAsync(CreateTruckDto createTruckDto);
		Task UpdateTruckAsync(int id, UpdateTruckDto updateTruckDto);
		Task DeleteTruckAsync(int id);
	}
}

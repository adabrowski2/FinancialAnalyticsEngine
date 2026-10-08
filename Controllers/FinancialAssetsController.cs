using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FinancialAnalyticsEngine.Application.DTOs;
using FinancialAnalyticsEngine.Application.Services;

namespace FinancialAnalyticsEngine.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialAssetsController : ControllerBase
    {
        private readonly FinancialAssetService _service;

        public FinancialAssetsController(FinancialAssetService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var asset = await _service.GetAssetByIdAsync(id);
            if (asset == null)
            {
                return NotFound();
            }
            return Ok(asset);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assets = await _service.GetAllAssetsAsync();
            return Ok(assets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFinancialAssetDto dto)
        {
            var createdAsset = await _service.CreateAssetAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdAsset.Id }, createdAsset);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFinancialAssetDto dto)
        {
            try
            {
                await _service.UpdateAssetAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAssetAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
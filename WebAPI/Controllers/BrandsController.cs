using Business.Services.Abstract;
using Entities.DTOs.Brands;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            
            _brandService = brandService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBrands()
        {
            var data = await _brandService.GetAllBrands();
            if(data.Success)
            
                return Ok(data);       
            return BadRequest(new
            {
                Success = data.Success,
                Message = data.Message,
                Data = data.Data
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetBrandById(Guid id)
        {
            var result = await _brandService.GetBrandById(id);
            if(result.Success)
            return Ok(result);
            return BadRequest(new
            {
                Success = result.Success,
                Message = result.Message,
                Data = result.Data
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetBrandByName(string name)
        {
            var result = await _brandService.GetBrandByName(name);
            if(result.Success)
            return Ok(result);
            return BadRequest(new
            {
                Success = result.Success,
                Message = result.Message,
                Data = result.Data
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto create)
        {
            var data = await _brandService.CreateBrand(create);
            if (data.Success)           
               return Ok(new
               {
                Success = data.Success,
                Message = data.Message,
               
            });
            return BadRequest(new
            {
                Success = data.Success,
                Message = data.Message,
               
            });
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteBrand(Guid id)
        {
            var data = await _brandService.DeleteBrand(id);
            if (data.Success)
            return Ok(data);
            return BadRequest(new
            {
                Success = data.Success,
                Message = data.Message,
            });
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBrand(Guid id,UpdateBrandDto update)
        {
            var data = await _brandService.UpdateBrand(id, update);
            if (data.Success)
            return Ok();
            return BadRequest(new
            {
                Success = data.Success,
                Message = data.Message,
            });
        }


    }
}

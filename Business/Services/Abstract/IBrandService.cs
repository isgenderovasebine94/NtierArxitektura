using Core.Utilities.Result.Abstract;
using Entities.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Abstract
{
    public interface IBrandService
    {
        public Task<IDataResult<List<GetBrandDto>>> GetAllBrands();
        public Task<IDataResult<GetBrandDto>> GetBrandByName(string name);
        public Task<IDataResult<GetBrandDto>> GetBrandById(Guid id);
        public Task<IResult> CreateBrand(CreateBrandDto create);
        public Task<IResult> DeleteBrand(Guid id);
        public Task<IResult> UpdateBrand(Guid id,UpdateBrandDto update);
        
    }
}

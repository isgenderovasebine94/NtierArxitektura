using AutoMapper;
using Business.Services.Abstract;
using Business.Utilities.Constants;
using Core.Utilities.Exceptions;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using DAL.Repositories.Abstract;
using Entities.Concrete;
using Entities.DTOs.Brands;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrete
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IMapper _mapper;

        public BrandService(IBrandRepository brandRepository, IMapper mapper)
        {
            _brandRepository = brandRepository;
            _mapper = mapper;
        }

        public async Task<IResult> CreateBrand(CreateBrandDto create)
        {
            if (await _brandRepository.IsExistsEntity(ex => ex. Name== create.Name))
            {
                return new ErrorResult(ExceptionMessages.BrandNameAlreadyExist);
            }
            await _brandRepository.AddAsync(_mapper.Map<Brand>(create));

            var result = await _brandRepository.SaveAsync();
            if (result > 0)
                return new SuccessResult("Deyisiklikler oldu");
            return new SuccessResult("Brand yaradildi");
            
        }

        public async Task<IResult> DeleteBrand(Guid id)
        {
            var result = await _brandRepository.GetAsync(ex => ex.Id == id);
            if (result == null)
            return new ErrorResult(ExceptionMessages.BrandNotFound);
            _brandRepository.Remove(result);
            await _brandRepository.SaveAsync();
            return new SuccessResult("Brand silindi");
        }

        public async Task<IDataResult<List<GetBrandDto>>> GetAllBrands()
        {
            var result = _mapper.Map<List<GetBrandDto>>(await _brandRepository.GetAllAsync());
            if(result.Count ==0)
            {
                return new ErrorDataResult<List<GetBrandDto>>(result,"Listelene bilmedi data yoxdur");
            }
            return new SuccessDataResult<List<GetBrandDto>>(result,"Mehsullar listelendi");
        }

        public async  Task<IDataResult<GetBrandDto>> GetBrandById(Guid id)
        {
            var result = await _brandRepository.GetAsync(ex => ex.Id == id);
            if(result == null)
            {
                return new ErrorDataResult<GetBrandDto>(ExceptionMessages.BrandNotFound);
            }
            return new SuccessDataResult<GetBrandDto>(_mapper.Map<GetBrandDto>(result));
        }

        public async Task<IDataResult<GetBrandDto>> GetBrandByName(string name)
        {
            var result = await _brandRepository.GetAsync(ex => ex.Name == name);
            if(result == null)
            {
                return new ErrorDataResult<GetBrandDto>(ExceptionMessages.BrandNotFound);
            }
            return new SuccessDataResult<GetBrandDto>(_mapper.Map<GetBrandDto>(result));
        }

        public async Task<IResult> UpdateBrand(Guid id, UpdateBrandDto update)
            
        {
            var result = await _brandRepository.GetAsync(ex => ex.Id == id);
            if(result==null)
            
                return new ErrorResult(ExceptionMessages.BrandNotFound);

            _mapper.Map(update, result);
             await _brandRepository.SaveAsync();
            return new SuccessResult("Brand yenilendi");

        }
    }
}

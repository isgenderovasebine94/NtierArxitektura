using AutoMapper;
using Entities.Concrete;
using Entities.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateBrandDto, Brand>().ReverseMap();
            CreateMap<Brand,GetBrandDto>().ReverseMap();
            CreateMap<UpdateBrandDto, Brand>().ReverseMap();
        }

    }
}

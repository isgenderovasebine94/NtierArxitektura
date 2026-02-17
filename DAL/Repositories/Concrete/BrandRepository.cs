using Core.DAL.Repositories.Concrete.Entityframework;
using DAL.EFCore;
using DAL.Repositories.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories.Concrete
{
    public class BrandRepository : EfBaseRepository<Brand, NtierDbContext>, IBrandRepository
    {
        public BrandRepository(NtierDbContext context) : base(context)
        {
        }
    }
}

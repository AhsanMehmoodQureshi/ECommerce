using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.AppUserDto;
using Application.DTOs.CategoryDto;
using Application.DTOs.CreateUserDto;
using Application.DTOs.ProductDto;
using Application.DTOs.ProductImageDto;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateUserReqDto,AppUser>().ReverseMap().ForMember(dest => dest.Password, opt => opt.Ignore());
            CreateMap<AppUserResDto, AppUser>().ReverseMap();
            CreateMap<CreateCategoryDto, Category>().ReverseMap();
            CreateMap<UpdateCategoryDto, Category>().ReverseMap();
            //CreateMap<CreateProductDto, Product>().ReverseMap();
            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore());
            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore());
            CreateMap<ProductImage, CreateProductImageDto>().ReverseMap();
            CreateMap<ProductImage, UpdateProductImageDto>().ReverseMap();

        }
    }
}

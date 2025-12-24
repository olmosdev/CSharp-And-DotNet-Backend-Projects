using AutoMapper;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Automappers
{
    public class MappingProfile : Profile
    {
        // Go to Program.cs to inject this
        public MappingProfile()
        {
            // The origin must have the same fields (and field names) as the destination
            //          From:           To: 
            CreateMap<BeerInsertDto, Beer>();
            // When both objects have the same fields but different names
            CreateMap<Beer, BeerDto>()
                // This receive a first class function
                .ForMember(
                    dto => dto.Id,// Specifying the field with the different name that has to be worked on
                    m => m.MapFrom(b => b.BeerId) // Body (Higher-order function that receives a first-class function)
                );
            // AutoMapper on an existing object
            CreateMap<BeerUpdateDto, Beer>();
        }
    }
}

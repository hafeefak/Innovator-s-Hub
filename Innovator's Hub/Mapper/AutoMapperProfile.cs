using AutoMapper;
using Innovator_s_Hub.Models;
using Innovator_s_Hub.DTOs;
using InnovatorsHub.Dto;

namespace Innovator_s_Hub.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserResponseDto>();
            CreateMap<UserRegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); 

            CreateMap<Idea, InvestorIdeaDto>()
               .ForMember(dest => dest.InnovatorName, opt => opt.MapFrom(src => src.User.Username))
               .ForMember(dest => dest.IsLiked, opt => opt.Ignore())
               .ForMember(dest => dest.IsSaved, opt => opt.Ignore());

            CreateMap<MessageDto, Message>();
        }
    }
}

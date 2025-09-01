using AutoMapper;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Domain.Entities;

namespace Inva.LawMax.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Lawyer mappings
        CreateMap<Lawyer, LawyerDto>();
        CreateMap<CreateLawyerDto, Lawyer>();
        CreateMap<UpdateLawyerDto, Lawyer>();
        
        // Case mappings
        CreateMap<Case, CaseDto>()
            .ForMember(dest => dest.LawyerName, opt => opt.Ignore());
        CreateMap<CreateCaseDto, Case>();
        CreateMap<UpdateCaseDto, Case>();
        
        // Hearing mappings
        CreateMap<Hearing, HearingDto>()
            .ForMember(dest => dest.CaseNumber, opt => opt.Ignore());
        CreateMap<CreateHearingDto, Hearing>();
        CreateMap<UpdateHearingDto, Hearing>();
    }
}

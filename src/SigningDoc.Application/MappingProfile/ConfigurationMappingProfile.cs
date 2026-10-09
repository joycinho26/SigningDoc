using AutoMapper;
using SigningDoc.Application.Dtos;
using SigningDoc.Application.Features.Commands.Documents;
using SigningDoc.Domain.Entities;
using SigningDoc.Domain.Enums;

namespace SigningDoc.Application.MappingProfile
{
    public class ConfigurationMappingProfile : Profile
    {
        public ConfigurationMappingProfile()
        {
            // 1. Map Child Workflow Entity to its structural DTO
            CreateMap<WorkflowStep, WorkflowStepDto>();

            // 2. Map Main Document Entity to its view DTO (Queries)
            CreateMap<Document, DocumentDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Steps, opt => opt.MapFrom((src, dest, destMember, context) =>
                    src.WorkflowSteps != null
                        ? context.Mapper.Map<List<WorkflowStepDto>>(src.WorkflowSteps.OrderBy(w => w.SequenceOrder))
                        : []));

            // 3. Map Inbound Creation Request Command to Domain Entity (Commands)
            CreateMap<CreateDocumentCommand, Document>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => DocumentStatus.Draft))
                .ForMember(dest => dest.TenantId, opt => opt.Ignore())
                .ForMember(dest => dest.FilePath, opt => opt.Ignore())
                .ForMember(dest => dest.WorkflowSteps, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedAt, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.Ignore());
        }
    }
}
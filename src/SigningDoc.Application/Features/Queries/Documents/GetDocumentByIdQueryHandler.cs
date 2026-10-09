using AutoMapper;
using MediatR;
using SigningDoc.Application.Dtos;
using SigningDoc.Infrastructure.Repositories.Interfaces;

namespace SigningDoc.Application.Features.Queries.Documents
{
    public record GetDocumentByIdQuery(Guid Id) : IRequest<DocumentDto?>;

    public class GetDocumentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetDocumentByIdQuery, DocumentDto?>
    {
        public async Task<DocumentDto?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var document = await unitOfWork.Documents.GetDocumentWithStepsAsync(request.Id, cancellationToken);

            if (document == null) return null;

            return mapper.Map<DocumentDto>(document);
        }
    }
}
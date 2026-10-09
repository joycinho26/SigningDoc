using MediatR;

namespace SigningDoc.Application.Features.Commands.Documents
{
    public record CreateDocumentCommand
    (
        string Title, 
        Stream FileStream, 
        string FileName
    ) : IRequest<Guid>;
}

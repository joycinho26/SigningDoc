using AutoMapper;
using MediatR;
using SigningDoc.Application.Common;
using SigningDoc.Domain.Common;
using SigningDoc.Domain.Entities;
using SigningDoc.Infrastructure.Repositories.Interfaces;

namespace SigningDoc.Application.Features.Commands.Documents
{
    public class CreateDocumentCommandHandler
        (IUnitOfWork unitOfWork,
         ITenantProvider tenantProvider,
         IStorageService storageService,
         IMapper mapper
        ) : IRequestHandler<CreateDocumentCommand, Guid>
    {
        public async Task<Guid> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
        {
            // Option A Action: Explicitly fetch tenant context
            string tenantId = tenantProvider.GetTenantId()
                ?? throw new UnauthorizedAccessException("Tenant context is missing or invalid.");

            // 2. Upload vers l'émulateur Azurite
            string uniqueStorageKey = $"tenants/{tenantId}/documents/{Guid.NewGuid()}_{request.FileName}";
            string cloudFilePath = await storageService.UploadAsync(request.FileStream, uniqueStorageKey, cancellationToken);

            var document = mapper.Map<Document>(request);

            document.TenantId = tenantId;
            document.FilePath = cloudFilePath;

            await unitOfWork.Documents.AddAsync(document, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return document.Id;
        }
    }
}
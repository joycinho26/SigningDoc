namespace SigningDoc.Application.Dtos
{
    public record WorkflowStepDto(
        Guid Id,
        int SequenceOrder,
        string SignerEmail,
        string SignerName,
        bool HasSigned,
        DateTime? SignedAt
    );
}

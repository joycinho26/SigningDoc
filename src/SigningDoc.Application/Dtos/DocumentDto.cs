namespace SigningDoc.Application.Dtos
{
    public record DocumentDto(
        Guid Id,
        string Title,
        string FilePath,
        string Status,
        List<WorkflowStepDto> Steps
    );
}
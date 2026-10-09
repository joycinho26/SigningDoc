using Microsoft.AspNetCore.Mvc;
using MediatR;
using SigningDoc.Application.Features.Commands.Documents;
using SigningDoc.Application.Dtos;
using SigningDoc.Application.Features.Queries.Documents;

namespace SigningDoc.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Uploads a physical document PDF and registers its raw draft transaction state.
    /// </summary>
    [HttpPost("upload")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadDocument([FromForm] string title, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("A valid physical PDF file payload is required.");
        }

        // Open a stream to handle files efficiently without blowing up memory
        using var fileStream = file.OpenReadStream();

        var command = new CreateDocumentCommand(title, fileStream, file.FileName);
        var documentId = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { id = documentId }, new { Id = documentId });
    }

    /// <summary>
    /// Fetches a document by its primary key, respecting your isolated tenant boundary.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetDocumentByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
        {
            return NotFound($"Document with identifier '{id}' was not found within your tenant workspace allocation.");
        }

        return Ok(result);
    }
}
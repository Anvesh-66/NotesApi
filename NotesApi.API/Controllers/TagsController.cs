using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("tags")]
[Authorize]
public class TagsController : ControllerBase
{
    private readonly ITagService _tagService;

public TagsController(ITagService tagService)
{
    _tagService = tagService;
}

/// <summary>Lists the tags (same for every company). Use a tag's id as tagId on a note.</summary>
[HttpGet]
[EnableQuery]
[ProducesResponseType(typeof(List<TagResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public IQueryable<TagResponseDto> GetAll(){
    return _tagService.Query();
}
}

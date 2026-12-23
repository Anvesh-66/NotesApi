namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface ITagService{
    IQueryable<TagResponseDto> Query();
}

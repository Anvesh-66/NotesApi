namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;
using NotesApi.DAL.Repositories;

//tags are the same for every company, so no tenant stuff here
public class TagService : ITagService{
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository){
        _tagRepository = tagRepository;
    }

    public IQueryable<TagResponseDto> Query(){
        return _tagRepository.Query<TagResponseDto>();
    }
}

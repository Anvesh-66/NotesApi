namespace NotesApi.BLL.Dtos;
//for PUT /categories/{id}, only the name can change
public class UpdateCategoryDto
{
    public string Name {get;set;}=string.Empty;
}

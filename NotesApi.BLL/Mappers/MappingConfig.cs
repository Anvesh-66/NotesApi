using Mapster;
using NotesApi.BLL.Dtos;
using NotesApi.DAL.Entities;
namespace NotesApi.BLL.Mappers;

//all the special mapping rules in one place, properties with the same name map by themselves
public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        //flattening, mapster would find Category.Name by name too but written here so its clear where it comes from
        //tag is optional so it can be null, then TagName is null too
        config.NewConfig<Note, NoteResponseDto>()
            .Map(dest => dest.CategoryName, src => src.Category.Name)
            .Map(dest => dest.TagName, src => src.Tag != null ? src.Tag.Name : null);

        //cant be guessed by name (Notes vs NoteCount), with ProjectToType this becomes a COUNT in sql
        config.NewConfig<Category, CategorySummaryDto>()
            .Map(dest => dest.NoteCount, src => src.Notes.Count);

        //guard: these must never come from the client, tenant is stamped by dbcontext, user is set by the service (both from the jwt)
        config.NewConfig<CreateNoteDto, Note>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.TenantId)
            .Ignore(dest => dest.CreatedByUserId);

        config.NewConfig<UpdateNoteDto, Note>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.TenantId)
            .Ignore(dest => dest.CreatedByUserId);

        //becomes a COUNT in sql, same as NoteCount above
        config.NewConfig<Tenant, TenantSummaryDto>()
            .Map(dest => dest.UserCount, src => src.Users.Count);

        //a user has one role, its name comes through UserRoles -> Role (a join in sql)
        config.NewConfig<User, UserResponseDto>()
            .Map(dest => dest.Role, src => src.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "");

        config.NewConfig<CreateCategoryDto, Category>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.TenantId);
    }
}

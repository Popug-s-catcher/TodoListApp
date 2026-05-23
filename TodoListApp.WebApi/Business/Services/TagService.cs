using Mapster;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Business.Services;

public class TagService(IUnitOfWork unitOfWork)
    : ITagService
{
    private readonly IUnitOfWork unitOfWork = unitOfWork;

    public async Task<IEnumerable<TagDto>> GetAllAsync()
    {
        var tags = await this.unitOfWork.TagRepository.GetAllAsync();
        return tags.Adapt<IEnumerable<TagDto>>();
    }

    public async Task<IEnumerable<TagDto>> GetTagsForUserAsync(int userId)
    {
        var tags = await this.unitOfWork.TagRepository.GetTagsForUserAsync(userId);
        return tags.Adapt<IEnumerable<TagDto>>();
    }

    public async Task<TagDto> GetByIdAsync(int id)
    {
        var tag = await this.unitOfWork.TagRepository.GetByIdAsync(id);
        return tag!.Adapt<TagDto>();
    }

    public async Task<TagDto> AddAsync(TagDto model)
    {
        ValidateTagDto(model);

        var tagEntity = model.Adapt<Tag>();
        await this.unitOfWork.TagRepository.AddAsync(tagEntity);
        await this.unitOfWork.SaveAsync();

        // checking the appending
        var tagCheck = await this.unitOfWork.TagRepository.GetByIdAsync(tagEntity.Id);
        return tagCheck!.Adapt<TagDto>();
    }

    public async Task UpdateAsync(TagDto model)
    {
        ValidateTagDto(model);

        var tagEntity = model.Adapt<Tag>();
        this.unitOfWork.TagRepository.Update(tagEntity);
        await this.unitOfWork.SaveAsync();
    }

    public async Task DeleteAsync(int modelId)
    {
        await this.unitOfWork.TagRepository.DeleteByIdAsync(modelId);
        await this.unitOfWork.SaveAsync();
    }

    private static void ValidateTagDto(TagDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Name))
        {
            throw new ArgumentNullException(nameof(model), "Name is required.");
        }
    }
}

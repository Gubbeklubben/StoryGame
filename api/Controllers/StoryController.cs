using api.DAL;
using api.DTO;
using api.Exceptions;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/stories")]
public class StoryController(
    IStoryRepository storyRepo,
    IUploadService uploadService,
    ILogger<StoryController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateStory(CreateStoryDto dto)
    {
        // dto is auto validated
        var story = new Story
        {
            Title = dto.Title,
            Description = dto.Description };
        
        await storyRepo.AddStory(story);
        logger.LogInformation("Created new story {storyId}", story.StoryId);
        
        return CreatedAtAction(
            nameof(GetStory),
            new StoryMinimalResponseDto(story.StoryId, story.Title));
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllStories()
    {
        var stories = await storyRepo.GetAllStories();
        var dto = stories.Select(story =>
            new StoryMinimalResponseDto(
                story.StoryId,
                story.Title));
        
        return Ok(dto);
    }

    [HttpGet("{storyId:int}")]
    public async Task<IActionResult> GetStory(int storyId)
    {
        var story = await FindStory(storyId, includeStoryActs: true);
        
        var dto = new StoryFullResponseDto(
            story.StoryId,
            story.Title,
            story.Description,
            story.StoryActs.Select(act =>
                new StoryActMinimalResponseDto(
                    act.StoryActId,
                    act.Title)),
            story.RootStoryActId);

        return Ok(dto);
    }
    
    // PATCH for partial update
    [HttpPatch("{storyId:int}")]
    public async Task<IActionResult> UpdateStory(int storyId, UpdateStoryDto dto)
    {
        var story = await FindStory(storyId);
        
        // dto is auto validated
        if (dto.Title != null)
            story.Title = dto.Title;

        if (dto.Description != null)
            story.Description = dto.Description;

        await storyRepo.UpdateStory(story);
        logger.LogInformation("Updated story {storyId}", storyId);
        
        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }
    
    [HttpPatch("{storyId:int}/root-story-act")]
    public async Task<IActionResult> SetRootStoryAct(int storyId, [FromBody] int rootStoryActId)
    {
        await FindStoryAct(storyId, rootStoryActId);
        await storyRepo.SetRootStoryAct(storyId, rootStoryActId);
        
        logger.LogInformation(
            "Set root act to {storyActId} for story {storyId}",
            rootStoryActId, storyId);
        
        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }

    [HttpDelete("{storyId:int}")]
    public async Task<IActionResult> DeleteStory(int storyId)
    {
        var story = await FindStory(storyId);
        
        await storyRepo.DeleteStory(story);
        logger.LogInformation("Deleted story {storyId}", storyId);
        
        return NoContent();
    }

    [HttpPost("{storyId:int}/story-acts")]
    public async Task<IActionResult> AddStoryAct(int storyId, CreateStoryActDto dto)
    {
        await FindStory(storyId);
        var storyAct = new StoryAct
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty };

        // Use atomic repository method that adds the act and sets root if empty.
        var persistedAct = await storyRepo.AddStoryActAndSetRootIfEmpty(storyId, storyAct);

        logger.LogInformation(
            "Added new story act {storyActId} to story {storyId}",
            persistedAct.StoryActId, storyId);

        return CreatedAtAction(nameof(GetStoryAct), new StoryActMinimalResponseDto(
            storyAct.StoryActId,
            storyAct.Title));
    }

    [HttpGet("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<IActionResult> GetStoryAct(int storyId, int storyActId)
    {
        var storyAct =
            await FindStoryAct(storyId, storyActId, includeChoices: true);

        var dto = new StoryActFullResponseDto(
            storyAct.StoryId,
            storyAct.StoryActId,
            storyAct.Title,
            storyAct.Description ?? string.Empty,
            storyAct.ImagePath,
            storyAct.Choices
        );
        logger.LogInformation(
            "Successful GET story act {storyActId} for story {storyId}",
            storyActId, storyId);
        
        return Ok(dto);
    }

    // PATCH for partial update
    [HttpPatch("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<IActionResult> UpdateStoryAct(
        int storyId,
        int storyActId,
        UpdateStoryActDto dto)
    {
        var storyAct = await FindStoryAct(storyId, storyActId);

        if (dto.Title != null)
            storyAct.Title = dto.Title;
        
        if (dto.Description != null)
            storyAct.Description = dto.Description;

        await storyRepo.UpdateStoryAct(storyAct);
        logger.LogInformation(
            "Updated story act {storyActId} for story{storyId}", storyActId, storyId);

        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }
    
    [HttpPatch("{storyId:int}/story-acts/{storyActId:int}/image")]
    public async Task<IActionResult> UploadImage(
        int storyId,
        int storyActId,
        IFormFile file)
    {
        var storyAct = await FindStoryAct(storyId, storyActId);

        string? fileUrl;
        try
        {
            fileUrl = await uploadService.UploadImageAsync(file);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Image upload failed: {errorMessage}", ex.Message);
            return BadRequest();
        }
        logger.LogInformation("Image uploaded successfully: {fileUrl}", fileUrl);
        storyAct.ImagePath = fileUrl;
        await storyRepo.UpdateStoryAct(storyAct);
        
        return Ok(new { filePath = fileUrl });
    }
    
    [HttpDelete("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<IActionResult> DeleteStoryAct(int storyId, int storyActId)
    {
        var storyAct = await FindStoryAct(storyId, storyActId);
        
        await storyRepo.DeleteStoryAct(storyAct);
        logger.LogInformation(
            "Deleted story act {storyActId} from story {storyId}", storyActId, storyId);

        return NoContent();
    }

    [HttpPost("{storyId:int}/story-acts/{storyActId:int}/choices")]
    public async Task<IActionResult> AddChoice(
        int storyId,
        int storyActId,
        CreateChoiceDto dto)
    {
        var storyAct = await FindStoryAct(storyId, storyActId);

        var choice = new Choice
            { Text = dto.Text };
        
        storyAct.Choices.Add(choice);

        return CreatedAtAction(nameof(GetChoice), new ChoiceResponseDto(
                choice.ChoiceId,
                choice.Text,
                choice.Statements));
    }
    
    [HttpGet("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> GetChoice(
        int storyId,
        int storyActId,
        int choiceId)
    {
        var choice = await FindChoice(storyId, storyActId, choiceId);

        return Ok(new ChoiceResponseDto(
            choice.ChoiceId,
            choice.Text,
            choice.Statements));
    }
    
    [HttpPut("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> UpdateChoice(
        int storyId,
        int storyActId,
        int choiceId,
        UpdateChoiceDto dto)
    {
        var choice = await FindChoice(storyId, storyActId, choiceId);
        
        if (dto.Text != null)
            choice.Text = dto.Text;

        if (dto.Statements != null)
            choice.Statements = dto.Statements;

        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }
    
    [HttpDelete("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> DeleteChoice(
        int storyId,
        int storyActId,
        int choiceId)
    {
        var choice = await FindChoice(storyId, storyActId, choiceId);
        await storyRepo.DeleteChoice(choice);
        return NoContent();
    }

    private async Task<Story> FindStory(
        int storyId,
        bool includeStoryActs = false)
    {
        return await storyRepo.FindStory(storyId, includeStoryActs)
               ?? throw new NotFoundException(
                   $"Request for non-existent story {storyId}");
    }

    private async Task<StoryAct> FindStoryAct(
        int storyId,
        int storyActId,
        bool includeChoices = false)
    {
        await FindStory(storyId);
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices);
        
        if (storyAct == null)
            throw new NotFoundException(
                $"Request for non-existent story act {storyActId}");

        if (storyAct.StoryId != storyId)
            throw new BadRequestException(
                $"Request for story act {storyActId} that is not part of story {storyId}");

        return storyAct;
    }

    private async Task<Choice> FindChoice(
        int storyId,
        int storyActId,
        int choiceId)
    {
        await FindStoryAct(storyId, storyActId);
        var choice = await storyRepo.FindChoice(choiceId, includeStoryAct: true);

        if (choice == null)
            throw new NotFoundException(
                $"Request for non-existent choice {choiceId}");

        if (choice.StoryActId != storyActId)
            throw new BadRequestException(
                $"Request for choice {choiceId} that does not belong to story act {storyActId}");

        return choice;
    }
}
using api.DAL;
using api.DTO;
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
            Description = dto.Description
            
        };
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
        var story = await storyRepo.FindStory(storyId, includeStoryActs: true);
        if (story == null)
        {
            logger.LogWarning("GET for non-existent story {storyId}", storyId);
            return NotFound();
        }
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
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempt to update non-existent story {storyId}", storyId);
            return NotFound();
        }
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
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempt to set root for non-existent story {storyId}", storyId);
            return NotFound();
        }

        var storyAct = await storyRepo.FindStoryAct(rootStoryActId);
        if (storyAct == null)
        {
            logger.LogWarning(
                "Attempt to set root act to non-existent story act {storyActId} for story {storyId}",
                rootStoryActId, storyId);
            
            return NotFound();
        }

        if (storyAct.StoryId != storyId)
        {
            logger.LogWarning(
                "Attempt to set root act to invalid story act {storyActId} for story {storyId}",
                rootStoryActId, storyId);
            
            return BadRequest();
        }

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
        var story = await storyRepo.FindStory(storyId);

        if (story == null)
        {
            logger.LogWarning("Attempt to delete non-existent story {storyId}", storyId);
            return NotFound();
        }
        await storyRepo.DeleteStory(story);
        logger.LogInformation("Deleted story {storyId}", storyId);
        
        return NoContent();
    }

    [HttpPost("{storyId:int}/story-acts")]
    public async Task<IActionResult> AddStoryAct(int storyId, CreateStoryActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning(
                "Attempt to add story act to non-existent story {storyId}",
                storyId);
            
            return NotFound();
        }

        var storyAct = new StoryAct
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty
        };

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
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning("GET story act for non-existent story {storyId}", storyId);
            return NotFound();
        }

        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
        {
            logger.LogWarning("GET for non-existent story act {storyActId}", storyActId);
            return NotFound();
        }

        if (storyAct.StoryId != story.StoryId)
        {
            logger.LogWarning(
                "GET for story act {storyActId} that does not belong to {storyId}",
                storyActId, storyId);
            
            return BadRequest();
        }

        var dto = new StoryActFullResponseDto(
            story.StoryId,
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
        int storyId, int storyActId, UpdateStoryActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning(
                "Attempt to update story act for non-existent story {storyId}", storyId);
            
            return NotFound();
        }

        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
        {
            logger.LogWarning(
                "Attempt to update non-existent story act {storyActId}", storyActId);
            
            return NotFound();
        }

        if (storyAct.StoryId != story.StoryId)
        {
            logger.LogWarning(
                "Attempt to update story act {storyActId} that does not belong to story {storyId}",
                storyActId, storyId);
            
            return BadRequest();
        }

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
        int storyId, int storyActId, IFormFile file)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return NotFound();
        
        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
            return NotFound();

        if (storyAct.StoryId != story.StoryId)
            return BadRequest();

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
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return NotFound();
        
        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
            return NotFound();
        
        if (storyAct.StoryId != story.StoryId)
            return BadRequest();
        
        await storyRepo.DeleteStoryAct(storyAct);
        logger.LogInformation(
            "Deleted story act {storyActId} from story {storyId}", storyActId, storyId);

        return NoContent();
    }

    [HttpPost("{storyId:int}/story-acts/{storyActId:int}/choices")]
    public async Task<IActionResult> AddChoice(int storyId, int storyActId)
    {
        throw new NotImplementedException();
    }
    
    [HttpPut("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> UpdateChoice(
        int storyId, int storyActId, int choiceId)
    {
        throw new NotImplementedException();
    }
    
    [HttpDelete("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> DeleteChoice(
        int storyId, int storyActId, int choiceId)
    {
        throw new NotImplementedException();
    }
}
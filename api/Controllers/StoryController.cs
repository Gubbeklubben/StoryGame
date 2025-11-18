using api.DAL;
using api.DTO.Request;
using api.DTO.Response;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/stories")]
public class StoryController(
    IStoryRepository storyRepo,
    IStoryAnalyser storyAnalyser,
    IUploadService uploadService,
    ILogger<StoryController> logger) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<StoryFullDto>> CreateStory(CreateStoryDto dto)
    {
        // dto is auto validated
        var story = new Story
        { Title = dto.Title, Description = dto.Description };
        
        await storyRepo.AddStory(story);
        logger.LogInformation("Created new story {storyId}", story.StoryId);
        
        return CreatedAtAction(
            nameof(GetStory), new {storyId = story.StoryId},
            new StoryFullDto(
                story.StoryId,
                story.Title,
                story.Description,
                story.RootStoryActId));
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StoryMinimalDto>>> GetAllStories()
    {
        var stories = await storyRepo.GetAllStories();
        
        return Ok(stories.Select(story =>
            new StoryMinimalDto(story.StoryId, story.Title, story.Description)));
    }

    [HttpGet("{storyId:int}")]
    public async Task<ActionResult<StoryFullDto>> GetStory(int storyId)
    {
        var story = await storyRepo.FindStory(storyId, includeStoryActs: true);

        if (story == null)
            return StoryNotFound(storyId);
        
        var dto = new StoryFullDto(
            story.StoryId,
            story.Title,
            story.Description,
            story.RootStoryActId);

        return Ok(dto);
    }
    
    [Authorize]
    [HttpPatch("{storyId:int}")]  // PATCH for partial update
    public async Task<IActionResult> UpdateStory(int storyId, UpdateStoryDto dto)
    {
        var story = await storyRepo.FindStory(storyId);

        if (story == null)
            return StoryNotFound(storyId);
        
        // dto is auto validated
        if (dto.Title != null)
            story.Title = dto.Title;

        if (dto.Description != null)
            story.Description = dto.Description;

        if (dto.RootStoryActId != null)
        {
            var rootStoryActId = dto.RootStoryActId.Value;
            var storyAct = await storyRepo.FindStoryAct(rootStoryActId);
            if (storyAct == null)
                return StoryActNotFound(rootStoryActId);

            if (storyAct.StoryId != storyId)
                return InvalidActForStory(storyId, rootStoryActId);

            story.RootStoryActId = rootStoryActId;
        }

        await storyRepo.UpdateStory(story);
        logger.LogInformation("Updated story {storyId}", storyId);
        
        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }

    //[Authorize]
    [HttpGet("{storyId:int}/static-analysis")]
    public async Task<ActionResult<StaticAnalysisResultDto>> GetStaticAnalysis(int storyId)
    {
        var story = await storyRepo.FindStory(
            storyId, includeStoryActs: true, includeChoices: true);

        if (story == null)
            return StoryNotFound(storyId);

        var errors = storyAnalyser.Analyse(story);
        
        return Ok(new StaticAnalysisResultDto(storyId, errors.Count == 0, errors));
    }

    [Authorize]
    [HttpDelete("{storyId:int}")]
    public async Task<IActionResult> DeleteStory(int storyId)
    {
        var story = await storyRepo.FindStory(storyId);
        
        if (story == null)
            return StoryNotFound(storyId);
        
        await storyRepo.DeleteStory(story);
        logger.LogInformation("Deleted story {storyId}", storyId);
        
        return NoContent();
    }

    [Authorize]
    [HttpPost("{storyId:int}/story-acts")]
    public async Task<ActionResult<StoryActFullDto>> AddStoryAct(int storyId, CreateStoryActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = new StoryAct
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            StoryId = storyId };
        
        await storyRepo.AddStoryAct(storyAct);

        logger.LogInformation(
            "Added new story act {storyActId} to story {storyId}",
            storyAct.StoryActId, storyId);

        return CreatedAtAction(
            nameof(GetStoryAct),
            new {storyId, storyActId = storyAct.StoryActId},
            new StoryActFullDto(
                storyAct.StoryId,
                storyAct.StoryActId,
                storyAct.Title,
                storyAct.Description,
                storyAct.ImagePath,
                storyAct.Choices.Select(choice => new ChoiceDto(
                    choice.ChoiceId,
                    choice.Text,
                    choice.Statements)).ToList()));
    }

    [HttpGet("{storyId:int}/story-acts")]
    public async Task<ActionResult<IEnumerable<StoryActMinimalDto>>> GetAllStoryActs(int storyId)
    {
        var story = await storyRepo.FindStory(storyId, includeStoryActs: true);

        if (story == null)
            return StoryNotFound(storyId);

        return Ok(story.StoryActs.Select(act =>
            new StoryActMinimalDto(act.StoryActId, act.Title)));
    }

    [HttpGet("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<ActionResult<StoryActFullDto>> GetStoryAct(int storyId, int storyActId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        var dto = new StoryActFullDto(
            storyAct.StoryId,
            storyAct.StoryActId,
            storyAct.Title,
            storyAct.Description ?? string.Empty,
            storyAct.ImagePath,
            storyAct.Choices.Select(choice => new ChoiceDto(
                choice.ChoiceId,
                choice.Text,
                choice.Statements)).ToList());
        
        logger.LogInformation(
            "Successful GET story act {storyActId} for story {storyId}",
            storyActId, storyId);
        
        return Ok(dto);
    }

    [Authorize]
    [HttpPatch("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<IActionResult> UpdateStoryAct(
        int storyId,
        int storyActId,
        UpdateStoryActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);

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

    [Authorize]
    [HttpPatch("{storyId:int}/story-acts/{storyActId:int}/image")]
    // TODO: Return a DTO, and update method type to Task<ActionResult<NameOfDto>>
    public async Task<IActionResult> UploadImage(
        int storyId,
        int storyActId,
        IFormFile file)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);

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
    
    [Authorize]
    [HttpDelete("{storyId:int}/story-acts/{storyActId:int}")]
    public async Task<IActionResult> DeleteStoryAct(int storyId, int storyActId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        await storyRepo.DeleteStoryAct(storyAct);
        logger.LogInformation(
            "Deleted story act {storyActId} from story {storyId}", storyActId, storyId);

        return NoContent();
    }

    [Authorize]
    [HttpPost("{storyId:int}/story-acts/{storyActId:int}/choices")]
    public async Task<ActionResult<ChoiceDto>> AddChoice(
        int storyId,
        int storyActId,
        CreateChoiceDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        var choice = new Choice
        { Text = dto.Text, StoryAct = storyAct };
        
        await storyRepo.AddChoice(choice);
        
        return CreatedAtAction(
            nameof(GetChoice),
            new
            { storyId, storyActId, choiceId = choice.ChoiceId },
            new ChoiceDto(choice.ChoiceId, choice.Text, choice.Statements));
    }
    
    [HttpGet("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<ActionResult<ChoiceDto>> GetChoice(
        int storyId,
        int storyActId,
        int choiceId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.StoryActId != storyActId)
            return InvalidChoiceForAct(storyId, choice.StoryActId);

        return Ok(new ChoiceDto(
            choice.ChoiceId,
            choice.Text,
            choice.Statements));
    }
    
    [Authorize]
    [HttpPatch("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> UpdateChoice(
        int storyId,
        int storyActId,
        int choiceId,
        UpdateChoiceDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.StoryActId != storyActId)
            return InvalidChoiceForAct(storyId, choice.StoryActId);
        
        if (dto.Text != null)
            choice.Text = dto.Text;

        if (dto.Statements != null)
            choice.Statements = dto.Statements;
        
        await storyRepo.UpdateChoice(choice);
        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }
    
    [Authorize]
    [HttpDelete("{storyId:int}/story-acts/{storyActId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> DeleteChoice(
        int storyId,
        int storyActId,
        int choiceId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var storyAct = await storyRepo.FindStoryAct(storyActId, includeChoices: true);
        if (storyAct == null)
            return StoryActNotFound(storyActId);
        
        if (storyAct.StoryId != storyId)
            return InvalidActForStory(storyId, storyActId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.StoryActId != storyActId)
            return InvalidChoiceForAct(storyId, choice.StoryActId);
        
        await storyRepo.DeleteChoice(choice);
        return NoContent();
    }

    private NotFoundResult StoryNotFound(int storyId)
    {
        logger.LogWarning("Request for non-existent story {storyId}", storyId);
        return NotFound();
    }
    
    private NotFoundResult StoryActNotFound(int storyActId)
    {
        logger.LogWarning("Request for non-existent story act {storyActId}", storyActId);
        return NotFound();
    }
    
    private NotFoundResult ChoiceNotFound(int choiceId)
    {
        logger.LogWarning("Request for non-existent choice {choiceId}", choiceId);
        return NotFound();
    }

    private BadRequestResult InvalidActForStory(int storyId, int storyActId)
    {
        logger.LogWarning(
            "Story act {storyActId} is not part of story {storyId}",
            storyActId, storyId);
        return BadRequest();
    }
    
    private BadRequestResult InvalidChoiceForAct(int storyActId, int choiceId)
    {
        logger.LogWarning(
            "Choice {choiceId} is not part of story act {storyActId}",
            choiceId, storyActId);
        return BadRequest();
    }
}
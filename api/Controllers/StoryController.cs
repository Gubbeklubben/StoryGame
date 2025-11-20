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
                story.RootActId));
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
        var story = await storyRepo.FindStory(storyId, includeActs: true);

        if (story == null)
            return StoryNotFound(storyId);
        
        var dto = new StoryFullDto(
            story.StoryId,
            story.Title,
            story.Description,
            story.RootActId);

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

        if (dto.RootActId != null)
        {
            var rootActId = dto.RootActId.Value;
            var act = await storyRepo.FindAct(rootActId);
            if (act == null)
                return ActNotFound(rootActId);

            if (act.StoryId != storyId)
                return InvalidActForStory(storyId, rootActId);

            story.RootActId = rootActId;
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
            storyId, includeActs: true, includeChoices: true);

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
    [HttpPost("{storyId:int}/acts")]
    public async Task<ActionResult<ActFullDto>> AddAct(int storyId, CreateActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = new Act
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            StoryId = storyId };
        
        await storyRepo.AddAct(act);

        /* If story has no root, set this act as root. Probably best
         * implemented in a transaction together with adding the act,
         * but neither the repo, nor the controller, is the place for
         * such logic, so this will do, for the time being.
         */
        if (story.RootActId == 0)
        {
            story.RootActId = act.ActId;
            await storyRepo.UpdateStory(story);
        }

        logger.LogInformation(
            "Added new act {actId} to story {storyId}",
            act.ActId, storyId);

        return CreatedAtAction(
            nameof(GetAct),
            new {storyId, actId = act.ActId},
            new ActFullDto(
                act.StoryId,
                act.ActId,
                act.Title,
                act.Description,
                act.ImagePath,
                act.Choices.Select(choice => new ChoiceDto(
                    choice.ChoiceId,
                    choice.Text,
                    choice.Statements)).ToList()));
    }

    [HttpGet("{storyId:int}/acts")]
    public async Task<ActionResult<IEnumerable<ActMinimalDto>>> GetAllActs(int storyId)
    {
        var story = await storyRepo.FindStory(storyId, includeActs: true);

        if (story == null)
            return StoryNotFound(storyId);

        return Ok(story.Acts.Select(act =>
            new ActMinimalDto(act.ActId, act.Title)));
    }

    [HttpGet("{storyId:int}/acts/{actId:int}")]
    public async Task<ActionResult<ActFullDto>> GetAct(int storyId, int actId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId, includeChoices: true);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        var dto = new ActFullDto(
            act.StoryId,
            act.ActId,
            act.Title,
            act.Description ?? string.Empty,
            act.ImagePath,
            act.Choices.Select(choice => new ChoiceDto(
                choice.ChoiceId,
                choice.Text,
                choice.Statements)).ToList());
        
        logger.LogInformation(
            "Successful GET act {actId} for story {storyId}",
            actId, storyId);
        
        return Ok(dto);
    }

    [Authorize]
    [HttpPatch("{storyId:int}/acts/{actId:int}")]
    public async Task<IActionResult> UpdateAct(
        int storyId,
        int actId,
        UpdateActDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);

        if (dto.Title != null)
            act.Title = dto.Title;
        
        if (dto.Description != null)
            act.Description = dto.Description;

        await storyRepo.UpdateAct(act);
        logger.LogInformation(
            "Updated act {actId} for story{storyId}", actId, storyId);

        // What to return depends on the needs of the client
        // 200 with content also appropriate
        return NoContent();
    }

    [Authorize]
    [HttpPatch("{storyId:int}/acts/{actId:int}/image")]
    // TODO: Return a DTO, and update method type to Task<ActionResult<NameOfDto>>
    public async Task<IActionResult> UploadImage(
        int storyId,
        int actId,
        IFormFile file)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);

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
        act.ImagePath = fileUrl;
        await storyRepo.UpdateAct(act);
        
        return Ok(new { filePath = fileUrl });
    }
    
    [Authorize]
    [HttpDelete("{storyId:int}/acts/{actId:int}")]
    public async Task<IActionResult> DeleteAct(int storyId, int actId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        await storyRepo.DeleteAct(act);
        logger.LogInformation(
            "Deleted act {actId} from story {storyId}", actId, storyId);

        return NoContent();
    }

    [Authorize]
    [HttpPost("{storyId:int}/acts/{actId:int}/choices")]
    public async Task<ActionResult<ChoiceDto>> AddChoice(
        int storyId,
        int actId,
        CreateChoiceDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId, includeChoices: true);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        var choice = new Choice
        { Text = dto.Text, Act = act };
        
        await storyRepo.AddChoice(choice);
        
        return CreatedAtAction(
            nameof(GetChoice),
            new
            { storyId,
                ActId = actId, choiceId = choice.ChoiceId },
            new ChoiceDto(choice.ChoiceId, choice.Text, choice.Statements));
    }
    
    [HttpGet("{storyId:int}/acts/{actId:int}/choices/{choiceId:int}")]
    public async Task<ActionResult<ChoiceDto>> GetChoice(
        int storyId,
        int actId,
        int choiceId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId, includeChoices: true);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.ActId != actId)
            return InvalidChoiceForAct(storyId, choice.ActId);

        return Ok(new ChoiceDto(
            choice.ChoiceId,
            choice.Text,
            choice.Statements));
    }
    
    [Authorize]
    [HttpPatch("{storyId:int}/acts/{actId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> UpdateChoice(
        int storyId,
        int actId,
        int choiceId,
        UpdateChoiceDto dto)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId, includeChoices: true);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.ActId != actId)
            return InvalidChoiceForAct(storyId, choice.ActId);
        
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
    [HttpDelete("{storyId:int}/acts/{actId:int}/choices/{choiceId:int}")]
    public async Task<IActionResult> DeleteChoice(
        int storyId,
        int actId,
        int choiceId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        var act = await storyRepo.FindAct(actId, includeChoices: true);
        if (act == null)
            return ActNotFound(actId);
        
        if (act.StoryId != storyId)
            return InvalidActForStory(storyId, actId);
        
        var choice = await storyRepo.FindChoice(choiceId);
        if (choice == null)
            return ChoiceNotFound(choiceId);
        
        if (choice.ActId != actId)
            return InvalidChoiceForAct(storyId, choice.ActId);
        
        await storyRepo.DeleteChoice(choice);
        return NoContent();
    }

    private NotFoundResult StoryNotFound(int storyId)
    {
        logger.LogWarning("Request for non-existent story {storyId}", storyId);
        return NotFound();
    }
    
    private NotFoundResult ActNotFound(int actId)
    {
        logger.LogWarning("Request for non-existent act {actId}", actId);
        return NotFound();
    }
    
    private NotFoundResult ChoiceNotFound(int choiceId)
    {
        logger.LogWarning("Request for non-existent choice {choiceId}", choiceId);
        return NotFound();
    }

    private BadRequestResult InvalidActForStory(int storyId, int actId)
    {
        logger.LogWarning(
            "Act {actId} is not part of story {storyId}",
            actId, storyId);
        return BadRequest();
    }
    
    private BadRequestResult InvalidChoiceForAct(int actId, int choiceId)
    {
        logger.LogWarning(
            "Choice {choiceId} is not part of act {actId}",
            choiceId, actId);
        return BadRequest();
    }
}
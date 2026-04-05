using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class PollController : ControllerBase
{
    private readonly PollService _pollService;
    private readonly IWebHostEnvironment _environment;

    public PollController(PollService pollService, IWebHostEnvironment environment)
    {
        _pollService = pollService;
        _environment = environment;
    }

    [HttpPut("set-result-visibility")]
    public async Task<IActionResult> SetResultVisibility([FromBody] SetResultVisibilityRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _pollService.SetResultVisibility(request);

            if (result.Status == 1)
                return Ok(ApiResponse<VoteResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<VoteResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<VoteResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Result visibility could not be updated.");
        }
    }

    [HttpPut("set-status")]
    public async Task<IActionResult> SetPollStatus([FromBody] SetPollStatusRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _pollService.SetPollStatus(request);

            if (result.Status == 1)
                return Ok(ApiResponse<VoteResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<VoteResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<VoteResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Poll status could not be updated.");
        }
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreatePoll([FromBody] CreatePollRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<CreatePollResponse?>.Err("Request body is required."));

        try
        {
            var result = await _pollService.CreatePoll(request);

            if (result.Status == 1)
                return Ok(ApiResponse<CreatePollResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<CreatePollResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<CreatePollResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex);
        }
    }

    [HttpPost("add-option")]
    public async Task<IActionResult> AddOption([FromBody] AddOptionRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<AddOptionResponse?>.Err("Request body is required."));

        try
        {
            var result = await _pollService.AddOption(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AddOptionResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<AddOptionResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AddOptionResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Option could not be added.");
        }
    }

    [HttpPost("vote")]
    public async Task<IActionResult> Vote([FromBody] VoteRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<VoteResponse?>.Err("Request body is required."));

        try
        {
            var result = await _pollService.Vote(request);

            if (result.Status == 1)
                return Ok(ApiResponse<VoteResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<VoteResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<VoteResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Vote could not be submitted.");
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllPolls([FromQuery] int userId = 0)
    {
        try
        {
            var polls = await _pollService.GetAllPolls(userId);
            return Ok(ApiResponse<IEnumerable<PollDto>>.Ok(polls, "Polls fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Polls could not be fetched.");
        }
    }

    [HttpGet("by-admin")]
    public async Task<IActionResult> GetAllPollsByAdmin([FromQuery] int adminId)
    {
        if (adminId <= 0)
            return BadRequest(ApiResponse<object?>.Err("Valid adminId is required."));

        try
        {
            var polls = await _pollService.GetAllPollsByAdmin(adminId);
            return Ok(ApiResponse<IEnumerable<PollDto>>.Ok(polls, "Polls fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Polls could not be fetched.");
        }
    }

    [HttpGet("recent-votes")]
    public async Task<IActionResult> GetRecentVotes()
    {
        try
        {
            var results = await _pollService.GetRecentVotes();
            var list = results.ToList();

            if (list.Count == 0)
                return NotFound(ApiResponse<object?>.Err("No recent votes found."));

            return Ok(ApiResponse<List<RecentVoteRow>>.Ok(list, "Recent votes fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Recent votes could not be fetched.");
        }
    }

    [HttpGet("trending")]
    public async Task<IActionResult> GetTrendingPoll()
    {
        try
        {
            var result = await _pollService.GetTrendingPoll();

            if (result is null)
                return NotFound(ApiResponse<object?>.Err("No trending poll found."));

            return Ok(ApiResponse<TrendingPollResponse>.Ok(result, "Trending poll fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Trending poll could not be fetched.");
        }
    }

    [HttpDelete("{pollId:int}")]
    public async Task<IActionResult> DeletePoll(int pollId, [FromQuery] int adminId)
    {
        if (pollId <= 0 || adminId <= 0)
            return BadRequest(ApiResponse<object?>.Err("Valid pollId and adminId are required."));
        try
        {
            var result = await _pollService.DeletePoll(new DeletePollRequest { PollId = pollId, AdminId = adminId });
            return result.Status == 1
                ? Ok(ApiResponse<VoteResponse>.Ok(result, result.Message))
                : BadRequest(ApiResponse<VoteResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Poll could not be deleted.");
        }
    }

    [HttpGet("{pollId:int}/results")]
    public async Task<IActionResult> GetPollResults(int pollId)
    {
        if (pollId <= 0)
            return BadRequest(ApiResponse<object?>.Err("Invalid poll ID."));

        try
        {
            var results = await _pollService.GetPollResults(pollId);
            var list = results.ToList();
            return Ok(ApiResponse<List<PollResultOption>>.Ok(list, "Poll results fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, "Poll results could not be fetched.");
        }
    }

    private IActionResult SqlExceptionResponse(SqlException ex, string? genericFailureMessage = null)
    {
        var isInfrastructure = ex.Number is 2 or -2 or 53 or 4060 or 18456;
        var status = isInfrastructure
            ? StatusCodes.Status503ServiceUnavailable
            : StatusCodes.Status400BadRequest;

        var message = _environment.IsDevelopment()
            ? ex.Message
            : isInfrastructure
                ? "Database is unavailable or misconfigured. Confirm SQL Server is running and the connection string is correct."
                : genericFailureMessage ?? "Poll could not be created.";

        return StatusCode(status, ApiResponse<object?>.Err(message));
    }
}

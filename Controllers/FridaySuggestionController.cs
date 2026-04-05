using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/friday-suggestion")]
public class FridaySuggestionController : ControllerBase
{
    private readonly FridaySuggestionService _service;
    private readonly IWebHostEnvironment _environment;

    public FridaySuggestionController(FridaySuggestionService service, IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
    }

    // Admin: create topic (no restriction on count)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFridaySuggestionRequest? request)
    {
        if (request is null) return BadRequest(ApiResponse<object?>.Err("Request body is required."));
        try
        {
            var result = await _service.Create(request);
            return result.Status == 1
                ? Ok(ApiResponse<FridaySuggestionStatusRow>.Ok(result, result.Message))
                : BadRequest(ApiResponse<FridaySuggestionStatusRow>.Err(result.Message, result));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // Admin: get ALL topics (active + inactive) with anonymous suggestions
    [HttpGet("by-admin")]
    public async Task<IActionResult> GetByAdmin([FromQuery] int adminId)
    {
        if (adminId <= 0) return BadRequest(ApiResponse<object?>.Err("Valid adminId is required."));
        try
        {
            var result = await _service.GetByAdmin(adminId);
            return Ok(ApiResponse<List<FridaySuggestionDto>>.Ok(result, "Fetched successfully."));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // Admin: toggle topic status (active ↔ inactive)
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, [FromBody] SetFridaySuggestionStatusRequest? request)
    {
        if (request is null) return BadRequest(ApiResponse<object?>.Err("Request body is required."));
        try
        {
            var result = await _service.SetStatus(id, request.AdminId, request.IsActive);
            return result.Status == 1
                ? Ok(ApiResponse<FridaySuggestionStatusRow>.Ok(result, result.Message))
                : NotFound(ApiResponse<FridaySuggestionStatusRow>.Err(result.Message, result));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // Admin: delete topic
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] int adminId)
    {
        try
        {
            var result = await _service.Delete(id, adminId);
            return result.Status == 1
                ? Ok(ApiResponse<FridaySuggestionStatusRow>.Ok(result, result.Message))
                : NotFound(ApiResponse<FridaySuggestionStatusRow>.Err(result.Message, result));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // User: get all active topics for their admin
    [HttpGet("active")]
    public async Task<IActionResult> GetActive([FromQuery] int userId)
    {
        if (userId <= 0) return BadRequest(ApiResponse<object?>.Err("Valid userId is required."));
        try
        {
            var result = await _service.GetActiveForUser(userId);
            return Ok(ApiResponse<List<FridaySuggestionTopicDto>>.Ok(result, "Fetched successfully."));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // User: submit suggestion (enforced one per user per topic)
    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id, [FromBody] SubmitFridaySuggestionRequest? request)
    {
        if (request is null) return BadRequest(ApiResponse<object?>.Err("Request body is required."));
        request.FridaySuggestionId = id;
        try
        {
            var result = await _service.Submit(request);
            return result.Status == 1
                ? Ok(ApiResponse<FridaySuggestionStatusRow>.Ok(result, result.Message))
                : BadRequest(ApiResponse<FridaySuggestionStatusRow>.Err(result.Message, result));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    // User: check own submission for a specific topic
    [HttpGet("{id:int}/my-submission")]
    public async Task<IActionResult> GetMySubmission(int id, [FromQuery] int userId)
    {
        if (userId <= 0) return BadRequest(ApiResponse<object?>.Err("Valid userId is required."));
        try
        {
            var result = await _service.GetMySubmission(id, userId);
            return Ok(ApiResponse<MyFridaySuggestionDto>.Ok(result, "Fetched successfully."));
        }
        catch (SqlException ex) { return SqlErr(ex); }
    }

    private IActionResult SqlErr(SqlException ex)
    {
        var msg = _environment.IsDevelopment() ? ex.Message : "An error occurred.";
        return StatusCode(400, ApiResponse<object?>.Err(msg));
    }
}

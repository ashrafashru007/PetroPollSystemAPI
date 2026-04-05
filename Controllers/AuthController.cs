using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly IWebHostEnvironment _environment;

    public AuthController(AuthService authService, IWebHostEnvironment environment)
    {
        _authService = authService;
        _environment = environment;
    }

    private static bool IsStrongPassword(string password) =>
        password.Length >= 8 &&
        password.Any(char.IsUpper) &&
        password.Any(char.IsLower) &&
        password.Any(char.IsDigit) &&
        password.Any(c => !char.IsLetterOrDigit(c));

    private static readonly string PasswordPolicyMessage =
        "Password must be at least 8 characters and include one uppercase letter, one lowercase letter, one number, and one special character.";

    [HttpPost("login-user")]
    public async Task<IActionResult> LoginUser([FromBody] LoginRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<AuthResponse?>.Err("Request body is required."));

        try
        {
            var result = await _authService.LoginUser(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            return Unauthorized(ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterAdminRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        if (!IsStrongPassword(request.Password))
            return BadRequest(ApiResponse<object?>.Err(PasswordPolicyMessage));

        try
        {
            var result = await _authService.RegisterAdmin(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return Conflict(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: true);
        }
    }

    [HttpPost("register-user")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<AuthResponse?>.Err("Request body is required."));

        try
        {
            var result = await _authService.RegisterUser(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return Conflict(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: true);
        }
    }

    [HttpPut("verify-otp-reset-password")]
    public async Task<IActionResult> VerifyOtpAndResetPassword([FromBody] VerifyOtpResetPasswordRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _authService.VerifyOtpAndResetPassword(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpPost("generate-otp")]
    public async Task<IActionResult> GenerateOtp([FromBody] GenerateOtpRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _authService.GenerateOtp(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpPut("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        if (!IsStrongPassword(request.NewPassword))
            return BadRequest(ApiResponse<object?>.Err(PasswordPolicyMessage));

        try
        {
            var result = await _authService.ForgotPassword(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpPut("set-password-first-time")]
    public async Task<IActionResult> SetPasswordFirstTime([FromBody] SetPasswordFirstTimeRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        if (!IsStrongPassword(request.NewPassword))
            return BadRequest(ApiResponse<object?>.Err(PasswordPolicyMessage));

        try
        {
            var result = await _authService.SetPasswordFirstTime(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        if (!IsStrongPassword(request.NewPassword))
            return BadRequest(ApiResponse<object?>.Err(PasswordPolicyMessage));

        try
        {
            var result = await _authService.ChangePassword(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return BadRequest(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpDelete("delete-admin")]
    public async Task<IActionResult> DeleteAdmin([FromBody] DeleteAdminRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _authService.DeleteAdmin(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsersByAdmin([FromQuery] int adminId)
    {
        if (adminId <= 0)
            return BadRequest(ApiResponse<object?>.Err("Valid adminId is required."));

        try
        {
            var users = await _authService.GetUsersByAdmin(adminId);
            return Ok(ApiResponse<IEnumerable<UserRow>>.Ok(users, "Users fetched successfully."));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    [HttpDelete("delete-user")]
    public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest? request)
    {
        if (request is null)
            return BadRequest(ApiResponse<object?>.Err("Request body is required."));

        try
        {
            var result = await _authService.DeleteUser(request);

            if (result.Status == 1)
                return Ok(ApiResponse<AuthResponse>.Ok(result, result.Message));

            if (result.Status == 0)
                return NotFound(ApiResponse<AuthResponse>.Err(result.Message, result));

            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<AuthResponse>.Err(result.Message, result));
        }
        catch (SqlException ex)
        {
            return SqlExceptionResponse(ex, registerFlow: false);
        }
    }

    private IActionResult SqlExceptionResponse(SqlException ex, bool registerFlow)
    {
        var isInfrastructure = ex.Number is 2 or -2 or 53 or 4060 or 18456;
        var isFkViolation = ex.Number is 547;
        var isDuplicateKey = ex.Number is 2627 or 2601;

        var status = isInfrastructure
            ? StatusCodes.Status503ServiceUnavailable
            : isFkViolation
                ? StatusCodes.Status409Conflict
                : registerFlow && isDuplicateKey
                    ? StatusCodes.Status409Conflict
                    : StatusCodes.Status400BadRequest;

        var message = isInfrastructure
            ? "Database is unavailable or misconfigured. Confirm SQL Server is running and the connection string is correct."
            : isFkViolation
                ? "Cannot delete this user because they have existing votes. All polls must be completed before a user can be deleted."
                : _environment.IsDevelopment()
                    ? ex.Message
                    : registerFlow && isDuplicateKey
                        ? "An account with this email already exists."
                        : registerFlow
                            ? "Registration could not be completed."
                            : "Request could not be completed.";

        return StatusCode(status, ApiResponse<AuthResponse?>.Err(message));
    }
}

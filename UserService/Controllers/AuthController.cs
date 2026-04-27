using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _repo;
    private readonly JwtService _jwt;
    private readonly ILogger<AuthController> _logger;
    private readonly IEmailClient _emailClient;

    public AuthController(IUserRepository repo, JwtService jwt, ILogger<AuthController> logger, IEmailClient emailClient)
    {
        _repo = repo;
        _jwt = jwt;
        _logger = logger;
        _emailClient = emailClient;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        _logger.LogInformation("Attempting to register user: {Email}", req.Email);

        if (await _repo.EmailExistsAsync(req.Email))
        {
            _logger.LogWarning("Registration failed. Email already exists: {Email}", req.Email);
            return BadRequest("Email already exists.");
        }

        var user = await _repo.CreateUserAsync(req.Name, req.Email, req.Password, "Passenger");
        _ = _emailClient.SendWelcomeAsync(req.Name!, req.Email!);
        _logger.LogInformation("User successfully registered: {Email}", req.Email);
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        _logger.LogInformation("Login attempt for email: {Email}", req.Email);

        var user = await _repo.GetByCredentialsAsync(req.Email, req.Password);
        if (user == null)
        {
            _logger.LogWarning("Login failed for email: {Email}", req.Email);
            return Unauthorized();
        }

        var token = _jwt.GenerateToken(user);
        _logger.LogInformation("User logged in successfully: {Email}", req.Email);
        return Ok(new { token, role = user.Role });
    }

    [HttpPost("registerAdmin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RegisterAdmin(RegisterRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        _logger.LogInformation("Attempting to register Admin: {Email}", req.Email);

        if (await _repo.EmailExistsAsync(req.Email))
        {
            _logger.LogWarning("Registration failed. Email already exists: {Email}", req.Email);
            return BadRequest("Email already exists.");
        }

        var user = await _repo.CreateUserAsync(req.Name, req.Email, req.Password, "Admin");
        _logger.LogInformation("Admin successfully registered: {Email}", req.Email);
        return Ok(user);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var email = User.Identity!.Name;
        var user = _repo.GetByEmail(email!);
        return Ok(new { user!.Name, user.Email, user.Role });
    }
}

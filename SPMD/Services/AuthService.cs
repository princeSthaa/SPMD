using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using BCrypt.Net;

namespace SPMD.Services
{
    public class AuthService
    {
        private readonly UserService _userService;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public AuthService(UserService userService, IConfiguration configuration, AppDbContext context, IEmailService emailService)
        {
            _userService = userService;
            _configuration = configuration;
            _context = context;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userService.GetByEmailAsync(loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return null;
            }

            if (!user.IsActive)
            {
                // In a real app we might throw a specific exception or return a different result, 
                // but for now we'll just return null if they are not verified/active.
                return null;
            }

            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.Name.ToString()
            };
        }

        public async Task<User?> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _userService.GetByEmailAsync(registerDto.Email);
            if (existingUser != null) return null;

            var targetRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == (RoleName)registerDto.RoleId);
            if (targetRole == null) return null;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                string otpCode = "1234";
                var user = new User
                {
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                    Email = registerDto.Email,
                    RoleId = targetRole.RoleId,
                    Gender = registerDto.Gender,
                    TenantId = 1,
                    IsActive = true, // Directly active without requiring email verification for now
                    VerificationCode = otpCode,
                    VerificationCodeExpiry = DateTime.UtcNow.AddHours(24),
                    RequiresPasswordChange = false // Password change after first login bypassed for now
                };

                await _userService.CreateAsync(user);

                // Generate Prefixed Hospital ID
                string prefix = targetRole.Name switch
                {
                    RoleName.Patient => "P-",
                    RoleName.Pharmacist => "PH-",
                    RoleName.Doctor => "D-",
                    RoleName.Admin => "A-",
                    RoleName.SuperAdmin => "SA-",
                    _ => "U-"
                };
                user.HospitalId = $"{prefix}{user.UserId:D3}";

                // Create the corresponding profile
                switch ((RoleName)registerDto.RoleId)
                {
                    case RoleName.Doctor:
                        _context.Doctors.Add(new Doctor 
                        { 
                            UserId = user.UserId, 
                            FirstName = registerDto.FirstName, 
                            LastName = registerDto.LastName,
                            BirthDate = registerDto.BirthDate,
                            HospitalEmployeeNumber = registerDto.HospitalEmployeeNumber,
                            Contact = registerDto.PhoneNumber
                        });
                        break;
                    case RoleName.Pharmacist:
                        _context.Pharmacists.Add(new Pharmacist 
                        { 
                            UserId = user.UserId, 
                            FirstName = registerDto.FirstName, 
                            LastName = registerDto.LastName,
                            BirthDate = registerDto.BirthDate,
                            HospitalEmployeeNumber = registerDto.HospitalEmployeeNumber,
                            Phone = registerDto.PhoneNumber
                        });
                        break;
                    case RoleName.Patient:
                        _context.Patients.Add(new Patient 
                        { 
                            UserId = user.UserId, 
                            FirstName = registerDto.FirstName, 
                            LastName = registerDto.LastName,
                            BirthDate = registerDto.BirthDate,
                            HealthId = registerDto.HealthId,
                            Phone = registerDto.PhoneNumber,
                            Email = registerDto.Email,
                            Gender = registerDto.Gender
                        });
                        break;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return user;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return null;
            }
        }

        public async Task<bool> SendVerificationCodeAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            string otpCode = "1234";
            user.VerificationCode = otpCode;
            user.VerificationCodeExpiry = DateTime.UtcNow.AddHours(24);
            
            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Verify your PMD Account",
                    $"<h2>Welcome to PMD!</h2><p>Your verification code is: <strong>{otpCode}</strong></p><p>This code is valid for 24 hours.</p>"
                );
            }
            catch
            {
                // Email sending bypassed / suppressed if SMTP is not configured
            }

            return true;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? "a_very_long_and_secure_secret_key_at_least_32_chars");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role.Name.ToString()),
                    new Claim("TenantId", (user.TenantId > 0 ? user.TenantId : 1).ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Auth.DTOs;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken);

public class RefreshTokenCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IJwtTokenService _tokenService;

    public RefreshTokenCommandHandler(IAppDbContext context, IJwtTokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<AuthResultDto> Handle(RefreshTokenCommand command, CancellationToken cancellationToken = default)
    {
        var existingToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(rt => rt.Token == command.RefreshToken, cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        existingToken.RevokedAt = DateTime.UtcNow;

        var newAccessToken = _tokenService.GenerateAccessToken(existingToken.User);
        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            Token = newRefreshTokenValue,
            UserId = existingToken.UserId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = _tokenService.GetRefreshTokenExpiration()
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResultDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresAt = _tokenService.GetAccessTokenExpiration()
        };
    }
}

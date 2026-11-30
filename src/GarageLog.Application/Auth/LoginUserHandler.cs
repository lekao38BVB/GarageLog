using GarageLog.Application.Abstractions;
using GarageLog.Application.Common;
using GarageLog.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Auth
{
    public sealed class LoginUserHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator)
    : IRequestHandler<LoginRequest, AccessTokenResponse>
    {
        public async Task<AccessTokenResponse> HandleAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            var user = await users.GetByEmailAsync(
                request.Email,
                cancellationToken);

            if (user is null ||
                !passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            return tokenGenerator.GenerateToken(user);
        }
    }
}

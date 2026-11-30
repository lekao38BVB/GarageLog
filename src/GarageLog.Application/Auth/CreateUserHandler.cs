using GarageLog.Application.Abstractions;
using GarageLog.Application.Common;
using GarageLog.Domain;
using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Auth
{
    public sealed class CreateUserHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator)
    : IRequestHandler<CreateUserRequest, CreateUserResponse>
    {
        public async Task<CreateUserResponse> HandleAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            var user = await users.GetByEmailAsync(request.Email, cancellationToken);

            if (user is not null)
            {
                throw new DomainException("User with the given email already exists.");
            }

            var hashedPassword = passwordHasher.Hash(request.Password);
            var newUser = User.Create(Guid.NewGuid(), request.Email, hashedPassword);
            await users.AddAsync(newUser, cancellationToken);
            return new CreateUserResponse(newUser.Email);
        }
    }
}

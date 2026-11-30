using GarageLog.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Auth
{
    public sealed record CreateUserRequest(string Email, string Password) : IRequest<CreateUserResponse>;
    public sealed record CreateUserResponse(string Email)
    {
        public string Message = $"User {Email} was successfully created!";
    }
}

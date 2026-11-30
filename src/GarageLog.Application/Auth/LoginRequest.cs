using GarageLog.Application.Abstractions;
using GarageLog.Application.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Auth
{
    public sealed record LoginRequest(string Email,string Password) : IRequest<AccessTokenResponse>;
    public sealed record AccessTokenResponse(string AccessToken, DateTimeOffset ExpiresAt);
}

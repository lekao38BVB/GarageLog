using GarageLog.Application.Auth;
using GarageLog.Application.Contracts;
using GarageLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Application.Common
{
    public interface IJwtTokenGenerator
    {
        AccessTokenResponse GenerateToken(User user);
    }
}

using GarageLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageLog.Domain.Abstractions
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task AddAsync(User user, CancellationToken cancellationToken = default);
    }   

}

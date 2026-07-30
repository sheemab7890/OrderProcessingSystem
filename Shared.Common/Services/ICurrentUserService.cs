using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Common.Services
{
    public interface ICurrentUserService
    {
        int UserId { get; }

        string Role { get; }
    }
}

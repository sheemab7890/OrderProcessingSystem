using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Common.Services
{
    public class CurrentUserService
     : ICurrentUserService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public CurrentUserService(
            IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public int UserId
        {
            get
            {
                var value =
                    _contextAccessor.HttpContext!
                    .Request.Headers["X-User-Id"];

                return int.Parse(value!);
            }
        }

        public string Role
        {
            get
            {
                return _contextAccessor.HttpContext!
                    .Request.Headers["X-Role"]!;
            }
        }
    }
}

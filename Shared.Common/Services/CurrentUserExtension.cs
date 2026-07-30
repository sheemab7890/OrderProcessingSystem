using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Common.Services
{
    public static class CurrentUserExtension
    {
        public static IServiceCollection
            AddCurrentUser(
                this IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddScoped<
                ICurrentUserService,
                CurrentUserService>();

            return services;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Service
{
    public class ServiceResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }
    }
}

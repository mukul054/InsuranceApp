using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Model
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

    }
}

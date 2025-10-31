using Microsoft.AspNetCore.Http;
using MISA.Salary.Fresher.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MISA.Core.Exceptions
{
    /// <summary>
    /// Lớp middleware xử lý ngoại lệ Validate
    /// </summary>
    public class ValidateExceptionMiddware
    {
        private readonly RequestDelegate _next;
        public ValidateExceptionMiddware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(ValidateException ex)
            {
                context.Response.StatusCode = 400;
                // Tạo json trả về client:
                var res = new
                {
                    DevMsg = "Lỗi Validate",
                    UserMsg = ex.Message
                };
                // Chuyển đổi thành JSON:
                var resJson = System.Text.Json.JsonSerializer.Serialize(res);
                await context.Response.WriteAsync(resJson);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync(ex.Message);
            }
        }
    }
}

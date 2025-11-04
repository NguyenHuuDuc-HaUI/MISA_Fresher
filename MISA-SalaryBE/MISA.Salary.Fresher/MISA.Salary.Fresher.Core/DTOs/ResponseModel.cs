namespace MISA.Salary.Fresher.Core.DTOs
{
    /// <summary>
    /// Mẫu response chung cho API/service
    /// CreatedBy: NHDUC (04/11/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResponseModel<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static ResponseModel<T> Ok(T data, string? message = null)
            => new ResponseModel<T> { Success = true, Data = data, Message = message };

        public static ResponseModel<T> Fail(string message)
            => new ResponseModel<T> { Success = false, Message = message };
    }
}
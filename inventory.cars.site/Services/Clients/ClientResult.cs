// @ClaudeCode: touch here - result returned by catalog clients (mirrors future API responses)
namespace inventory.cars.site.Services.Clients
{
    public class ClientResult
    {
        public bool Succeeded { get; init; }
        public string? Error { get; init; }

        /// <summary>Form field the error belongs to; null for a general error.</summary>
        public string? Field { get; init; }

        public static ClientResult Ok() => new() { Succeeded = true };

        public static ClientResult Fail(string error, string? field = null) => new() { Error = error, Field = field };
    }

    public class ClientResult<T> : ClientResult
    {
        public T? Value { get; init; }

        public static ClientResult<T> Ok(T value) => new() { Succeeded = true, Value = value };

        public static new ClientResult<T> Fail(string error, string? field = null) => new() { Error = error, Field = field };
    }

    public static class ClientResultExtensions
    {
        /// <summary>Copies a failed client result into ModelState so the form shows it.</summary>
        public static void AddClientError(this Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary modelState, ClientResult result)
        {
            modelState.AddModelError(result.Field ?? string.Empty, result.Error ?? "No se pudo guardar.");
        }
    }
}

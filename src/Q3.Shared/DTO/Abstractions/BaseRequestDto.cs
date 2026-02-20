using Microsoft.AspNetCore.Http;

using System.Security.Claims;
using System.Text.Json.Serialization;

namespace WC.Shared.DTO.Abstractions
{
    public abstract class BaseRequestDto
    {
        protected BaseRequestDto(IHttpContextAccessor httpContextAccessor)
        {
            CreatedBy = httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ModifiededBy = httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        [JsonIgnore]
        public string? CreatedBy { get; set; }
        [JsonIgnore]
        public string? ModifiededBy { get; set; }
    }
}

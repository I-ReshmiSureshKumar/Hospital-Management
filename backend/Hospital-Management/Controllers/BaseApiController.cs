using Duende.IdentityModel;
using Hospital_Management.Models.common;
using HospitalManagement.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Hospital_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {

        public bool IsAuthenticated
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UserId))
                {
                    return false;
                }

                return true;
            }
        }

        public string UserId
        {
            get
            {
                return User?.Claims?.FirstOrDefault(c => c.Type == JwtClaimTypes.Subject)?.Value ?? string.Empty;
            }
        }

        public string UserRole
        {
            get
            {
                string userRole = "";
                var claims = User.Claims;
                if (claims != null)
                {
                    foreach (Claim claim in claims)
                    {
                        if (claim.Type == JwtClaimTypes.Role)
                        {
                            userRole = claim.Value;
                        }
                    }
                }
                return userRole;
            }
        }

        [NonAction]
        public IActionResult HttpResult<T>(ResultModel<T> result) where T : struct
        {
            var resultViewModel = new ResultModelView<T>
            {
                Success = result.Success,
                Data = result.Data,
                Messages = result.Messages
            };

            return ResolveRequest(resultViewModel);
        }


        [NonAction]
        public IActionResult ResolveRequest<T>(ResultModelView<T> result)
        {
            if (result == null || result.IsException == true)
            {
                return InternalServerError();
            }

            if (result.Success != true)
            {
                return StatusCode(StatusCodes.Status409Conflict, result?.Messages);
            }

            return StatusCode(StatusCodes.Status200OK, result);
        }

        [NonAction]
        public IActionResult InternalServerError(List<string>? message = null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, message ?? new() { "Something went wrong" });
        }
    }
}

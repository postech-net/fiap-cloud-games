using FiapCloudGames.Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Results;

public static class ResultActionResult
{
    public static ActionResult<T> ToFailure<T>(ControllerBase controller, Result<T> result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("O resultado precisa representar uma falha.");

        var error = result.Error!;
        var response = new { code = error.Code, message = error.Message };

        return error.Code switch
        {
            "conflict" => controller.Conflict(response),
            "not_found" => controller.NotFound(response),
            "unauthorized" => controller.Unauthorized(response),
            "internal_error" => controller.StatusCode(StatusCodes.Status500InternalServerError, response),
            _ => controller.BadRequest(response)
        };
    }
}

using Core.Data.Remote.DTO;
using Core.Util.Api;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Core.Util.Mock;

internal static class MockAuthenticationHttpMessageHandler
{
    internal static async Task<HttpResponseMessage> Login(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            Dictionary<string, string> formData = await ApiMockClientFactory.ReadFormDataAsync(
                request,
                cancellationToken
            );

            string? email = formData.GetValueOrDefault("email");
            string? password = formData.GetValueOrDefault("password");

            string? jsonResponse = null;
            HttpStatusCode code;

            if (email == MockData.CORRECT_EMAIL
                && password == MockData.CORRECT_PASSWORD)
            {
                UserDTO user = MockData.UserDTO with { Email = email };
                ApiResponse<LoginResponseDTO> response = new()
                {
                    Data = new LoginResponseDTO
                    {
                        User = user,
                        Token = MockData.TOKEN
                    }
                };

                jsonResponse = JsonSerializer.Serialize(response);
                code = HttpStatusCode.OK;

                (new MockCryptoService()).ProtectAndSave(
                    data: MockData.TOKEN,
                    fileName: MockData.TOKEN_FILENAME
                );
            }
            else
            {
                ApiResponse<LoginResponseDTO> response = new()
                {
                    Data = new LoginResponseDTO { User = UserDTO.Empty(), Token = "" },
                };

                jsonResponse = JsonSerializer.Serialize(response);
                code = HttpStatusCode.Unauthorized;
            }

            var responseMessage = new HttpResponseMessage(code)
            {
                Content = new StringContent(
                    jsonResponse,
                    Encoding.UTF8,
                    new MediaTypeHeaderValue("application/json")
                ),
            };

            return responseMessage;
        }
        catch
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }
    }

    internal static async Task<HttpResponseMessage> Register(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            Dictionary<string, string> formData = await ApiMockClientFactory.ReadFormDataAsync(
                request,
                cancellationToken
            );

            string? name = formData.GetValueOrDefault("name");
            string? email = formData.GetValueOrDefault("email");
            string? password = formData.GetValueOrDefault("password");
            string? passwordConfirmation = formData.GetValueOrDefault("password_confirmation");

            if (
                string.IsNullOrEmpty(name)
                || string.IsNullOrEmpty(email)
                || string.IsNullOrEmpty(password)
                || string.IsNullOrEmpty(passwordConfirmation)
            )
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

            string? jsonResponse = JsonSerializer.Serialize(
                MockData.RegisterResponse(
                    fullName: name,
                    email: email,
                    password: password,
                    passwordConfirmation: passwordConfirmation
                )
            );

            var responseMessage = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    jsonResponse,
                    Encoding.UTF8,
                    new MediaTypeHeaderValue("application/json")
                ),
            };
            return responseMessage;
        }
        catch
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }
    }

    internal static HttpResponseMessage IsAuthenticated(HttpRequestMessage request)
    {
        string? token = ApiMockClientFactory.ReadBearerToken(request);
        bool hasCorrectToken;
        HttpStatusCode code;

        if (string.IsNullOrEmpty(token) || token != MockData.TOKEN)
        {
            hasCorrectToken = false;
            code = HttpStatusCode.Unauthorized;
        }
        else
        {
            hasCorrectToken = true;
            code = HttpStatusCode.OK;
        }


        var responseMessage = new HttpResponseMessage(code)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(
                    MockData.AuthenticatedUserResponse(hasCorrectToken)),
                Encoding.UTF8,
                new MediaTypeHeaderValue("application/json")
            ),
        };

        return responseMessage;
    }

    internal static HttpResponseMessage Logout(HttpRequestMessage request)
    {
        string? token = ApiMockClientFactory.ReadBearerToken(request);
        bool hasCorrectToken;
        HttpStatusCode code;

        if (string.IsNullOrEmpty(token) || token != MockData.TOKEN)
        {
            hasCorrectToken = false;
            code = HttpStatusCode.Unauthorized;
        }
        else
        {
            hasCorrectToken = true;
            code = HttpStatusCode.OK;
        }

        var responseMessage = new HttpResponseMessage(code)
        {
            Content = new StringContent(
                       JsonSerializer.Serialize(MockData.LogoutResponse(hasCorrectToken)),
                       Encoding.UTF8,
                       new MediaTypeHeaderValue("application/json")
            ),
        };

        return responseMessage;
    }
}

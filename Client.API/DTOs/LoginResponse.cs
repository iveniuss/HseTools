using System.Text.Json.Serialization;

namespace Client.API.DTOs;

public record LoginResponse(
    [property: JsonConverter(typeof(JsonStringEnumConverter<LoginError>))]
    LoginError Error = LoginError.None);

public enum LoginError
{
    None,
    WrongLoginOrPassword,
    UserIsLockedOut,
}
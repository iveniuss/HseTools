namespace Client.API.DTOs;

public record RegisterRequest(string Login, string Password, bool RememberMe = false);
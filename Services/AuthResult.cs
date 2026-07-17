namespace SecureAPI.Services;

public class AuthResult
{
    public bool Succeeded {get; set;}
    public string? Token {get; set;}
    public string? ErrorMessage {get; set;}

    public static AuthResult Success(string token)=>
        new() {Succeeded = true , Token = token};

    public static AuthResult Failure(string errorMessage)=>
        new() {Succeeded = false , ErrorMessage = errorMessage};
}
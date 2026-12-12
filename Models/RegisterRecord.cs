namespace QuickRecipesApp.Models;

public class RegisterRecord
{
    public required string Nume {get;set;}=string.Empty;
    public required string Parola {get;set;}=string.Empty;
    public required string ConfirmareParola {get;set;}=string.Empty;
}
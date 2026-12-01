using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AdventureGame.Models;

namespace AdventureGame;

public static class Client
{
    private static readonly UserRequests Users = new();
    private static readonly CharacterRequests Characters = new();

    public static Task Register(User user) => Users.Register(user);
    public static Task<bool> Login(User user) => Users.Login(user);
    public static Task ConfirmIdentity() => Users.ConfirmIdentity();
    public static Task ListCharacters() => Characters.ListCharacters();
    public static Task FindCharacter() => Characters.FindCharacter();
    public static Task Fight(int characterId) => Characters.Fight(characterId);
}

internal abstract class HttpRequestBase
{
    private static readonly HttpClient HttpClient = new();
    private const string Url = "https://127.0.0.1:7270/";
    protected static string UserToken = "";

    protected static async Task<HttpResponseMessage> SendRequest(HttpMethod method, string path,
        object? body = null, bool authenticated = false)
    {
        using var request = new HttpRequestMessage(method, Url + path);
        if (authenticated)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", UserToken);
        if (body != null)
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        return await HttpClient.SendAsync(request);
    }
}

internal sealed class UserRequests : HttpRequestBase
{

    public async Task Register(User user)
    {
        try
        {
            using var responseBody = await SendRequest(HttpMethod.Post, "api/user/register/", user);
        }
        catch
        {
            Console.WriteLine("An error occurred while processing your request. \n");
        }
    }

    public async Task<bool> Login(User user)
    {
        try
        {
            using var responseBody = await SendRequest(HttpMethod.Post, "api/user/login/", user);
            
            if (responseBody.IsSuccessStatusCode)
            {
                UserToken = await responseBody.Content.ReadAsStringAsync();
                return true;
            }
            
            Console.WriteLine("\nFailed to login");
        }
        catch
        {
            Console.WriteLine("An error occurred while processing your request.\n");
            return false;
        }

        return false;
    }

    public async Task ConfirmIdentity()
    {
        try
        {
            using var responseBody = await SendRequest(HttpMethod.Get, "api/user/", authenticated: true);

            if (responseBody.IsSuccessStatusCode)
            {
                Console.WriteLine("Identity confirmed.\n");
            }
        }
        catch
        {
            Console.WriteLine("An error occurred while processing your request.\n");
        }
    }
    
}

internal sealed class CharacterRequests : HttpRequestBase
{
    public async Task ListCharacters()
    {
        try
        {
            using var responseBody = await SendRequest(HttpMethod.Get, "api/characters/", authenticated: true);

            if (responseBody.IsSuccessStatusCode)
            {
                //Pretty response
                Console.WriteLine(await responseBody.Content.ReadAsStringAsync());
            }
        }
        catch
        {
            Console.WriteLine("An error occurred while processing your request.\n");
        }
    }

    public async Task FindCharacter()
    {
      Character character = await GenerateCharacter.Wait();
      
      try
      {
          Console.WriteLine($"Uploading character: {character.Name}");
    
          using var responseBody = await SendRequest(HttpMethod.Post, "api/characters/", character, authenticated: true);

          if (responseBody.IsSuccessStatusCode)
          {
              //Waiting animation
              Console.WriteLine(await responseBody.Content.ReadAsStringAsync());
          }
      }
      catch
      {
          Console.WriteLine("An error occurred while processing your request.\n");
      }
    }
    
    public enum CharacterResult
    {
        Win,
        Lose,
        Draw
    }

    public async Task Fight(int characterId)
    {
        try
        {
            using var responseBody = await SendRequest(HttpMethod.Get, $"api/characters/fight/{characterId}",authenticated: true);

            if (responseBody.IsSuccessStatusCode)
            {
                var result = await responseBody.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    Console.WriteLine("An error occurred while processing your request.\n");
                }
                else if (Enum.TryParse<CharacterResult>(result, true, out var fightResult))
                {
                    Console.WriteLine(fightResult);
                }
                else
                {
                    Console.WriteLine("An error occurred while processing your request.\n");
                }
            }
        }
        catch
        {
            Console.WriteLine("An error occurred while processing your request.\n");
        }
    }
}
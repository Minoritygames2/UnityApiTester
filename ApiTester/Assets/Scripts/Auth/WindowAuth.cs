using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class WindowAuth : IAuthPlatform
{
    public async Task<string> SignInAsync()
    {
        var start = await StartSignIn();
        Application.OpenURL(start.AuthUrl);
        var jsonResult = await PollPcSessionAsync(start.SessionId);
        return jsonResult;
    }

    public async Task<WindowAuthResponseDTO> StartSignIn()
    {
        string url = "http://localhost:5000/auth/window/start";
        using var req = UnityWebRequest.Get(url);
        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new System.Exception("failed");

        var json = req.downloadHandler.text;
        var response = JsonConvert.DeserializeObject<ApiResponse<WindowAuthResponseDTO>>(json);

        return response.Data;
    }

    private async Task<string> PollPcSessionAsync(string sessionId)
    {
        float startTime = Time.realtimeSinceStartup;
        const float timeout = 30f;

        string url = "http://localhost:5000/auth/window/result";
        while (true)
        {
            if (Time.realtimeSinceStartup - startTime > timeout)
                throw new System.Exception("Login Timeout");

            using var req = UnityWebRequest.Get($"{url}?sessionId={sessionId}");
            await req.SendWebRequest();

            if(req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("auth result failed");
                await Task.Delay(1000);
                continue;
            }

            var json = req.downloadHandler.text;
            var response = JsonConvert.DeserializeObject<ApiResponse<WindowAuthResultResponse>>(json);

            if (response.Data.Status == 0)
            {
                await Task.Delay(1000);
                continue;
            }
            
            
            return response.Data.IdToken;
        }
    }

}

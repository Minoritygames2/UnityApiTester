
using System.Threading.Tasks;
using UnityEngine;

public class AuthController
{
    public async Task<string> SignInAsync(PLATFORM platformType)
    {
        var platform = GetPlatformCtrl(platformType);
        var signInResult = await platform.SignInAsync();
        Debug.Log(signInResult);
        return signInResult;
    }

    private IAuthPlatform GetPlatformCtrl(PLATFORM platformType)
    {
        return platformType switch
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            PLATFORM.GOOGLE => new WindowAuth()
#elif UNITY_ANDROID
#endif
        };
    }

}

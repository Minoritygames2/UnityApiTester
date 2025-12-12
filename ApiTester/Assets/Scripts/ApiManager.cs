using System;
using UnityEngine;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField]
    private HttpRequestHandler _handler;

    private PacketEncryption _encryption = new ();
    private AuthController _authController = new();
    public void SendRequest(
        string url, 
        HTTP_METHOD httpMethod, 
        bool isEncrypt,
        string encryptKey,
        string body, 
        Action<string> onResult)
    {
        if (isEncrypt)
            body = _encryption.Encrypt(body, encryptKey);
        
        StartCoroutine(_handler.ISendRequest(url, httpMethod, body, (response) => {
            if (isEncrypt)
            {
                if(!_encryption.TryDecrypt(response, encryptKey, out var decrypted, out var error))
                {
                    onResult?.Invoke(error);
                    return;
                }
                response = decrypted;
            }
                
            onResult?.Invoke(response);
        }));
    }

    public async void StartLogin(PLATFORM platformType, Action<string> onResult)
    {
        var token = await _authController.SignInAsync(platformType);
        var loginRequestStr = $@"{{
    ""PlatformCode"":{(int)platformType},
    ""UserCode"":""{token}""
}}";
        onResult?.Invoke(loginRequestStr);
    }
}

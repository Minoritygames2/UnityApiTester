using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class HttpRequestHandler : MonoBehaviour
{


    public IEnumerator ISendRequest(string url, HTTP_METHOD httpMethod, string body, Action<string> onResult)
    {
        UnityWebRequest request;
        if (httpMethod == HTTP_METHOD.GET)
        {
            request = UnityWebRequest.Get(url);
        }
        else if (httpMethod == HTTP_METHOD.POST)
        {
            request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(body);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
        }
        else
        {
            Debug.LogError("Unsupported HTTP method");
            yield break;
        }

        yield return request.SendWebRequest();

        if(request.result == UnityWebRequest.Result.Success)
        {
            onResult?.Invoke(request.downloadHandler.text);
        }
        else
        {
            onResult?.Invoke(request.error);
        }
    }
}

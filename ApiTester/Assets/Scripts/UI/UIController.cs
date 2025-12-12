using Newtonsoft.Json;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField]
    private TMP_Dropdown _postGetDropdown;
    [SerializeField]
    private TMP_InputField _ipInputField;
    [SerializeField]
    private TMP_Dropdown _platformDropdown;
    [SerializeField]
    private Toggle _encryptToggle;
    [SerializeField]
    private TMP_InputField _encryptInputField;
    [SerializeField]
    private Button _loginButton;
    [SerializeField]
    private Button _buyButton;
    [SerializeField]
    private Button _sendButton;
    [Header("Result")]
    [SerializeField]
    private TMP_InputField _sendStrInputField;
    [SerializeField]
    private TMP_InputField _resultInputField;

    void Start()
    {
        _sendButton.onClick.AddListener(OnClickedSendButton);
        _loginButton.onClick.AddListener(OnClickedLoginButton);
    }

    public void OnClickedSendButton()
    {
        //HTTP Method
        var httpMethod = (HTTP_METHOD)_postGetDropdown.value;

        //HOST IP
        var url = _ipInputField.text;
        if(string.IsNullOrWhiteSpace(url))
        {
            _resultInputField.text = "url is Empty";
            return;
        }

        //ÇÃ·§Æû
        var platform = _platformDropdown.value switch
        {
            0 => PLATFORM.GOOGLE,
            1 => PLATFORM.APPLE,
            2 => PLATFORM.GUEST
        };

        //¾ÏÈ£È­
        var isEncrypt = _encryptToggle.isOn;
        var encryptKey = _encryptInputField.text;
        if(isEncrypt && string.IsNullOrEmpty(encryptKey))
        {
            _resultInputField.text = "EncryptKey is Empty";
            return;
        }

        //Body 
        var body = _sendStrInputField.text;
        if(string.IsNullOrEmpty(body))
        {
            _resultInputField.text = "Body is Empty";
            return;
        }

        ApiManager.Instance.SendRequest(
            url,
            httpMethod,
            isEncrypt,
            encryptKey,
            body,
            ChangeResponseText
            );
        
    }

    public void OnClickedLoginButton()
    {
        //ÇÃ·§Æû
        var platform = _platformDropdown.value switch
        {
            0 => PLATFORM.GOOGLE,
            1 => PLATFORM.APPLE,
            2 => PLATFORM.GUEST
        };
        ApiManager.Instance.StartLogin(platform, ChangeRequestText);
    }

    public void ChangeResponseText(string response)
    {
        var result = ParseJsonFormat(response);
        _resultInputField.text = result;
    }

    public void ChangeRequestText(string request)
    {
        _sendStrInputField.text = request;
    }

    private string ParseJsonFormat(string body)
    {
        try
        {
            var parsedJson = JsonConvert.DeserializeObject(body);
            return JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
        }
        catch
        {
            return "Inavlid Json Format :  " + body;
        }
    }
}

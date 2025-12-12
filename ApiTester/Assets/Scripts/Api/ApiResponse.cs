using System;

[Serializable]
public class ApiResponse<T>
{
    public int Status;
    public T Data;
    public int ErrorCode;
    public string ErrorMessage;
}

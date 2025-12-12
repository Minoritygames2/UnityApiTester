using System.Threading.Tasks;
using UnityEngine;

public interface IAuthPlatform
{
    Task<string> SignInAsync();
}

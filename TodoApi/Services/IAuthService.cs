using System;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Services;

public interface IAuthService
{
    Task<string> RegisterAsync(UserDto request);
    Task<string> LoginAsync(UserDto request);
}

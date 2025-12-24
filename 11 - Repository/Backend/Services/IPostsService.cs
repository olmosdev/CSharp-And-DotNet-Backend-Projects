using System;
using Backend.DTOs;

namespace Backend.Services;

public interface IPostsService
{
    // IEnumerable is more efficient than List Class. It works as only-read object
    public Task<IEnumerable<PostDto>> Get();
}

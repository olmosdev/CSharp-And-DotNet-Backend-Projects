using System;
using Backend.Controllers;

namespace Backend.Services;

// Service layer = Domain layer
public interface IPeopleService
{
    bool Validate(People people);
}

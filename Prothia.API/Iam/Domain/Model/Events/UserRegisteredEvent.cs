using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Events;

namespace Prothia.API.Iam.Domain.Model.Events;

public record UserRegisteredEvent(UserId UserId, string Username, ERole Role) : IEvent;

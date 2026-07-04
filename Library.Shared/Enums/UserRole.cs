using System.Text.Json.Serialization;

namespace Library.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Admin,
    Manager,
    User
}
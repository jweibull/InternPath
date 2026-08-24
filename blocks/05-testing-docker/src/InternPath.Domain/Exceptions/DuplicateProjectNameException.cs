namespace InternPath.Domain.Exceptions;

public sealed class DuplicateProjectNameException(string name)
    : Exception($"A project named '{name}' already exists.")
{
    public string Name { get; } = name;
}

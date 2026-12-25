using System;

namespace PkrAssistant.Domain.Standards;

/// <summary>
/// Разряд эталона.
/// </summary>
public class StandardRank
{
    public StandardRank(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Наименование разряда эталона не может быть пустым", nameof(name));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
    }

    // Для EF-материалазиции
    private StandardRank()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>
    /// Наименование разряда эталона.
    /// </summary>
    public string Name { get; private set; } = null!;

    public override string ToString()
    {
        return Name;
    }
}

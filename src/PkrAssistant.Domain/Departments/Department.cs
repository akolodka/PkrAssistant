using System;

namespace PkrAssistant.Domain.Departments;

/// <summary>
/// Подразделение организации, выполняющее поверку.
/// </summary>
public class Department
{
    public Department(string name, string comment)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Наименование подразделения не может быть пустым", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ArgumentException("Комментарий не может быть пустым", nameof(comment));
        }

        Id = Guid.NewGuid();

        Name = name.Trim();
        Comment = comment.Trim();
    }

    // Для EF-материализации
    private Department()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>
    /// Наименование подразделения (не более 50 символов).
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Комментарий к записи (не более 100 символов).
    /// </summary>
    public string Comment { get; private set; } = null!;

    public override string ToString()
    {
        return Name;
    }
}

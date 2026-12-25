using System;

namespace PkrAssistant.Domain.Templates.Parts;

/// <summary>
/// Заголовочная часть шаблона поверки.
/// </summary>
public class HeaderTemplatePart : TemplatePart
{
    // Для EF-материализации
    private HeaderTemplatePart() { }

    public HeaderTemplatePart(string fileName, byte[] fileContent, Guid departmentId)
        : base(TemplatePartType.Header, fileName, fileContent, departmentId)
    { }

    public override string ToString()
    {
        return $"{FileName} (Department = {DepartmentId}, Type = {TemplatePartType.Header})";
    }
}

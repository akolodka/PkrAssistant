using System;

namespace PkrAssistant.Domain.Templates.Parts;

/// <summary>
/// Часть шаблона поверки, содержащая заключение по результатам поверки и подпись.
/// </summary>
public class FooterTemplatePart : TemplatePart
{
    public FooterTemplatePart(string fileName, byte[] fileContent, Guid departmentId)
        : base(TemplatePartType.Footer, fileName, fileContent, departmentId)
    {
    }

    // Для EF-материализации
    private FooterTemplatePart()
    {
    }

    public override string ToString()
    {
        return $"{FileName} (Department = {DepartmentId}, Type = {TemplatePartType.Footer})";
    }
}

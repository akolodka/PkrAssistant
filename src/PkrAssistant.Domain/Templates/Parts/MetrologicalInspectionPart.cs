using System;

namespace PkrAssistant.Domain.Templates.Parts;

/// <summary>
/// Часть шаблона поверки, содержащая блок определения конкретной метрологической характеристики.
/// </summary>
public class MetrologicalInspectionPart : TemplatePart
{
    // Для EF-материализации
    private MetrologicalInspectionPart() { }

    public MetrologicalInspectionPart(string fileName, byte[] fileContent, Guid departmentId)
        : base(TemplatePartType.MetrologicalInspection, fileName, fileContent, departmentId)
    { }

    public override string ToString()
    {
        return $"{FileName} (Department = {DepartmentId}, Type = {TemplatePartType.MetrologicalInspection})";
    }
}

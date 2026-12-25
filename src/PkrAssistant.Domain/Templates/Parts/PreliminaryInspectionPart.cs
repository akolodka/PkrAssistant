using System;

namespace PkrAssistant.Domain.Templates.Parts;

/// <summary>
/// Часть шаблона поверки, содержащая блок внешнего осмотра и опробования.
/// </summary>
public class PreliminaryInspectionPart : TemplatePart
{
    // Для EF-материализации
    private PreliminaryInspectionPart() { }

    public PreliminaryInspectionPart(string fileName, byte[] fileContent, Guid departmentId)
        : base(TemplatePartType.PreliminaryInspection, fileName, fileContent, departmentId)
    { }

    public override string ToString()
    {
        return $"{FileName} (Department = {DepartmentId}, Type = {TemplatePartType.PreliminaryInspection})";
    }
}

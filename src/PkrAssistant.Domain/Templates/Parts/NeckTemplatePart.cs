using System;

namespace PkrAssistant.Domain.Templates.Parts;

/// <summary>
/// Часть шаблона, содержащая сведения о применяемых эталонах.
/// </summary>
public class NeckTemplatePart : TemplatePart
{
    public NeckTemplatePart(string fileName, byte[] fileContent, Guid departmentId, Guid measuringInstrumentId, Guid headerTemplatePartId)
        : base(TemplatePartType.ReferenceStandards, fileName, fileContent, departmentId)
    {
        if (measuringInstrumentId == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор средства измерений должен быть заполнен", nameof(measuringInstrumentId));
        }

        if (headerTemplatePartId == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор шапки шаблона должен быть заполнен", nameof(headerTemplatePartId));
        }

        Id = Guid.NewGuid();

        MeasuringInstrumentId = measuringInstrumentId;
        HeaderTemplatePartId = headerTemplatePartId;
    }

    // Для EF-материализации
    private NeckTemplatePart()
    {
    }

    /// <summary>
    /// Идентификатор средства измерений.
    /// </summary>
    public Guid MeasuringInstrumentId { get; private set; }

    /// <summary>
    /// Идентификатор "шапки" шаблона протокола.
    /// </summary>
    public Guid HeaderTemplatePartId { get; private set; }

    public override string ToString()
    {
        return $"{FileName} Type = {TemplatePartType.ReferenceStandards} Instrument = {MeasuringInstrumentId}, Header = {HeaderTemplatePartId})";
    }
}

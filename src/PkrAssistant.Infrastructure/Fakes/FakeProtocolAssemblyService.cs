using PkrAssistant.Application.ProtocolAssembly;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PkrAssistant.Infrastructure.Fakes;

internal class FakeProtocolAssemblyService : IProtocolAssemblyService
{
    // todo ВРЕМЕННО: заглушка под контракт, игнорирует request.
    // Реальная сборка происходит через ProtocolAssemblyService и ClosedXML
    public async Task<ProtocolAssemblyResult> AssembleAsync(AssemblyRequest request)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory,
            "TEMP",
            "example.xlsx");

        var fileContent = await File.ReadAllBytesAsync(filePath);

        var result = ProtocolAssemblyResult.Success(fileContent);

        return result;
    }
}

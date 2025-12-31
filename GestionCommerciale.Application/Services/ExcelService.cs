using System.Text;

namespace GestionCommerciale.Application.Services;

public interface IExcelService
{
    byte[] ExportToCsv<T>(IEnumerable<T> data);
}

public class ExcelService : IExcelService
{
    public byte[] ExportToCsv<T>(IEnumerable<T> data)
    {
        var sb = new StringBuilder();
        var properties = typeof(T).GetProperties();

        // Header
        sb.AppendLine(string.Join(",", properties.Select(p => p.Name)));

        // Data
        foreach (var item in data)
        {
            sb.AppendLine(string.Join(",", properties.Select(p => p.GetValue(item)?.ToString() ?? "")));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}

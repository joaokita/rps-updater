using CompanyComparer.Model;
using System.Reflection;
using System.Text;

namespace CompanyComparer.Service;

public class ComparisonResult
{
    public string CompanyId { get; set; } = string.Empty;
    public string FieldPath { get; set; } = string.Empty;
    public string V1Value { get; set; } = string.Empty;
    public string V2Value { get; set; } = string.Empty;
    public string DifferenceType { get; set; } = string.Empty;
    public string V1Status { get; set; } = string.Empty;
    public string V2Status { get; set; } = string.Empty;
}

public class ComparisonService
{
    public List<ComparisonResult> CompareTwoCompanies(
        string companyId,
        CompanyV1Model? v1Company,
        string? v1Error,
        CompanyV1Model? v2Company,
        string? v2Error)
    {
        var differences = new List<ComparisonResult>();

        // Track deserialization status
        var v1Status = v1Error != null ? $"Error: {v1Error}" : (v1Company != null ? "Success" : "Null");
        var v2Status = v2Error != null ? $"Error: {v2Error}" : (v2Company != null ? "Success" : "Null");

        if (v1Company == null && v2Company == null)
        {
            differences.Add(new ComparisonResult
            {
                CompanyId = companyId,
                FieldPath = "Overall",
                V1Value = "NULL",
                V2Value = "NULL",
                DifferenceType = "BothNull",
                V1Status = v1Status,
                V2Status = v2Status
            });
            return differences;
        }

        if (v1Company == null)
        {
            differences.Add(new ComparisonResult
            {
                CompanyId = companyId,
                FieldPath = "Overall",
                V1Value = "NULL",
                V2Value = "EXISTS",
                DifferenceType = "V1Missing",
                V1Status = v1Status,
                V2Status = v2Status
            });
            return differences;
        }

        if (v2Company == null)
        {
            differences.Add(new ComparisonResult
            {
                CompanyId = companyId,
                FieldPath = "Overall",
                V1Value = "EXISTS",
                V2Value = "NULL",
                DifferenceType = "V2Missing",
                V1Status = v1Status,
                V2Status = v2Status
            });
            return differences;
        }

        // Compare properties recursively
        CompareObjects(companyId, v1Company, v2Company, "", v1Status, v2Status, differences);

        return differences;
    }

    private void CompareObjects(
        string companyId,
        object? obj1,
        object? obj2,
        string pathPrefix,
        string v1Status,
        string v2Status,
        List<ComparisonResult> differences)
    {
        if (obj1 == null && obj2 == null) return;

        if (obj1 == null)
        {
            differences.Add(new ComparisonResult
            {
                CompanyId = companyId,
                FieldPath = pathPrefix,
                V1Value = "NULL",
                V2Value = GetValueString(obj2),
                DifferenceType = "V1Null",
                V1Status = v1Status,
                V2Status = v2Status
            });
            return;
        }

        if (obj2 == null)
        {
            differences.Add(new ComparisonResult
            {
                CompanyId = companyId,
                FieldPath = pathPrefix,
                V1Value = GetValueString(obj1),
                V2Value = "NULL",
                DifferenceType = "V2Null",
                V1Status = v1Status,
                V2Status = v2Status
            });
            return;
        }

        var type = obj1.GetType();

        // Handle primitive types and strings
        if (IsPrimitiveOrString(type))
        {
            var v1Str = GetValueString(obj1);
            var v2Str = GetValueString(obj2);

            if (v1Str != v2Str)
            {
                differences.Add(new ComparisonResult
                {
                    CompanyId = companyId,
                    FieldPath = pathPrefix,
                    V1Value = v1Str,
                    V2Value = v2Str,
                    DifferenceType = "ValueDifference",
                    V1Status = v1Status,
                    V2Status = v2Status
                });
            }
            return;
        }

        // Handle collections
        if (obj1 is System.Collections.IEnumerable enum1 && obj2 is System.Collections.IEnumerable enum2)
        {
            var list1 = enum1.Cast<object>().ToList();
            var list2 = enum2.Cast<object>().ToList();

            if (list1.Count != list2.Count)
            {
                differences.Add(new ComparisonResult
                {
                    CompanyId = companyId,
                    FieldPath = $"{pathPrefix}[Count]",
                    V1Value = list1.Count.ToString(),
                    V2Value = list2.Count.ToString(),
                    DifferenceType = "CollectionSizeDifference",
                    V1Status = v1Status,
                    V2Status = v2Status
                });
            }

            // Compare each item (limited to avoid excessive comparisons)
            var maxCompare = Math.Min(list1.Count, list2.Count);
            for (int i = 0; i < maxCompare && i < 10; i++) // Limit to 10 items
            {
                CompareObjects(companyId, list1[i], list2[i], $"{pathPrefix}[{i}]", v1Status, v2Status, differences);
            }

            return;
        }

        // Handle complex objects - compare properties
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in properties)
        {
            try
            {
                var val1 = prop.GetValue(obj1);
                var val2 = prop.GetValue(obj2);

                var newPath = string.IsNullOrEmpty(pathPrefix) ? prop.Name : $"{pathPrefix}.{prop.Name}";

                if (IsPrimitiveOrString(prop.PropertyType) || prop.PropertyType.IsEnum)
                {
                    var v1Str = GetValueString(val1);
                    var v2Str = GetValueString(val2);

                    if (v1Str != v2Str)
                    {
                        differences.Add(new ComparisonResult
                        {
                            CompanyId = companyId,
                            FieldPath = newPath,
                            V1Value = v1Str,
                            V2Value = v2Str,
                            DifferenceType = "ValueDifference",
                            V1Status = v1Status,
                            V2Status = v2Status
                        });
                    }
                }
                else
                {
                    CompareObjects(companyId, val1, val2, newPath, v1Status, v2Status, differences);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error comparing property {prop.Name}: {ex.Message}");
            }
        }
    }

    private bool IsPrimitiveOrString(Type type)
    {
        return type.IsPrimitive || type == typeof(string) || type == typeof(decimal) || 
               type == typeof(DateTime) || type == typeof(Guid) || type.IsEnum ||
               (Nullable.GetUnderlyingType(type)?.IsPrimitive == true) ||
               Nullable.GetUnderlyingType(type) == typeof(decimal) ||
               Nullable.GetUnderlyingType(type) == typeof(DateTime) ||
               (Nullable.GetUnderlyingType(type)?.IsEnum == true);
    }

    private string GetValueString(object? obj)
    {
        if (obj == null) return "NULL";

        if (obj is string str) return str;
        if (obj.GetType().IsEnum) return $"{obj} ({(int)obj})";
        
        return obj.ToString() ?? "NULL";
    }

    public void GenerateCsvReport(List<ComparisonResult> allResults, string outputPath)
    {
        var csv = new StringBuilder();
        
        // CSV Header
        csv.AppendLine("CompanyId,FieldPath,V1Value,V2Value,DifferenceType,V1Status,V2Status");

        foreach (var result in allResults)
        {
            if (result == null) continue;
            
            csv.AppendLine($"\"{EscapeCsv(result.CompanyId)}\",\"{EscapeCsv(result.FieldPath)}\",\"{EscapeCsv(result.V1Value)}\",\"{EscapeCsv(result.V2Value)}\",\"{EscapeCsv(result.DifferenceType)}\",\"{EscapeCsv(result.V1Status)}\",\"{EscapeCsv(result.V2Status)}\"");
        }

        File.WriteAllText(outputPath, csv.ToString(), Encoding.UTF8);
        Console.WriteLine($"CSV report generated at: {outputPath}");
    }

    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        // Escape quotes by doubling them
        return value.Replace("\"", "\"\"");
    }
}

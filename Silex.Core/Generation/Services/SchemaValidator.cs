using Silex.Core.Generation.Models;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;
using Silex.Core.Security.Services;

namespace Silex.Core.Generation.Services;

public class SchemaValidator(FieldTypeRegistry registry)
{
    public IReadOnlyList<SchemaValidationError> ValidateTable(TableSchema table)
    {
        var errors = new List<SchemaValidationError>();
        var seenColumnNames = new HashSet<string>();

        foreach (var column in table.Columns)
        {
            if (column.FieldOptions?.GetValueOrDefault("source_column") is string sourceColumn
                && !seenColumnNames.Contains(sourceColumn))
            {
                errors.Add(new SchemaValidationError(
                    column.Name,
                    $"Поле '{column.Name}' ссылается на поле '{sourceColumn}', которое должно быть " +
                    $"объявлено раньше в схеме таблицы."));
            }
            
            if (column.ForeignKey != null) continue; // FK валидируется отдельно, на уровне TableGenerator
            if (!column.GenerationOptions.IsUnique) continue;

            var provider = registry.Get(column.ProviderKey);
            int? spaceSize = provider.GetEstimatedValueSpaceSize(column.FieldOptions);

            if (spaceSize is { } size && size < table.RowCount)
            {
                errors.Add(new SchemaValidationError(
                    column.Name,
                    $"Поле '{column.Name}' помечено как уникальное, но пространство значений " +
                    $"({size}) меньше количества строк ({table.RowCount})."));
            }
            
            if (column.Hashing is { } hashing)
            {
                bool wantsRawFields = hashing.HasherSettings.OutputFormat == PasswordOutputFormat.RawFields;
                var hasher = PasswordHasherFactory.Create(hashing.Algorithm, hashing.HasherSettings);

                if (wantsRawFields && hasher is not IConfigurableOutputHasher)
                {
                    errors.Add(new SchemaValidationError(
                        column.Name,
                        $"Поле '{column.Name}': выбран формат RawFields, но алгоритм '{hasher.AlgorithmName}' " +
                        $"всегда самодостаточен (PHC/BCrypt-подобный) — раздельные hash/salt/params для него не поддерживаются. " +
                        $"Либо смените формат на PHC, либо выберите Argon2id/PBKDF2/Scrypt."));
                }
            }
            
            seenColumnNames.Add(column.Name);
        }

        return errors;
    }
}
using System.Text.Json;

using GestionEstudiantes.Exceptions;

namespace GestionEstudiantes.Infrastructure
{
    public class JsonFileService<T>
        where T : class
    {
        private readonly
        JsonSerializerOptions
        _options;

        public JsonFileService()
        {
            _options =
                new JsonSerializerOptions
                {
                    WriteIndented =
                        true,

                    PropertyNameCaseInsensitive =
                        true
                };
        }

        public List<T>
        LoadFromFile(
            string filePath
        )
        {
            try
            {
                if (
                    !File.Exists(
                        filePath
                    )
                )
                {
                    return new();
                }

                var json =
                    File.ReadAllText(
                        filePath
                    );

                return
                    JsonSerializer
                    .Deserialize<List<T>>(
                        json,
                        _options
                    )
                    ??
                    new();
            }
            catch (
                JsonException ex
            )
            {
                throw new InfrastructureException(
                    "Error leyendo JSON",
                    ex
                );
            }
        }

        public void
        SaveToFile(
            List<T> data,
            string filePath
        )
        {
            try
            {
                var folder =
                    Path.GetDirectoryName(
                        filePath
                    );

                if (
                    !Directory.Exists(
                        folder
                    )
                )
                {
                    Directory
                    .CreateDirectory(
                        folder!
                    );
                }

                var json =
                    JsonSerializer
                    .Serialize(
                        data,
                        _options
                    );

                File
                .WriteAllText(
                    filePath,
                    json
                );
            }
            catch (
                JsonException ex
            )
            {
                throw new InfrastructureException(
                    "Error guardando JSON",
                    ex
                );
            }
        }
    }
}
using System;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using System.Reflection.Metadata;

namespace sgp_api.Services
{

    public interface IBlobService
    {
        Task<string> UploadBlobAsync(Stream fileStream, string fileName, string contentType, string containerName, string directoryName);
    }

    public class BlobService : IBlobService
    {
        private readonly IConfiguration _configuration;
        public BlobService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> UploadBlobAsync(Stream fileStream, string fileName, string contentType, string containerName, string directoryName)
        {
            var connString = _configuration["AzureStorage:ConnectionString"];


            var blobServiceClient = new BlobServiceClient(connString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            // Incluir el nombre del directorio en el nombre del blob
            var blobName = $"{directoryName}/{fileName}";

            var blobClient = containerClient.GetBlobClient(blobName);

            var blobHttpHeaders = new BlobHttpHeaders { ContentType = contentType };

            // Validar si el archivo es una imagen basada en su tipo MIME
            bool isImage = contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

            if (isImage)
            {
                using (var optimizedStream = new MemoryStream())
                {
                    // Optimizar la imagen
                    await OptimizeImageAsync(fileStream, optimizedStream, contentType);

                    // Subir la imagen optimizada
                    optimizedStream.Position = 0;
                    await blobClient.UploadAsync(optimizedStream, new BlobUploadOptions { HttpHeaders = blobHttpHeaders });
                }
            }
            else
            {
                // Subir la imagen optimizada
                fileStream.Position = 0;
                await blobClient.UploadAsync(fileStream, new BlobUploadOptions { HttpHeaders = blobHttpHeaders });

            }





            return blobClient.Uri.ToString();

        }

        private static async Task OptimizeImageAsync(Stream input, Stream output, string contentType)
        {
            using var image = await Image.LoadAsync(input);
            // Redimensionar la imagen
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Mode = ResizeMode.Max,
                Size = new Size(1024, 768) // Ajusta el tamaño según tus necesidades
            }));

            // Guardar la imagen optimizada
            IImageEncoder encoder = contentType switch
            {
                "image/jpeg" => new JpegEncoder { Quality = 75 }, // Ajusta la calidad según tus necesidades
                "image/png" => new PngEncoder(),
                // Agrega otros formatos si es necesario
                _ => throw new NotSupportedException($"Content type {contentType} is not supported")
            };

            await image.SaveAsync(output, encoder);
        }

        public async Task<bool> DeleteBlobAsync(string blobUrl, string containerName, string subdirectory)
        {
            try
            {
                var blobServiceClient = new BlobServiceClient(_configuration["AzureStorage:ConnectionString"]);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

                // Obtener el nombre del archivo desde la URL
                var blobName = Uri.UnescapeDataString(subdirectory + "/" + blobUrl.Substring(blobUrl.LastIndexOf('/') + 1));
                Console.WriteLine($"Nombre completo del blob extraído: {blobName}");

                var blobClient = containerClient.GetBlobClient(blobName);

                Console.WriteLine($"Comprobando si el blob '{blobName}' existe...");
                var exists = await blobClient.ExistsAsync();
                if (!exists.Value)
                {
                    Console.WriteLine("El blob no existe en el contenedor, no se necesita eliminar.");
                    return false;
                }

                Console.WriteLine($"Intentando eliminar el blob '{blobName}'...");
                var response = await blobClient.DeleteIfExistsAsync();
                if (response.Value)
                {
                    Console.WriteLine("El blob fue eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("No se pudo eliminar el blob.");
                }

                return response.Value;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al intentar eliminar el blob: {ex.Message}");
                return false;
            }
        }

        public async Task<byte[]> GetBlobAsync(string containerName, string blobName)
        {
            var blobServiceClient = new BlobServiceClient(_configuration["AzureStorage:ConnectionString"]);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var response = await blobClient.DownloadAsync();
            using (var memoryStream = new MemoryStream())
            {
                await response.Value.Content.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }

        public async Task<List<string>> CleanupUnusedProductImagesAsync(HashSet<string> existingProductIds, bool simulateOnly = false)
        {
            var connString = _configuration["AzureStorage:ConnectionString"];
            var containerName = "product-images";

            var blobServiceClient = new BlobServiceClient(connString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            Console.WriteLine("IDs de productos existentes en la BD: " + string.Join(", ", existingProductIds));

            List<string> deletedFolders = new List<string>();

            // Obtener las carpetas en Azure Blob Storage
            await foreach (BlobHierarchyItem blobItem in containerClient.GetBlobsByHierarchyAsync(BlobTraits.None, BlobStates.None, "/"))
            {
                if (blobItem.IsPrefix) // Verifica si es una carpeta
                {
                    string folderName = blobItem.Prefix.TrimEnd('/');

                    if (!existingProductIds.Contains(folderName))
                    {
                        deletedFolders.Add(folderName);

                        if (!simulateOnly)
                        {
                            Console.WriteLine($"Eliminando carpeta {folderName}...");
                            await DeleteFolderAsync(containerClient, folderName);
                        }
                    }
                }
            }

            return deletedFolders;
        }

        private async Task DeleteFolderAsync(BlobContainerClient containerClient, string folderName)
        {
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync(prefix: folderName + "/"))
            {
                var blobClient = containerClient.GetBlobClient(blobItem.Name);
                await blobClient.DeleteIfExistsAsync();
            }

            Console.WriteLine($"Carpeta {folderName} eliminada correctamente.");
        }




    }
}


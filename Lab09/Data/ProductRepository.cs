using Microsoft.Data.SqlClient;
using Lab09.Models;
using System.Data;

namespace Lab09.Data
{
    /// <summary>
    /// Handles all database access for <see cref="Product"/> using ADO.NET.
    /// </summary>
    public class ProductRepository
    {
        private const string ProductColumns =
            "Id, Title, [description], [image], price, quantity, status";

        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var sql = $"""
                SELECT {ProductColumns}
                FROM dbo.products
                ORDER BY Id DESC;
                """;

            var products = new List<Product>();

            await using var connection = await OpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(MapProduct(reader));
            }

            return products;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var sql = $"""
                SELECT {ProductColumns}
                FROM dbo.products
                WHERE Id = @Id;
                """;

            await using var connection = await OpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapProduct(reader) : null;
        }

        public async Task CreateAsync(Product product)
        {
            const string sql = """
                INSERT INTO dbo.products
                    (Title, [description], [image],
                     price, quantity, status)
                VALUES
                    (@Title, @Description, @Image,
                     @Price, @Quantity, @Status);
                """;

            await using var connection = await OpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);

            AddProductParameters(command, product);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            const string sql = """
                UPDATE dbo.products
                SET Title = @Title,
                    [description] = @Description,
                    [image] = @Image,
                    price = @Price,
                    quantity = @Quantity,
                    status = @Status
                WHERE Id = @Id;
                """;

            await using var connection = await OpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);

            AddProductParameters(command, product);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            const string sql =
                "DELETE FROM dbo.products WHERE Id = @Id;";

            await using var connection = await OpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await command.ExecuteNonQueryAsync();
        }

        private async Task<SqlConnection> OpenConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        private static void AddProductParameters(
            SqlCommand command, Product product)
        {
            command.Parameters.Add("@Title", SqlDbType.VarChar, 50)
                .Value = product.Title;

            command.Parameters.Add("@Description", SqlDbType.VarChar, 50)
                .Value = product.Description;

            command.Parameters.Add("@Image", SqlDbType.VarChar, 255)
                .Value = product.Image;

            command.Parameters.Add("@Price", SqlDbType.Int)
                .Value = product.Price;

            command.Parameters.Add("@Quantity", SqlDbType.Int)
                .Value = product.Quantity;

            command.Parameters.Add("@Status", SqlDbType.VarChar, 150)
                .Value = product.Status;
        }

        private static Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.GetString(
                    reader.GetOrdinal("description")),
                Image = reader.GetString(reader.GetOrdinal("image")),
                Price = reader.GetInt32(reader.GetOrdinal("price")),
                Quantity = reader.GetInt32(reader.GetOrdinal("quantity")),
                Status = reader.GetString(reader.GetOrdinal("status"))
            };
        }
    }
}

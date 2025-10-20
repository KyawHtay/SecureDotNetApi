using Microsoft.Data.SqlClient;
using System.Data; // keep this for SqlDbType, CommandBehavior, etc.
using System.Threading;
using System.Threading.Tasks;

namespace Api.Repositories
{
    public sealed class UserRepository
    {
        private readonly string _cs;
        public UserRepository(string connectionString) => _cs = connectionString;

        public async Task<UserProfileDto?> GetProfileAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"SELECT UserId, Username, DisplayName, Bio FROM dbo.Users WHERE UserId = @UserId;";
            await using var conn = new SqlConnection(_cs);
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            await conn.OpenAsync(ct).ConfigureAwait(false);
            await using var r = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow, ct).ConfigureAwait(false);
            if (!await r.ReadAsync(ct).ConfigureAwait(false)) return null;

            return new UserProfileDto
            {
                UserId = r.GetInt32(r.GetOrdinal("UserId")),
                Username = r.GetString(r.GetOrdinal("Username")),
                DisplayName = r.IsDBNull(r.GetOrdinal("DisplayName")) ? null : r.GetString(r.GetOrdinal("DisplayName")),
                Bio = r.IsDBNull(r.GetOrdinal("Bio")) ? null : r.GetString(r.GetOrdinal("Bio"))
            };
        }

        public async Task<int> UpdateProfileAsync(int userId, string displayName, string bio, CancellationToken ct = default)
        {
            const string sql = @"UPDATE dbo.Users SET DisplayName=@DisplayName, Bio=@Bio WHERE UserId=@UserId;";
            await using var conn = new SqlConnection(_cs);
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@DisplayName", SqlDbType.NVarChar, 200).Value = displayName;
            cmd.Parameters.Add("@Bio", SqlDbType.NVarChar, -1).Value = bio; // -1 = NVARCHAR(MAX)
            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            await conn.OpenAsync(ct).ConfigureAwait(false);
            return await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
    }

    public sealed class UserProfileDto
    {
        public int UserId { get; set; }
        public required string Username { get; set; }
        public string? DisplayName { get; set; }
        public string? Bio { get; set; }
    }
}

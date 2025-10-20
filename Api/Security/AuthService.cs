using System;
using Microsoft.Data.SqlClient;
using System.Data; // keep this for SqlDbType, CommandBehavior, etc.
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Api.Helpers;

namespace Api.Security
{
    public sealed class AuthService
    {
        private readonly string _cs;
        public AuthService(string connectionString) => _cs = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

        public async Task<bool> LoginUserAsync(string username, string password, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;
            // Validate only username; do not restrict password chars
            if (!ValidationHelpers.IsValidInput(username, "._-@+")) return false;

            const string sql = @"
SELECT TOP(1) PasswordHash, PasswordSalt, Iterations
FROM dbo.Users WHERE Username = @Username;";

            await using var conn = new SqlConnection(_cs);
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 256).Value = username;

            await conn.OpenAsync(ct).ConfigureAwait(false);
            await using var r = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow, ct).ConfigureAwait(false);
            if (!await r.ReadAsync(ct).ConfigureAwait(false)) return false;

            var hash = (byte[])r["PasswordHash"];
            var salt = (byte[])r["PasswordSalt"];
            var iters = r["Iterations"] is int it && it > 0 ? it : 350_000;

            var computed = Derive(password, salt, iters, hash.Length);
            return TimingSafeEquals(hash, computed);
        }

        public static (byte[] Hash, byte[] Salt, int Iterations) CreatePasswordHash(string password, int iterations = 350_000, int saltSize = 16, int hashSize = 32)
        {
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("Password required.", nameof(password));
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[saltSize]; rng.GetBytes(salt);
            var hash = Derive(password, salt, iterations, hashSize);
            return (hash, salt, iterations);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int size)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(size);
        }

        private static bool TimingSafeEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0; for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}

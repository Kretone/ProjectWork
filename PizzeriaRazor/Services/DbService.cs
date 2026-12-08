using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace PizzeriaRazor.Services
{
    // Una connessione per richiesta (Scoped): si apre alla prima query e si chiude a fine richiesta
    public class DbService :IAsyncDisposable
    {
        private string _connString;
        private SqlConnection _conn;
        public DbService(IConfiguration cfg)
        {
            _connString = cfg.GetConnectionString("Default");
        }

        // Apre la connessione solo la prima volta, poi restituisce sempre la stessa
        public async Task<IDbConnection> GetConnection()
        {
            if (_conn == null)
            {
                _conn = new SqlConnection(_connString);
                await _conn.OpenAsync(); 
            }
            return _conn;
        }

        // Lo chiama la DI a fine richiesta: chiude la connessione, se è stata aperta
        public async ValueTask DisposeAsync()
        {
            if (_conn != null)
                await _conn.DisposeAsync();
        }

    }
}

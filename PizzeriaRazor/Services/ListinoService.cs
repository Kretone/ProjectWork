using Dapper;
using PizzeriaRazor.Models;

namespace PizzeriaRazor.Services
{
    // Il listino: pizze e ingredienti. Legge soltanto, non modifica mai niente.
    public class ListinoService
    {
        private readonly DbService _db;

        public ListinoService(DbService db)
        {
            _db = db;
        }
        // Le pizze il cui nome contiene "cerca" (se è null, tutte)
        public async Task<List<Pizza>> GetListinoPizze(string? cerca)
        {
            var conn = await _db.GetConnection();
            return (await conn.QueryAsync<Pizza>(
                @"SELECT id_pizze, nome, prezzo_base
                  FROM PIZZE
                  WHERE nome LIKE @filtro
                  ORDER BY nome",
                new { filtro = "%" + cerca + "%" })).ToList();
        }
        // Una pizza, null se non esiste
        public async Task<Pizza?> GetPizza(int idPizza)
        {
            var conn = await _db.GetConnection();
            return await conn.QuerySingleOrDefaultAsync<Pizza>(
                "SELECT id_pizze, nome, prezzo_base FROM PIZZE WHERE id_pizze = @idPizza",
                new { idPizza });
        }
        // Gli ingredienti della pizza (quelli che si possono togliere)
        public async Task<List<Ingrediente>> GetRicetta(int idPizza)
        {
            var conn = await _db.GetConnection();
            return (await conn.QueryAsync<Ingrediente>(
                @"SELECT i.id_ingredienti, i.nome, i.prezzo_extra
          FROM LINK l
          JOIN INGREDIENTI i ON i.id_ingredienti = l.id_ingredienti
          WHERE l.id_pizze = @idPizza
          ORDER BY i.nome",
                new { idPizza })).ToList();
        }
        // Gli ingredienti che la pizza non ha (quelli che si possono aggiungere)
        public async Task<List<Ingrediente>> GetExtra(int idPizza)
        {
            var conn = await _db.GetConnection();
            return (await conn.QueryAsync<Ingrediente>(
                @"SELECT id_ingredienti, nome, prezzo_extra
          FROM INGREDIENTI
          WHERE id_ingredienti NOT IN (SELECT id_ingredienti FROM LINK WHERE id_pizze = @idPizza)
          ORDER BY nome",
                new { idPizza })).ToList();
        }
    }
}

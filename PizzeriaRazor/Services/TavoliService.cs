using Dapper;
using PizzeriaRazor.Models;

namespace PizzeriaRazor.Services
{
    public class TavoliService
    {
        private readonly DbService _db;
        public TavoliService (DbService db)
        {
            _db = db;
        }
        // Tutti i tavoli, con l'ordine in corso se c'è (LEFT JOIN: compaiono anche i liberi)
        public async Task<IEnumerable<Tavolo>> GetTavoli()
        {
            var conn = await _db.GetConnection();
            return await conn.QueryAsync<Tavolo>(
                @"SELECT t.id_tavoli, t.numero_tavolo, t.posti_max, t.stato,
                o.id_ordini AS id_ordine_attivo,
                o.stato     AS stato_ordine
                FROM TAVOLI t
                LEFT JOIN ORDINI o
                    ON o.id_tavoli = t.id_tavoli
                    AND o.stato <> 'PAGATO'
                ORDER BY t.id_tavoli"
            );
        }

        // Transazione: occupa il tavolo e crea l'ordine. Restituisce l'id dell'ordine, null se il tavolo non era libero
        public async Task<int?> ApriTavolo(int idTavolo)
        {
            var conn = await _db.GetConnection();
            using var transazione = conn.BeginTransaction();
            int righe = await conn.ExecuteAsync(
             @"UPDATE TAVOLI
                SET stato = 'OCCUPATO'
                WHERE id_tavoli = @idTavolo AND stato = 'LIBERO'",
            new { idTavolo },
            transaction: transazione);

            if (righe == 0)
                return null;

            int idOrdine = await conn.QuerySingleAsync<int>(
            @"INSERT INTO ORDINI (id_tavoli)
                 OUTPUT INSERTED.id_ordini
                 VALUES (@idTavolo)",
            new { idTavolo },
            transaction: transazione);

            transazione.Commit();
            
            return idOrdine;
        }
        // Transazione: ordine PAGATO, riga in PAGAMENTI, tavolo LIBERO. False se l'ordine non è PRONTO
        public async Task<bool> Paga(int idOrdine, decimal importo)
        {
            var conn = await _db.GetConnection();
            using var transazione = conn.BeginTransaction();

            int righe = await conn.ExecuteAsync(
                @"UPDATE ORDINI
          SET stato = 'PAGATO'
          WHERE id_ordini = @idOrdine AND stato = 'PRONTO'",
                new { idOrdine }, transaction: transazione);

            if (righe == 0)
                return false;

            await conn.ExecuteAsync(
                @"INSERT INTO PAGAMENTI (id_ordini, importo)
          VALUES (@idOrdine, @importo)",
                new { idOrdine, importo }, transaction: transazione);

            await conn.ExecuteAsync(
                @"UPDATE TAVOLI
          SET stato = 'LIBERO'
          WHERE id_tavoli = (SELECT id_tavoli FROM ORDINI WHERE id_ordini = @idOrdine)",
                new { idOrdine }, transaction: transazione);

            transazione.Commit();
            return true;
        }
    }
}

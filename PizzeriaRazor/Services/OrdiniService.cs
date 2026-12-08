using Dapper;
using PizzeriaRazor.Models;

namespace PizzeriaRazor.Services
{
    public class OrdiniService
    {
        private readonly DbService _db;

        public OrdiniService(DbService db)
        {
            _db = db;
        }
        // Un ordine con il numero del tavolo, null se non esiste
        public async Task<Ordine?> GetOrdine(int idOrdine)
        {
            var conn = await _db.GetConnection();
            return await conn.QuerySingleOrDefaultAsync<Ordine>(
                @"SELECT o.id_ordini, o.id_tavoli, t.numero_tavolo, o.stato
                    FROM ORDINI o
                    JOIN TAVOLI t ON t.id_tavoli = o.id_tavoli
                WHERE o.id_ordini = @idOrdine",
                new { idOrdine });
        }
        // Le pizze dell'ordine, ognuna con le sue modifiche
        public async Task<List<RigaOrdine>> GetRigheOrdine(int idOrdine)
        {
            var conn = await _db.GetConnection();

            var righe = (await conn.QueryAsync<RigaOrdine>(
                @"SELECT r.id_righe_ordini, p.nome AS nome_pizza, r.prezzo_applicato
                FROM RIGHE_ORDINI r
                JOIN PIZZE p ON p.id_pizze = r.id_pizze
                WHERE r.id_ordini = @idOrdine
                ORDER BY r.id_righe_ordini",
                new { idOrdine })).ToList();

            var modifiche = await conn.QueryAsync<ModificaRiga>(
                @"SELECT m.id_righe_ordini, i.nome AS nome_ingrediente,
                m.tipo, m.sovrapprezzo_applicato
                FROM MODIFICHE_RIGA m
                JOIN INGREDIENTI i ON i.id_ingredienti = m.id_ingredienti
                JOIN RIGHE_ORDINI r ON r.id_righe_ordini = m.id_righe_ordini
                WHERE r.id_ordini = @idOrdine",
                new { idOrdine });

            foreach (var r in righe)
            {
                r.Modifiche = modifiche
                    .Where(m => m.IdRigheOrdini == r.IdRigheOrdini).ToList();
            }

            return righe;
        }

        // Transazione: aggiunge la pizza con le sue modifiche all'ordine (prezzi letti dal DB). False se l'ordine non è APERTO
        public async Task<bool> AggiungiPizza(int idOrdine, int idPizza, int[] togli, int[] aggiungi)
        {
            var conn = await _db.GetConnection();
            using var transazione = conn.BeginTransaction();

            // OUTPUT INSERTED ci restituisce l'id appena creato
            int? idRiga = await conn.QuerySingleOrDefaultAsync<int?>(
                @"INSERT INTO RIGHE_ORDINI (id_ordini, id_pizze, prezzo_applicato)
          OUTPUT INSERTED.id_righe_ordini
          SELECT o.id_ordini, p.id_pizze, p.prezzo_base
          FROM ORDINI o
          JOIN PIZZE p ON p.id_pizze = @idPizza
          WHERE o.id_ordini = @idOrdine AND o.stato = 'APERTO'",
                new { idOrdine, idPizza }, transaction: transazione);

            if (idRiga == null)
                return false;

            foreach (int idIngrediente in togli)
            {
                await conn.ExecuteAsync(
                    @"INSERT INTO MODIFICHE_RIGA (id_righe_ordini, id_ingredienti, tipo, sovrapprezzo_applicato)
              SELECT @idRiga, id_ingredienti, 'RIMOZIONE', 0
              FROM LINK
              WHERE id_pizze = @idPizza AND id_ingredienti = @idIngrediente",
                    new { idRiga, idPizza, idIngrediente }, transaction: transazione);
            }

            foreach (int idIngrediente in aggiungi)
            {
                await conn.ExecuteAsync(
                    @"INSERT INTO MODIFICHE_RIGA (id_righe_ordini, id_ingredienti, tipo, sovrapprezzo_applicato)
              SELECT @idRiga, id_ingredienti, 'AGGIUNTA', prezzo_extra
              FROM INGREDIENTI
              WHERE id_ingredienti = @idIngrediente",
                    new { idRiga, idIngrediente }, transaction: transazione);
            }

            transazione.Commit();
            return true;
        }

        // Transazione: cancella prima le modifiche e poi la pizza. False se l'ordine non è APERTO
        public async Task<bool> EliminaRiga(int idOrdine, int idRiga)
        {
            var conn = await _db.GetConnection();
            using var transazione = conn.BeginTransaction();

            await conn.ExecuteAsync(
                "DELETE FROM MODIFICHE_RIGA WHERE id_righe_ordini = @idRiga",
                new { idRiga }, transaction: transazione);

            int righe = await conn.ExecuteAsync(
                @"DELETE r
          FROM RIGHE_ORDINI r
          JOIN ORDINI o ON o.id_ordini = r.id_ordini
          WHERE r.id_righe_ordini = @idRiga
            AND r.id_ordini = @idOrdine
            AND o.stato = 'APERTO'",
                new { idRiga, idOrdine }, transaction: transazione);

            if (righe == 0)
                return false;

            transazione.Commit();
            return true;
        }

        // APERTO -> IN_CUCINA. False se l'ordine non è APERTO
        public async Task<bool> InviaInCucina(int idOrdine)
        {
            var conn = await _db.GetConnection();
            int righe = await conn.ExecuteAsync(
                @"UPDATE ORDINI
          SET stato = 'IN_CUCINA'
          WHERE id_ordini = @idOrdine AND stato = 'APERTO'",
                new { idOrdine });

            return righe == 1;
        }
        // Gli ordini da preparare, dal più vecchio
        public async Task<List<Ordine>> GetOrdiniInCucina()
        {
            var conn = await _db.GetConnection();
            return (await conn.QueryAsync<Ordine>(
                @"SELECT o.id_ordini, o.id_tavoli, t.numero_tavolo, o.stato, o.data_ora_creazione
          FROM ORDINI o
          JOIN TAVOLI t ON t.id_tavoli = o.id_tavoli
          WHERE o.stato = 'IN_CUCINA'
          ORDER BY o.data_ora_creazione")).ToList();
        }
        // IN_CUCINA -> PRONTO. False se l'ordine non è IN_CUCINA
        public async Task<bool> SegnaPronto(int idOrdine)
        {
            var conn = await _db.GetConnection();
            int righe = await conn.ExecuteAsync(
                @"UPDATE ORDINI
          SET stato = 'PRONTO'
          WHERE id_ordini = @idOrdine AND stato = 'IN_CUCINA'",
                new { idOrdine });

            return righe == 1;
        }
        // Gli ordini pagati con data e importo, dal più recente (per lo Storico)
        public async Task<List<Ordine>> GetOrdiniPagati()
        {
            var conn = await _db.GetConnection();
            return (await conn.QueryAsync<Ordine>(
                @"SELECT o.id_ordini, o.id_tavoli, t.numero_tavolo, o.stato,
                 p.data_ora_pagamento, p.importo
          FROM ORDINI o
          JOIN TAVOLI t ON t.id_tavoli = o.id_tavoli
          JOIN PAGAMENTI p ON p.id_ordini = o.id_ordini
          ORDER BY p.data_ora_pagamento DESC")).ToList();
        }
    }
}
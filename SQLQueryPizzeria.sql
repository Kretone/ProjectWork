/* ---------------------------------------------------------------------
   1. Database
   --------------------------------------------------------------------- */
IF DB_ID('PizzeriaDB') IS NULL
    CREATE DATABASE PizzeriaDB;
GO

USE PizzeriaDB;
GO

/* ---------------------------------------------------------------------
   2. Eliminazione delle tabelle (se esistono)
   --------------------------------------------------------------------- */
DROP TABLE IF EXISTS PAGAMENTI;
DROP TABLE IF EXISTS MODIFICHE_RIGA;
DROP TABLE IF EXISTS RIGHE_ORDINI;
DROP TABLE IF EXISTS ORDINI;
DROP TABLE IF EXISTS LINK;
DROP TABLE IF EXISTS INGREDIENTI;
DROP TABLE IF EXISTS PIZZE;
DROP TABLE IF EXISTS TAVOLI;
GO


/* ---------------------------------------------------------------------
   3. Tabelle
   --------------------------------------------------------------------- */
CREATE TABLE TAVOLI (
    id_tavoli INT IDENTITY(1,1) PRIMARY KEY,
    numero_tavolo NVARCHAR(20) NOT NULL UNIQUE,
    posti_max INT NOT NULL DEFAULT 4,
    stato NVARCHAR(20) NOT NULL DEFAULT 'LIBERO' CHECK (stato IN ('LIBERO', 'OCCUPATO'))
);
GO

CREATE TABLE PIZZE (
    id_pizze INT IDENTITY(1,1) PRIMARY KEY,
    nome NVARCHAR(100) NOT NULL UNIQUE,
    prezzo_base DECIMAL(10, 2) NOT NULL
);
GO

CREATE TABLE INGREDIENTI (
    id_ingredienti INT IDENTITY(1,1) PRIMARY KEY,
    nome NVARCHAR(100) NOT NULL UNIQUE,
    prezzo_extra DECIMAL(10, 2) NOT NULL DEFAULT 0.00
);
GO

-- Ricetta: quali ingredienti ha ogni pizza
CREATE TABLE LINK (
    id_pizze INT NOT NULL,
    id_ingredienti INT NOT NULL,
    PRIMARY KEY (id_pizze, id_ingredienti),
    FOREIGN KEY (id_pizze) REFERENCES PIZZE(id_pizze),
    FOREIGN KEY (id_ingredienti) REFERENCES INGREDIENTI(id_ingredienti)
);
GO

-- Ciclo di vita: APERTO -> IN_CUCINA -> PRONTO -> PAGATO
CREATE TABLE ORDINI (
    id_ordini INT IDENTITY(1,1) PRIMARY KEY,
    id_tavoli INT NOT NULL,
    data_ora_creazione DATETIME2 NOT NULL DEFAULT GETDATE(),
    stato NVARCHAR(20) NOT NULL DEFAULT 'APERTO' CHECK (stato IN ('APERTO', 'IN_CUCINA', 'PRONTO', 'PAGATO')),
    totale DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    FOREIGN KEY (id_tavoli) REFERENCES TAVOLI(id_tavoli)
);
GO

-- Un tavolo può avere un solo ordine attivo (non ancora pagato)
CREATE UNIQUE INDEX UX_ORDINI_TavoloAttivo
ON ORDINI (id_tavoli)
WHERE stato <> 'PAGATO';
GO

-- Una riga per ogni pizza ordinata (due Margherite = due righe)
CREATE TABLE RIGHE_ORDINI (
    id_righe_ordini INT IDENTITY(1,1) PRIMARY KEY,
    id_ordini INT NOT NULL,
    id_pizze INT NOT NULL,
    prezzo_applicato DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (id_ordini) REFERENCES ORDINI(id_ordini),
    FOREIGN KEY (id_pizze) REFERENCES PIZZE(id_pizze)
);
GO

-- Ingredienti tolti o aggiunti a una singola pizza
CREATE TABLE MODIFICHE_RIGA (
    id_modifiche_riga INT IDENTITY(1,1) PRIMARY KEY,
    id_righe_ordini INT NOT NULL,
    id_ingredienti INT NOT NULL,
    tipo NVARCHAR(20) NOT NULL CHECK (tipo IN ('AGGIUNTA', 'RIMOZIONE')),
    sovrapprezzo_applicato DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    FOREIGN KEY (id_righe_ordini) REFERENCES RIGHE_ORDINI(id_righe_ordini),
    FOREIGN KEY (id_ingredienti) REFERENCES INGREDIENTI(id_ingredienti)
);
GO

-- Un solo pagamento per ordine
CREATE TABLE PAGAMENTI (
    id_pagamenti INT IDENTITY(1,1) PRIMARY KEY,
    id_ordini INT NOT NULL UNIQUE,
    data_ora_pagamento DATETIME2 NOT NULL DEFAULT GETDATE(),
    importo DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (id_ordini) REFERENCES ORDINI(id_ordini)
);
GO


/* ---------------------------------------------------------------------
   4. Dati di prova
   --------------------------------------------------------------------- */

-- Tavoli: all'inizio sono tutti liberi
INSERT INTO TAVOLI (numero_tavolo, posti_max) VALUES
('1', 2),
('2', 4),
('3', 4),
('4', 6),
('5', 6),
('6', 8);

-- Listino
INSERT INTO PIZZE (nome, prezzo_base) VALUES
('Margherita', 6.50),
('Marinara', 5.50),
('Diavola', 8.00),
('Prosciutto e Funghi', 8.50),
('Quattro Formaggi', 9.00),
('Capricciosa', 9.50),
('Bufalina', 9.00);

-- Ingredienti, con il sovrapprezzo quando si aggiungono come extra
INSERT INTO INGREDIENTI (nome, prezzo_extra) VALUES
('Pomodoro', 0.50),
('Mozzarella', 1.00),
('Basilico', 0.50),
('Aglio', 0.50),
('Origano', 0.50),
('Salame piccante', 1.50),
('Prosciutto cotto', 1.50),
('Funghi', 1.50),
('Gorgonzola', 1.50),
('Fontina', 1.50),
('Parmigiano', 1.00),
('Carciofi', 1.50),
('Olive nere', 1.00),
('Mozzarella di bufala', 2.50),
('Rucola', 1.00),
('Crudo di Parma', 2.50);

-- Ricette: si cercano pizza e ingredienti per nome
INSERT INTO LINK (id_pizze, id_ingredienti)
SELECT p.id_pizze, i.id_ingredienti
FROM PIZZE p
JOIN INGREDIENTI i ON
       (p.nome = 'Margherita'          AND i.nome IN ('Pomodoro', 'Mozzarella', 'Basilico'))
    OR (p.nome = 'Marinara'            AND i.nome IN ('Pomodoro', 'Aglio', 'Origano'))
    OR (p.nome = 'Diavola'             AND i.nome IN ('Pomodoro', 'Mozzarella', 'Salame piccante'))
    OR (p.nome = 'Prosciutto e Funghi' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Prosciutto cotto', 'Funghi'))
    OR (p.nome = 'Quattro Formaggi'    AND i.nome IN ('Mozzarella', 'Gorgonzola', 'Fontina', 'Parmigiano'))
    OR (p.nome = 'Capricciosa'         AND i.nome IN ('Pomodoro', 'Mozzarella', 'Prosciutto cotto', 'Funghi', 'Carciofi', 'Olive nere'))
    OR (p.nome = 'Bufalina'            AND i.nome IN ('Pomodoro', 'Mozzarella di bufala', 'Basilico'));

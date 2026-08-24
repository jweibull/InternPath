-- InternPath — fundamentos de SQL (etapa 13)
-- Rode em SQLite: sqlite3 internpath-lab.db < docs/sql/projects-documents.sql
-- Complete os TODOs e anexe o resultado no PR do bloco 4.

PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Documents;
DROP TABLE IF EXISTS Projects;

CREATE TABLE Projects (
    Id          TEXT PRIMARY KEY,
    Name        TEXT NOT NULL UNIQUE,
    Description TEXT,
    CreatedAt   TEXT NOT NULL
);

CREATE TABLE Documents (
    Id          TEXT PRIMARY KEY,
    ProjectId   TEXT NOT NULL,
    Filename    TEXT NOT NULL,
    Status      TEXT NOT NULL CHECK (Status IN ('Draft', 'Published')),
    CreatedAt   TEXT NOT NULL,
    FOREIGN KEY (ProjectId) REFERENCES Projects(Id)
);

CREATE INDEX IX_Documents_ProjectId ON Documents (ProjectId);

INSERT INTO Projects (Id, Name, Description, CreatedAt) VALUES
    ('11111111-1111-1111-1111-111111111111', 'Line A', 'Assembly line A', '2026-01-10T09:00:00Z'),
    ('22222222-2222-2222-2222-222222222222', 'Line B', 'Assembly line B', '2026-02-01T12:00:00Z');

INSERT INTO Documents (Id, ProjectId, Filename, Status, CreatedAt) VALUES
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '11111111-1111-1111-1111-111111111111', 'manual.pdf', 'Published', '2026-01-11T10:00:00Z'),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '11111111-1111-1111-1111-111111111111', 'draft.docx', 'Draft', '2026-01-12T11:00:00Z'),
    ('cccccccc-cccc-cccc-cccc-cccccccccccc', '22222222-2222-2222-2222-222222222222', 'schema.png', 'Published', '2026-02-02T08:00:00Z');

-- CRUD de referência
SELECT * FROM Projects;
SELECT * FROM Documents WHERE ProjectId = '11111111-1111-1111-1111-111111111111';

UPDATE Documents
SET Status = 'Published'
WHERE Id = 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb';

-- TODO 1: listar cada projeto com a quantidade de documentos
-- SELECT ...

-- TODO 2: documentos Published com o nome do projeto (JOIN)
-- SELECT ...

-- TODO 3: descomente e explique o erro de foreign key
-- INSERT INTO Documents (Id, ProjectId, Filename, Status, CreatedAt)
-- VALUES ('dddddddd-dddd-dddd-dddd-dddddddddddd', '00000000-0000-0000-0000-000000000000', 'orphan.txt', 'Draft', '2026-03-01T00:00:00Z');

-- TODO 4: tente apagar o projeto Line A. O que acontece com os documentos?
-- Na API do InternPath isso deve ser 409, não CASCADE.
-- DELETE FROM Projects WHERE Name = 'Line A';

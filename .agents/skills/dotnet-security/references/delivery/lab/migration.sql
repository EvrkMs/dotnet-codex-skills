SHOW server_version;
CREATE TABLE inventory(id int PRIMARY KEY,label text NOT NULL);
CREATE ROLE app LOGIN;
GRANT SELECT, INSERT, UPDATE ON inventory TO app;
SET ROLE app;
INSERT INTO inventory VALUES(1,'old');
RESET ROLE;
ALTER TABLE inventory ADD COLUMN color text DEFAULT 'grey';
SET ROLE app;
INSERT INTO inventory(id,label) VALUES(2,'old client');
INSERT INTO inventory(id,label,color) VALUES(3,'new client','green');
UPDATE inventory SET label='old client after rollback' WHERE id=3;
DO $$
BEGIN
 IF (SELECT count(*) FROM inventory WHERE color='grey')<>2 OR
    NOT EXISTS (SELECT FROM inventory WHERE id=3 AND color='green' AND label='old client after rollback')
 THEN RAISE EXCEPTION 'incompatible rollback'; END IF;
 RAISE NOTICE 'old writer, new writer, old writer after rollback passed';
END $$;
RESET ROLE;
BEGIN;
ALTER TABLE inventory DROP COLUMN label;
SET LOCAL ROLE app;
DO $$
BEGIN
 BEGIN
   INSERT INTO inventory(id,label) VALUES(4,'old client');
   RAISE EXCEPTION 'unexpected success after contract';
 EXCEPTION WHEN undefined_column THEN RAISE NOTICE 'early drop blocked rollback %', SQLSTATE;
 END;
END $$;
ROLLBACK;
SET ROLE app;
DO $$
BEGIN
 IF NOT EXISTS(SELECT FROM inventory WHERE id=3 AND color='green' AND label='old client after rollback')
 THEN RAISE EXCEPTION 'lost data'; END IF;
 RAISE NOTICE 'test DDL rolled back, data preserved';
END $$;

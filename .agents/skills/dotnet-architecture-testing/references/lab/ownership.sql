SELECT version();
CREATE ROLE orders_app;
CREATE SCHEMA stock;
CREATE TABLE stock.item(id int primary key);
INSERT INTO stock.item VALUES (1);
GRANT USAGE ON SCHEMA stock TO orders_app;
GRANT SELECT ON stock.item TO orders_app;
SET ROLE orders_app;
DO $$
BEGIN
 IF (SELECT count(*) FROM stock.item) <> 1 THEN RAISE EXCEPTION 'read failed'; END IF;
 BEGIN
   UPDATE stock.item SET id=2 WHERE id=1;
   RAISE EXCEPTION 'unexpected cross-module update';
 EXCEPTION WHEN insufficient_privilege THEN RAISE NOTICE 'update denied %', SQLSTATE;
 END;
END $$;
RESET ROLE;
GRANT UPDATE ON stock.item TO orders_app;
SET ROLE orders_app;
UPDATE stock.item SET id=2 WHERE id=1;
RESET ROLE;
REVOKE UPDATE ON stock.item FROM orders_app;
SET ROLE orders_app;
DO $$
BEGIN
 IF NOT EXISTS(SELECT FROM stock.item WHERE id=2) THEN RAISE EXCEPTION 'control failed'; END IF;
 IF has_table_privilege(current_user,'stock.item','UPDATE') THEN RAISE EXCEPTION 'grant retained'; END IF;
END $$;

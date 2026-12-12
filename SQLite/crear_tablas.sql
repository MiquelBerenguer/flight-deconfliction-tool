-- Tablas de la base de datos datos.sqlite (SimulatorForms/datos.sqlite)
CREATE TABLE IF NOT EXISTS usuarios (nombre varchar primary key, password varchar);
CREATE TABLE IF NOT EXISTS companias (nombre varchar primary key, telefono varchar, email varchar);

-- Compañias de los ficheros de ejemplo (datos de contacto inventados)
INSERT OR IGNORE INTO companias VALUES ('Iberia', '+34900000101', 'operaciones@iberia.example');
INSERT OR IGNORE INTO companias VALUES ('Vueling', '+34900000202', 'operaciones@vueling.example');
INSERT OR IGNORE INTO companias VALUES ('Ryanair', '+35310000303', 'operaciones@ryanair.example');
INSERT OR IGNORE INTO companias VALUES ('AirEuropa', '+34900000404', 'operaciones@aireuropa.example');

-- Usuario de prueba que muestra la pantalla de login
INSERT OR IGNORE INTO usuarios VALUES ('demo', 'demo');

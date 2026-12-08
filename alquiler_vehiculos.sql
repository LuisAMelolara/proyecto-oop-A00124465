-- =====================================================
-- Proyecto: Sistema de Alquiler de Vehiculos (PostgreSQL)
-- Estudiante: Luis A. Melo Lara - A00124465
-- Base de datos: crear primero con:  CREATE DATABASE alquiler_vehiculos;
-- Luego conectarse a ella y ejecutar este script completo.
-- =====================================================

-- Limpieza para poder re-ejecutar el script
DROP TABLE IF EXISTS alquileres CASCADE;
DROP TABLE IF EXISTS vehiculos CASCADE;
DROP TABLE IF EXISTS clientes CASCADE;
DROP TABLE IF EXISTS sucursales CASCADE;

-- =====================================================
-- PARTE 1: TABLAS
-- =====================================================

-- Sucursales de la empresa
CREATE TABLE sucursales (
    id_sucursal SERIAL PRIMARY KEY,
    nombre      VARCHAR(60) NOT NULL UNIQUE,
    ciudad      VARCHAR(50) NOT NULL,
    telefono    VARCHAR(20) NOT NULL
);

-- Clientes que alquilan
CREATE TABLE clientes (
    id_cliente     SERIAL PRIMARY KEY,
    nombre         VARCHAR(50) NOT NULL,
    apellido       VARCHAR(50) NOT NULL,
    cedula         VARCHAR(15) NOT NULL UNIQUE,
    telefono       VARCHAR(20) NOT NULL,
    email          VARCHAR(80) UNIQUE,
    fecha_registro DATE NOT NULL DEFAULT CURRENT_DATE
);

-- Vehiculos (tabla principal)
CREATE TABLE vehiculos (
    id_vehiculo SERIAL PRIMARY KEY,
    placa       VARCHAR(10) NOT NULL UNIQUE,
    marca       VARCHAR(30) NOT NULL,
    modelo      VARCHAR(30) NOT NULL,
    anio        INT NOT NULL CHECK (anio BETWEEN 2000 AND 2030),
    categoria   VARCHAR(20) NOT NULL
                CHECK (categoria IN ('Economico','Sedan','SUV','Camioneta')),
    precio_dia  NUMERIC(10,2) NOT NULL CHECK (precio_dia > 0),
    estado      VARCHAR(20) NOT NULL DEFAULT 'Disponible'
                CHECK (estado IN ('Disponible','Alquilado','Mantenimiento')),
    id_sucursal INT NOT NULL REFERENCES sucursales(id_sucursal)
);

-- Tabla intermedia: relacion muchos a muchos entre clientes y vehiculos
-- (un cliente alquila muchos vehiculos y un vehiculo es alquilado por muchos clientes)
CREATE TABLE alquileres (
    id_alquiler  SERIAL PRIMARY KEY,
    id_cliente   INT NOT NULL REFERENCES clientes(id_cliente),
    id_vehiculo  INT NOT NULL REFERENCES vehiculos(id_vehiculo),
    id_sucursal  INT NOT NULL REFERENCES sucursales(id_sucursal),
    fecha_inicio DATE NOT NULL,
    fecha_fin    DATE NOT NULL,
    total        NUMERIC(10,2) NOT NULL CHECK (total >= 0),
    estado       VARCHAR(20) NOT NULL DEFAULT 'Activo'
                 CHECK (estado IN ('Activo','Finalizado','Cancelado')),
    CHECK (fecha_fin >= fecha_inicio)
);

-- =====================================================
-- PARTE 2: DATOS (8 registros minimo por tabla)
-- =====================================================

INSERT INTO sucursales (nombre, ciudad, telefono) VALUES
('Aeropuerto Las Americas', 'Santo Domingo', '809-555-0101'),
('Piantini',                'Santo Domingo', '809-555-0102'),
('Santiago Centro',         'Santiago',      '809-555-0103'),
('Punta Cana',              'Higuey',        '809-555-0104'),
('Puerto Plata',            'Puerto Plata',  '809-555-0105'),
('La Romana',               'La Romana',     '809-555-0106'),
('Samana',                  'Samana',        '809-555-0107'),
('San Cristobal',           'San Cristobal', '809-555-0108');

INSERT INTO clientes (nombre, apellido, cedula, telefono, email, fecha_registro) VALUES
('Carlos',  'Perez',     '001-0000001-1', '809-111-0001', 'carlos.perez@mail.com',  '2026-01-15'),
('Maria',   'Gomez',     '001-0000002-2', '809-111-0002', 'maria.gomez@mail.com',   '2026-02-10'),
('Juan',    'Rodriguez', '001-0000003-3', '809-111-0003', 'juan.rodriguez@mail.com','2026-03-05'),
('Ana',     'Martinez',  '001-0000004-4', '809-111-0004', 'ana.martinez@mail.com',  '2026-04-20'),
('Pedro',   'Sanchez',   '001-0000005-5', '809-111-0005', 'pedro.sanchez@mail.com', '2026-05-12'),
('Laura',   'Diaz',      '001-0000006-6', '809-111-0006', 'laura.diaz@mail.com',    '2026-06-01'),
('Miguel',  'Torres',    '001-0000007-7', '809-111-0007', 'miguel.torres@mail.com', '2026-07-18'),
('Sofia',   'Ramirez',   '001-0000008-8', '809-111-0008', 'sofia.ramirez@mail.com', '2026-08-25');

INSERT INTO vehiculos (placa, marca, modelo, anio, categoria, precio_dia, estado, id_sucursal) VALUES
('A123456', 'Toyota',     'Corolla', 2022, 'Sedan',     45.00, 'Disponible',    1),
('G234567', 'Honda',      'CR-V',    2023, 'SUV',       70.00, 'Alquilado',     2),
('A345678', 'Hyundai',    'Tucson',  2021, 'SUV',       65.00, 'Disponible',    3),
('L456789', 'Kia',        'Picanto', 2022, 'Economico', 30.00, 'Disponible',    4),
('A567890', 'Toyota',     'Hilux',   2023, 'Camioneta', 85.00, 'Alquilado',     1),
('G678901', 'Nissan',     'Versa',   2020, 'Sedan',     40.00, 'Mantenimiento', 5),
('A789012', 'Chevrolet',  'Spark',   2021, 'Economico', 28.00, 'Disponible',    6),
('L890123', 'Mitsubishi', 'Montero', 2024, 'SUV',       95.00, 'Disponible',    7);

INSERT INTO alquileres (id_cliente, id_vehiculo, id_sucursal, fecha_inicio, fecha_fin, total, estado) VALUES
(1, 1, 1, '2026-09-01', '2026-09-04', 135.00, 'Finalizado'),
(2, 2, 2, '2026-11-28', '2026-12-12', 980.00, 'Activo'),
(3, 3, 3, '2026-09-10', '2026-09-15', 325.00, 'Finalizado'),
(4, 4, 4, '2026-10-05', '2026-10-12', 210.00, 'Finalizado'),
(5, 5, 1, '2026-12-05', '2026-12-15', 850.00, 'Activo'),
(1, 3, 3, '2026-10-20', '2026-10-23', 195.00, 'Finalizado'),
(2, 1, 1, '2026-10-01', '2026-10-03',  90.00, 'Finalizado'),
(6, 7, 6, '2026-11-01', '2026-11-08', 196.00, 'Finalizado'),
(7, 4, 4, '2026-11-15', '2026-11-17',  60.00, 'Cancelado'),
(3, 2, 2, '2026-08-15', '2026-08-20', 350.00, 'Finalizado');

-- =====================================================
-- PARTE 3: CONSULTAS SELECT
-- =====================================================

-- 1) WHERE: vehiculos disponibles
SELECT id_vehiculo, placa, marca, modelo, precio_dia
FROM vehiculos
WHERE estado = 'Disponible';

-- 2) ORDER BY: vehiculos del mas caro al mas barato
SELECT marca, modelo, categoria, precio_dia
FROM vehiculos
ORDER BY precio_dia DESC;

-- 3) WHERE con varias condiciones: SUV disponibles de menos de 80 por dia
SELECT marca, modelo, anio, precio_dia
FROM vehiculos
WHERE categoria = 'SUV' AND estado = 'Disponible' AND precio_dia < 80
ORDER BY precio_dia;

-- 4) GROUP BY: cantidad de vehiculos y precio promedio por categoria
SELECT categoria, COUNT(*) AS cantidad, ROUND(AVG(precio_dia), 2) AS precio_promedio
FROM vehiculos
GROUP BY categoria
ORDER BY cantidad DESC;

-- 5) GROUP BY + HAVING: clientes con 2 o mas alquileres
SELECT c.nombre, c.apellido, COUNT(a.id_alquiler) AS total_alquileres
FROM clientes c
INNER JOIN alquileres a ON a.id_cliente = c.id_cliente
GROUP BY c.id_cliente, c.nombre, c.apellido
HAVING COUNT(a.id_alquiler) >= 2;

-- 6) INNER JOIN: detalle de alquileres (cliente + vehiculo + sucursal)
SELECT a.id_alquiler,
       c.nombre || ' ' || c.apellido AS cliente,
       v.marca || ' ' || v.modelo    AS vehiculo,
       s.nombre                      AS sucursal,
       a.fecha_inicio, a.fecha_fin, a.total, a.estado
FROM alquileres a
INNER JOIN clientes   c ON c.id_cliente  = a.id_cliente
INNER JOIN vehiculos  v ON v.id_vehiculo = a.id_vehiculo
INNER JOIN sucursales s ON s.id_sucursal = a.id_sucursal
ORDER BY a.fecha_inicio;

-- 7) LEFT JOIN: cantidad de vehiculos por sucursal (incluye sucursales sin vehiculos)
SELECT s.nombre AS sucursal, COUNT(v.id_vehiculo) AS vehiculos
FROM sucursales s
LEFT JOIN vehiculos v ON v.id_sucursal = s.id_sucursal
GROUP BY s.nombre
ORDER BY vehiculos DESC;

-- 8) LEFT JOIN: clientes que nunca han alquilado
SELECT c.nombre, c.apellido, c.email
FROM clientes c
LEFT JOIN alquileres a ON a.id_cliente = c.id_cliente
WHERE a.id_alquiler IS NULL;

-- 9) LEFT JOIN: vehiculos que nunca han sido alquilados
SELECT v.placa, v.marca, v.modelo, v.estado
FROM vehiculos v
LEFT JOIN alquileres a ON a.id_vehiculo = v.id_vehiculo
WHERE a.id_alquiler IS NULL;

-- 10) SUBCONSULTA: vehiculos con precio mayor al promedio general
SELECT marca, modelo, precio_dia
FROM vehiculos
WHERE precio_dia > (SELECT AVG(precio_dia) FROM vehiculos)
ORDER BY precio_dia DESC;

-- 11) SUBCONSULTA con IN: clientes que han alquilado alguna SUV
SELECT nombre, apellido
FROM clientes
WHERE id_cliente IN (
    SELECT a.id_cliente
    FROM alquileres a
    INNER JOIN vehiculos v ON v.id_vehiculo = a.id_vehiculo
    WHERE v.categoria = 'SUV'
);

-- 12) SUM + GROUP BY + HAVING: ingresos por sucursal (sin cancelados) mayores a 300
SELECT s.nombre AS sucursal, COUNT(*) AS alquileres, SUM(a.total) AS ingresos
FROM alquileres a
INNER JOIN sucursales s ON s.id_sucursal = a.id_sucursal
WHERE a.estado <> 'Cancelado'
GROUP BY s.nombre
HAVING SUM(a.total) > 300
ORDER BY ingresos DESC;

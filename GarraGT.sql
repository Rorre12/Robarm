CREATE DATABASE GarraGT;
USE GarraGT;

CREATE TABLE activacion (
    id_activacion_de_garra INT AUTO_INCREMENT PRIMARY KEY,
    nombre_operador VARCHAR(50),
    fecha DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE objeto (
    id_objeto INT AUTO_INCREMENT PRIMARY KEY,
    id_activacion_de_garra INT,
    nombre_objeto VARCHAR(50),
    fecha_registro DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_activacion_de_garra) REFERENCES activacion(id_activacion_de_garra)
);

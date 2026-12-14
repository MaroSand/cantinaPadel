-- Permite dar de alta canchas sin crear un producto asociado.
-- Conserva los productos y vínculos existentes para no afectar datos históricos.
USE cantina_padel;

ALTER TABLE canchas
    MODIFY COLUMN id_producto INT NULL;
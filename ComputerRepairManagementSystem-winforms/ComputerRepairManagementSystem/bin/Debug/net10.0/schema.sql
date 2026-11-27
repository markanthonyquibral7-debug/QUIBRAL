-- Computer Repair Management System - MySQL schema + seed data.
-- Safe to run repeatedly. The console app also runs this file automatically on startup.

CREATE DATABASE IF NOT EXISTS crms CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE crms;

CREATE TABLE IF NOT EXISTS technicians (
    tech_id   VARCHAR(20)  NOT NULL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS customers (
    customer_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name   VARCHAR(100) NOT NULL,
    phone       VARCHAR(30)  NULL,
    email       VARCHAR(100) NULL
);

CREATE TABLE IF NOT EXISTS repair_tickets (
    ticket_number  VARCHAR(30)   NOT NULL PRIMARY KEY,
    customer_id    INT           NOT NULL,
    device_model   VARCHAR(100)  NOT NULL,
    status         VARCHAR(30)   NOT NULL DEFAULT 'Diagnosing',
    estimated_cost DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    updated_by     VARCHAR(20)   NULL,
    created_at     TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_ticket_customer FOREIGN KEY (customer_id) REFERENCES customers (customer_id),
    CONSTRAINT fk_ticket_tech     FOREIGN KEY (updated_by)  REFERENCES technicians (tech_id)
);

-- Seed data (matches the old hard-coded defaults)
INSERT IGNORE INTO technicians (tech_id, full_name) VALUES ('TECH101', 'Default Technician');

INSERT INTO customers (customer_id, full_name)
VALUES (1, 'Mark John')
ON DUPLICATE KEY UPDATE full_name = full_name;

INSERT IGNORE INTO repair_tickets (ticket_number, customer_id, device_model, status, estimated_cost)
VALUES ('REP-2026-001', 1, 'Dell XPS 15', 'Diagnosing', 150.00);

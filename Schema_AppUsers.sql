-- Run after importing Dump20260312.sql into MySQL (database: ecommerce_db).
-- Adds application users for authentication and user management.

USE ecommerce_db;

CREATE TABLE IF NOT EXISTS app_users (
  user_id INT NOT NULL AUTO_INCREMENT,
  username VARCHAR(50) NOT NULL,
  email VARCHAR(100) NOT NULL,
  password_hash VARCHAR(255) NOT NULL,
  full_name VARCHAR(100) NOT NULL,
  role ENUM('Admin','User') NOT NULL DEFAULT 'User',
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id),
  UNIQUE KEY uk_app_users_username (username),
  UNIQUE KEY uk_app_users_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Default admin: username admin / password Admin123! (BCrypt, change after first login)
INSERT INTO app_users (username, email, password_hash, full_name, role, is_active)
VALUES (
  'admin',
  'admin@informationsystem.local',
  '$2b$12$EW8TwpGCY7X39a7R3XPgzuN9rZcgkl4UHOpOHOzHF8zCPnM1GKcvG',
  'System Administrator',
  'Admin',
  1
)
ON DUPLICATE KEY UPDATE username = username;

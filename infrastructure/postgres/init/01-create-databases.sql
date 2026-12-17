-- Création des bases de données par service (Database per Service)
CREATE DATABASE alp_identity;
CREATE DATABASE alp_tenant;
CREATE DATABASE alp_project;
CREATE DATABASE alp_ingestion;
CREATE DATABASE alp_processing;
CREATE DATABASE alp_audit;
CREATE DATABASE alp_integrity;
CREATE DATABASE alp_policy;
CREATE DATABASE alp_query;
CREATE DATABASE alp_reporting;

-- Utilisateur applicatif (optionnel, pour la production utiliser des comptes dédiés)
-- GRANT ALL PRIVILEGES ON DATABASE alp_identity TO alp;

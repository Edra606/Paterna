-- Creates an empty PharmaKos database with the four roles.
-- It is the same structure that the old Sequelize migrations produced,
-- so you do NOT need it if you already have a working pharmkos database.

CREATE DATABASE IF NOT EXISTS pharmkos CHARACTER SET utf8mb4;
USE pharmkos;

CREATE TABLE `Roles` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_name` varchar(50) NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `role_name` (`role_name`)
) ENGINE=InnoDB;

CREATE TABLE `Users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `email` varchar(150) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB;

CREATE TABLE `UserRoles` (
  `user_role_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `role_id` int NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`user_role_id`),
  UNIQUE KEY `unique_user_role` (`user_id`,`role_id`),
  KEY `role_id` (`role_id`),
  CONSTRAINT `UserRoles_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `UserRoles_ibfk_2` FOREIGN KEY (`role_id`) REFERENCES `Roles` (`role_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Administrators` (
  `administrator_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `department` varchar(100) NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`administrator_id`),
  UNIQUE KEY `user_id` (`user_id`),
  CONSTRAINT `Administrators_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Customers` (
  `customer_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `address` varchar(255) NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`customer_id`),
  UNIQUE KEY `user_id` (`user_id`),
  CONSTRAINT `Customers_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Pharmacies` (
  `license_id` int NOT NULL,
  `name` varchar(150) NOT NULL,
  `business_number` varchar(50) NOT NULL,
  `logo` varchar(255) DEFAULT NULL,
  `location` varchar(255) NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  `user_id` int DEFAULT NULL,
  PRIMARY KEY (`license_id`),
  UNIQUE KEY `business_number` (`business_number`),
  UNIQUE KEY `user_id` (`user_id`),
  CONSTRAINT `Pharmacies_user_id_foreign_idx` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Branches` (
  `branch_id` int NOT NULL AUTO_INCREMENT,
  `branch_name` varchar(150) NOT NULL,
  `license` int NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT '1',
  `address` varchar(255) NOT NULL,
  `phone_number` varchar(30) NOT NULL,
  `license_image` varchar(255) DEFAULT NULL,
  `pharmacy_id` int NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`branch_id`),
  KEY `pharmacy_id` (`pharmacy_id`),
  CONSTRAINT `Branches_ibfk_1` FOREIGN KEY (`pharmacy_id`) REFERENCES `Pharmacies` (`license_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Pharmacists` (
  `pharmacist_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int NOT NULL,
  `status` enum('pending','approved','rejected') NOT NULL DEFAULT 'pending',
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  `branch_id` int DEFAULT NULL,
  PRIMARY KEY (`pharmacist_id`),
  UNIQUE KEY `user_id` (`user_id`),
  KEY `Pharmacists_branch_id_foreign_idx` (`branch_id`),
  CONSTRAINT `Pharmacists_branch_id_foreign_idx` FOREIGN KEY (`branch_id`) REFERENCES `Branches` (`branch_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `Pharmacists_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Categories` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `description` varchar(255) NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB;

CREATE TABLE `Medicines` (
  `medicine_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(150) NOT NULL,
  `miligrams` int NOT NULL,
  `description` varchar(255) NOT NULL,
  `category_id` int NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`medicine_id`),
  KEY `category_id` (`category_id`),
  CONSTRAINT `Medicines_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `Categories` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `BranchMedicines` (
  `id` int NOT NULL AUTO_INCREMENT,
  `branch_id` int NOT NULL,
  `medicine_id` int NOT NULL,
  `quantity` int NOT NULL DEFAULT '0',
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `unique_branch_medicine` (`branch_id`,`medicine_id`),
  KEY `medicine_id` (`medicine_id`),
  CONSTRAINT `BranchMedicines_ibfk_1` FOREIGN KEY (`branch_id`) REFERENCES `Branches` (`branch_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `BranchMedicines_ibfk_2` FOREIGN KEY (`medicine_id`) REFERENCES `Medicines` (`medicine_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `WorkSchedules` (
  `schedule_id` int NOT NULL AUTO_INCREMENT,
  `open_hour` time NOT NULL,
  `closing_hour` time NOT NULL,
  `day` varchar(255) NOT NULL,
  `branch_id` int NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`schedule_id`),
  KEY `branch_id` (`branch_id`),
  CONSTRAINT `WorkSchedules_ibfk_1` FOREIGN KEY (`branch_id`) REFERENCES `Branches` (`branch_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Favorites` (
  `user_id` int NOT NULL,
  `medicine_id` int NOT NULL,
  PRIMARY KEY (`user_id`,`medicine_id`),
  KEY `medicine_id` (`medicine_id`),
  CONSTRAINT `Favorites_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `Users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `Favorites_ibfk_2` FOREIGN KEY (`medicine_id`) REFERENCES `Medicines` (`medicine_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Reports` (
  `id` int NOT NULL AUTO_INCREMENT,
  `report_type` varchar(255) NOT NULL,
  `description` varchar(255) NOT NULL,
  `customer_id` int NOT NULL,
  `medicine_id` int DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  KEY `Reports_medicine_id_foreign_idx` (`medicine_id`),
  CONSTRAINT `Reports_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `Customers` (`customer_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `Reports_medicine_id_foreign_idx` FOREIGN KEY (`medicine_id`) REFERENCES `Medicines` (`medicine_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Reminders` (
  `id` int NOT NULL AUTO_INCREMENT,
  `description` varchar(255) NOT NULL,
  `customer_id` int NOT NULL,
  `medicine_id` int DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `customer_id` (`customer_id`),
  KEY `Reminders_medicine_id_foreign_idx` (`medicine_id`),
  CONSTRAINT `Reminders_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `Customers` (`customer_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `Reminders_medicine_id_foreign_idx` FOREIGN KEY (`medicine_id`) REFERENCES `Medicines` (`medicine_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Contacts` (
  `contact_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `email` varchar(150) NOT NULL,
  `message` text NOT NULL,
  `createdAt` datetime NOT NULL,
  `updatedAt` datetime NOT NULL,
  PRIMARY KEY (`contact_id`)
) ENGINE=InnoDB;

INSERT INTO `Roles` (`role_name`, `createdAt`, `updatedAt`) VALUES
  ('admin', UTC_TIMESTAMP(), UTC_TIMESTAMP()),
  ('pharmacy', UTC_TIMESTAMP(), UTC_TIMESTAMP()),
  ('pharmacist', UTC_TIMESTAMP(), UTC_TIMESTAMP()),
  ('customer', UTC_TIMESTAMP(), UTC_TIMESTAMP());

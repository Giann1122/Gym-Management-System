-- MySQL dump 10.13  Distrib 8.0.38, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: gym
-- ------------------------------------------------------
-- Server version	8.0.38

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `address`
--

DROP TABLE IF EXISTS `address`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `address` (
  `idaddresss` int NOT NULL AUTO_INCREMENT,
  `person_id` int DEFAULT NULL,
  `street` varchar(45) DEFAULT NULL,
  `city` varchar(45) DEFAULT NULL,
  `province` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idaddresss`),
  KEY `fk_address_person_idx` (`person_id`),
  CONSTRAINT `fk_address_person` FOREIGN KEY (`person_id`) REFERENCES `person` (`idperson`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=55 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `address`
--

LOCK TABLES `address` WRITE;
/*!40000 ALTER TABLE `address` DISABLE KEYS */;
INSERT INTO `address` VALUES (13,1,'fasf fsafsfa','gasfa yha','fas agaqrwqr'),(15,2,'ga','ba','da'),(38,94,'roxas','digos ','davao del sur'),(39,95,'lapu-lapu','digos','davao del sur'),(41,97,'mabini','digos','davao del sur'),(47,103,'asgas','sfasc','gasaf'),(53,109,'roxas','digos','davao del sur');
/*!40000 ALTER TABLE `address` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipment`
--

DROP TABLE IF EXISTS `equipment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipment` (
  `idequipment` int NOT NULL AUTO_INCREMENT,
  `equipment_name` varchar(45) DEFAULT NULL,
  `description` varchar(100) DEFAULT NULL,
  `muscle_used` varchar(45) DEFAULT NULL,
  `delivery_date` date DEFAULT NULL,
  `cost` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idequipment`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipment`
--

LOCK TABLES `equipment` WRITE;
/*!40000 ALTER TABLE `equipment` DISABLE KEYS */;
INSERT INTO `equipment` VALUES (1,'dumbbell','used lifting for gaining muscle','bicep','2024-02-06','1000'),(2,'barbell','for lifting and gaining muscle','arms and legs','2024-12-10','1000'),(3,'leg press','use for legs','quads','2024-12-19','2000');
/*!40000 ALTER TABLE `equipment` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `gymtime`
--

DROP TABLE IF EXISTS `gymtime`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `gymtime` (
  `idgymtimee` int NOT NULL AUTO_INCREMENT,
  `person_id` int DEFAULT NULL,
  `gym_start` varchar(45) DEFAULT NULL,
  `gym_end` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idgymtimee`),
  KEY `fk_gymtimee_person_idx` (`person_id`),
  CONSTRAINT `fk_gymtimee_person` FOREIGN KEY (`person_id`) REFERENCES `person` (`idperson`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=61 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `gymtime`
--

LOCK TABLES `gymtime` WRITE;
/*!40000 ALTER TABLE `gymtime` DISABLE KEYS */;
INSERT INTO `gymtime` VALUES (30,1,'7:00AM','10:00AM'),(32,2,'6:00AM ','8:00AM'),(52,94,'7:00AM','9:00AM'),(59,109,'6:00AM ','8:00AM');
/*!40000 ALTER TABLE `gymtime` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `member`
--

DROP TABLE IF EXISTS `member`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `member` (
  `idmemberr` int NOT NULL AUTO_INCREMENT,
  `person_id` int NOT NULL,
  `gymtime_id` int NOT NULL,
  `join_date` date DEFAULT NULL,
  `membership` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idmemberr`),
  KEY `fk_member_person_idx` (`person_id`),
  KEY `fk_member_gymtime_idx` (`gymtime_id`),
  CONSTRAINT `fk_member_gymtime` FOREIGN KEY (`gymtime_id`) REFERENCES `gymtime` (`idgymtimee`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_member_person` FOREIGN KEY (`person_id`) REFERENCES `person` (`idperson`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=44 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `member`
--

LOCK TABLES `member` WRITE;
/*!40000 ALTER TABLE `member` DISABLE KEYS */;
INSERT INTO `member` VALUES (14,1,30,'2024-12-16','2 Month'),(36,94,52,'2024-10-24','2 Month'),(42,109,59,'2024-12-18','1 Month');
/*!40000 ALTER TABLE `member` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `person`
--

DROP TABLE IF EXISTS `person`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `person` (
  `idperson` int NOT NULL AUTO_INCREMENT,
  `firstname` varchar(45) NOT NULL,
  `lastname` varchar(45) NOT NULL,
  `gender` varchar(45) DEFAULT NULL,
  `date_of_birth` varchar(45) NOT NULL,
  `mobile` bigint NOT NULL,
  `email` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idperson`),
  UNIQUE KEY `mobile_UNIQUE` (`mobile`),
  UNIQUE KEY `email_UNIQUE` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=111 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `person`
--

LOCK TABLES `person` WRITE;
/*!40000 ALTER TABLE `person` DISABLE KEYS */;
INSERT INTO `person` VALUES (1,'asfas','gasasf','Male','2024-12-16',16125261,'sgasgas@gmail.com'),(2,'aba','ada','Male','2024-12-17',53252,'adaba@gmail.com'),(94,'garen','hail','Female','2000-03-02',9517658256,'garen@gmail.com'),(95,'leona','cruz','Female','1995-03-09',9519658135,'leona@gmail.com'),(97,'ziggs','lee','Male','2010-02-05',9582386723,'ziggs@gmail.com'),(103,'ashgaksgh','ahasgafaf','Male','2024-12-17',616162,'gasgaga'),(109,'carl','rehang','Male','2020-03-04',64156,'uafhas');
/*!40000 ALTER TABLE `person` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `staff`
--

DROP TABLE IF EXISTS `staff`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `staff` (
  `idstaaff` int NOT NULL AUTO_INCREMENT,
  `person_id` int DEFAULT NULL,
  `join_date` date DEFAULT NULL,
  `work_start` varchar(45) DEFAULT NULL,
  `work_end` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idstaaff`),
  KEY `fk_staff_person_idx` (`person_id`),
  CONSTRAINT `fk_staff_person` FOREIGN KEY (`person_id`) REFERENCES `person` (`idperson`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `staff`
--

LOCK TABLES `staff` WRITE;
/*!40000 ALTER TABLE `staff` DISABLE KEYS */;
INSERT INTO `staff` VALUES (7,95,'2024-10-16','6:00AM ','8:00AM'),(9,97,'2024-10-11','6:00AM ','8:00AM'),(11,103,'2024-12-17','6:00AM ','2:00PM');
/*!40000 ALTER TABLE `staff` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-09-27 16:21:23

-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1:3306
-- Létrehozás ideje: 2026. Dec 02. 07:00
-- Kiszolgáló verziója: 8.4.7
-- PHP verzió: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `gymdb`
--
CREATE DATABASE IF NOT EXISTS `gymdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `gymdb`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `lessons`
--

DROP TABLE IF EXISTS `lessons`;
CREATE TABLE IF NOT EXISTS `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int NOT NULL,
  `Level` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- A tábla adatainak kiíratása `lessons`
--

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab778', 'Lesson 8', 'Molnár Lilla', 60, 8, '2026-10-01 16:43:45'),
('13e0f829-3f8d-5937-b142-d17b1ea036a3', 'Lesson 3', 'Szabó Gergő', 90, 3, '2026-10-08 07:46:13'),
('42342b60-476d-5ec3-8853-230fe5389142', 'Lesson 2', 'Nagy Réka', 60, 2, '2026-01-06 08:23:30'),
('49aece7e-4543-5b62-b8ef-5f0467456b26', 'Lesson 6', 'Varga Dóra', 90, 6, '2026-09-22 17:13:11'),
('72635986-3dd2-5f26-8b1c-566020cda835', 'Lesson 5', 'Horváth Zsolt', 60, 5, '2026-01-07 19:13:10'),
('8f846b14-f51b-5a21-bbf4-656c4800cd87', 'Lesson 7', 'Kovács Máté', 30, 7, '2026-07-06 09:16:04'),
('9938d729-8a2c-5fe8-8d01-66d0d5189354', 'Lesson 4', 'Tóth Anita', 30, 4, '2026-02-05 16:39:28'),
('f1e5de03-0002-5501-95d0-a7e00188fc31', 'Lesson 1', 'Kiss Péter', 30, 1, '2026-05-24 12:50:44');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `memberlesson`
--

DROP TABLE IF EXISTS `memberlesson`;
CREATE TABLE IF NOT EXISTS `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL,
  PRIMARY KEY (`MemberId`,`LessonId`),
  KEY `fk_memberlesson_lesson` (`LessonId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- A tábla adatainak kiíratása `memberlesson`
--

INSERT INTO `memberlesson` (`MemberId`, `LessonId`) VALUES
('42342b60-476d-5ec3-8853-230fe538914e', '13e0f829-3f8d-5937-b142-d17b1ea036a3'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', '42342b60-476d-5ec3-8853-230fe5389142'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', '72635986-3dd2-5f26-8b1c-566020cda835'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', '9938d729-8a2c-5fe8-8d01-66d0d5189354'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'f1e5de03-0002-5501-95d0-a7e00188fc31'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'f1e5de03-0002-5501-95d0-a7e00188fc31');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `members`
--

DROP TABLE IF EXISTS `members`;
CREATE TABLE IF NOT EXISTS `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- A tábla adatainak kiíratása `members`
--

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44');

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD CONSTRAINT `fk_memberlesson_lesson` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_memberlesson_member` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Ápr 12. 20:24
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `mope`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `termekek`
--

CREATE TABLE `termekek` (
  `termekszam` bigint(20) NOT NULL,
  `csoport_azon` bigint(20) NOT NULL,
  `nev` varchar(255) NOT NULL,
  `leiras` varchar(255) NOT NULL,
  `raktaron` varchar(255) NOT NULL,
  `berleti_kod` bigint(20) NOT NULL,
  `kaucio` bigint(20) NOT NULL,
  `suly` double NOT NULL,
  `meret` double NOT NULL,
  `nettoar` bigint(20) NOT NULL,
  `afa_kod` bigint(20) NOT NULL,
  `kedvezmeny` bigint(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `termekek`
--

INSERT INTO `termekek` (`termekszam`, `csoport_azon`, `nev`, `leiras`, `raktaron`, `berleti_kod`, `kaucio`, `suly`, `meret`, `nettoar`, `afa_kod`, `kedvezmeny`) VALUES
(1001, 1, 'Csavarozó cucc', 'ez az izé nagyon jó valamire amire kell hasznalni idk man nem tudom mi ez csak kell a szveg mert ki kell  toltenm ezt a cuccot :)', 'igen', 1, 20000, 15.5, 1.2, 30000, 1, 0),
(1002, 1, 'Parkside Ütvefúró', '- Hatékony pneumatikus ütőmechanizmus\r\n- Központi választókapcsoló minden funkcióhoz\r\n- Nyomógombos kapcsoló állítókerékkel a fordulatszám behatárolásához\r\n- Rögzíthető gyorstokmány\r\n- Csúszásgátló markolat\r\n- Hálózati csatlakozó működésjelző fénnyel', 'igen', 1, 5000, 1.2, 0.3, 8000, 1, 10),
(1003, 1, 'Parkside láncfűrész', 'ez is fasza brrr brrrr', 'igen', 1, 20000, 15.5, 1.2, 30000, 1, 0),
(1004, 1, 'Bosch flex', 'fasza', 'igen', 1, 5000, 1.2, 0.3, 8000, 1, 10),
(1005, 2, 'Force kis markoló', 'ez a legjobb markolo fr', 'igen', 2, 15000, 4.8, 0.6, 142000, 1, 5),
(2001, 1, 'Ipari vasaló', 'ezt se tuom mi ez majd megnézem de most megint kell a szöveg ctrl c kellet volna baszki :(', 'igen', 2, 15000, 4.8, 0.6, 20000, 1, 5);

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `termekek`
--
ALTER TABLE `termekek`
  ADD PRIMARY KEY (`termekszam`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

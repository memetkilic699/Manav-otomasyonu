-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1:3306
-- Üretim Zamanı: 13 Ara 2026, 16:11:20
-- Sunucu sürümü: 8.4.7
-- PHP Sürümü: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET FOREIGN_KEY_CHECKS = 0;
START TRANSACTION;
SET time_zone = "+00:00";

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `manav_otomasyon` (başka bilgisayarda yoksa otomatik oluşturur ve seçer)
--
CREATE DATABASE IF NOT EXISTS `manav_otomasyon`
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
USE `manav_otomasyon`;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kategoriler`
--

DROP TABLE IF EXISTS `kategoriler`;
CREATE TABLE IF NOT EXISTS `kategoriler` (
  `kategori_id` int UNSIGNED NOT NULL AUTO_INCREMENT,
  `kategori_adi` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  PRIMARY KEY (`kategori_id`),
  UNIQUE KEY `kategori_adi` (`kategori_adi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kullanicilar`
--

DROP TABLE IF EXISTS `kullanicilar`;
CREATE TABLE IF NOT EXISTS `kullanicilar` (
  `kullanici_id` int UNSIGNED NOT NULL AUTO_INCREMENT,
  `kullanici_adi` varchar(50) COLLATE utf8mb4_turkish_ci NOT NULL,
  `ad_soyad` varchar(100) COLLATE utf8mb4_turkish_ci NOT NULL,
  `sifre_hash` varchar(128) COLLATE utf8mb4_turkish_ci NOT NULL,
  `rol` varchar(20) COLLATE utf8mb4_turkish_ci NOT NULL DEFAULT 'Kasiyer',
  `aktif` tinyint(1) NOT NULL DEFAULT '1',
  `son_giris` datetime DEFAULT NULL,
  PRIMARY KEY (`kullanici_id`),
  UNIQUE KEY `kullanici_adi` (`kullanici_adi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `personeller`
--

DROP TABLE IF EXISTS `personeller`;
CREATE TABLE IF NOT EXISTS `personeller` (
  `id` int NOT NULL AUTO_INCREMENT,
  `ad_soyad` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `kullanici_adi` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `sifre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rol` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Personel',
  `telefon` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `aktif` tinyint(1) NOT NULL DEFAULT '1',
  `olusturma_tarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_personel_kullanici` (`kullanici_adi`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `personeller`
--

INSERT INTO `personeller` (`id`, `ad_soyad`, `kullanici_adi`, `sifre`, `rol`, `telefon`, `aktif`, `olusturma_tarihi`) VALUES
(1, 'Sistem Yoneticisi', 'admin', '1234', 'Yonetici', '05000000000', 1, '2026-12-13 15:26:51'),
(2, 'murat aydın', 'murat', '123456', 'Kasiyer', NULL, 1, '2026-12-13 15:31:44'),
(4, 'murat', 'memo', '12345', 'Kasiyer', NULL, 1, '2026-12-13 17:49:09');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `satislar`
--

DROP TABLE IF EXISTS `satislar`;
CREATE TABLE IF NOT EXISTS `satislar` (
  `id` int NOT NULL AUTO_INCREMENT,
  `personel_id` int DEFAULT NULL,
  `toplam_tutar` decimal(10,2) NOT NULL DEFAULT '0.00',
  `odeme_turu` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Nakit',
  `alinan_tutar` decimal(10,2) DEFAULT NULL,
  `para_ustu` decimal(10,2) DEFAULT NULL,
  `satis_tarihi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_satislar_personel` (`personel_id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `satislar`
--

INSERT INTO `satislar` (`id`, `personel_id`, `toplam_tutar`, `odeme_turu`, `alinan_tutar`, `para_ustu`, `satis_tarihi`) VALUES
(1, 1, 142.56, 'Nakit', NULL, NULL, '2026-12-13 17:47:01'),
(2, 1, 105.84, 'Nakit', NULL, NULL, '2026-12-13 17:48:15'),
(3, 1, 105.84, 'Nakit', NULL, NULL, '2026-12-13 18:07:52'),
(4, 1, 104.76, 'Nakit', NULL, NULL, '2026-12-13 18:08:44'),
(5, 1, 142.56, 'Nakit', NULL, NULL, '2026-12-13 18:27:27'),
(6, 1, 104.76, 'Nakit', NULL, NULL, '2026-12-13 18:55:46');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `satis_detay`
--

DROP TABLE IF EXISTS `satis_detay`;
CREATE TABLE IF NOT EXISTS `satis_detay` (
  `id` int NOT NULL AUTO_INCREMENT,
  `satis_id` int NOT NULL,
  `urun_id` int DEFAULT NULL,
  `miktar` decimal(10,2) NOT NULL DEFAULT '1.00',
  `birim_fiyat` decimal(10,2) NOT NULL DEFAULT '0.00',
  `ara_toplam` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`id`),
  KEY `idx_detay_satis` (`satis_id`),
  KEY `idx_detay_urun` (`urun_id`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `satis_detay`
--

INSERT INTO `satis_detay` (`id`, `satis_id`, `urun_id`, `miktar`, `birim_fiyat`, `ara_toplam`) VALUES
(1, 1, 4, 1.00, 34.00, 34.00),
(2, 1, 3, 1.00, 33.00, 33.00),
(3, 1, 1, 1.00, 35.00, 35.00),
(4, 1, 2, 1.00, 30.00, 30.00),
(5, 2, 5, 1.00, 34.00, 34.00),
(6, 2, 4, 1.00, 34.00, 34.00),
(7, 2, 2, 1.00, 30.00, 30.00),
(8, 3, 4, 1.00, 34.00, 34.00),
(9, 3, 2, 1.00, 30.00, 30.00),
(10, 3, 5, 1.00, 34.00, 34.00),
(11, 4, 4, 1.00, 34.00, 34.00),
(12, 4, 2, 1.00, 30.00, 30.00),
(13, 4, 3, 1.00, 33.00, 33.00),
(14, 5, 4, 1.00, 34.00, 34.00),
(15, 5, 2, 1.00, 30.00, 30.00),
(16, 5, 3, 1.00, 33.00, 33.00),
(17, 5, 1, 1.00, 35.00, 35.00),
(18, 6, 4, 1.00, 34.00, 34.00),
(19, 6, 2, 1.00, 30.00, 30.00),
(20, 6, 3, 1.00, 33.00, 33.00);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `urunler`
--

DROP TABLE IF EXISTS `urunler`;
CREATE TABLE IF NOT EXISTS `urunler` (
  `id` int NOT NULL AUTO_INCREMENT,
  `urun_adi` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `kategori` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Genel',
  `birim` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Kg',
  `fiyat` decimal(10,2) NOT NULL DEFAULT '0.00',
  `stok` decimal(10,2) NOT NULL DEFAULT '0.00',
  `resim_yolu` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_urun_adi` (`urun_adi`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `urunler`
--

INSERT INTO `urunler` (`id`, `urun_adi`, `kategori`, `birim`, `fiyat`, `stok`, `resim_yolu`) VALUES
(1, 'Domates', 'Sebze', 'Kg', 35.00, 48.00, NULL),
(2, 'Salatalik', 'Sebze', 'Kg', 30.00, 34.00, NULL),
(3, 'Elma', 'Meyve', 'Kg', 33.00, 1440.00, NULL),
(4, 'Muz', 'Meyve', 'Kg', 34.00, 1915.00, NULL),
(5, 'maydonoz', 'Yeşillik', 'Kg', 34.00, 121.00, NULL);

--
-- Dökümü yapılmış tablolar için kısıtlamalar
--

--
-- Tablo kısıtlamaları `satislar`
--
ALTER TABLE `satislar`
  ADD CONSTRAINT `fk_satislar_personel` FOREIGN KEY (`personel_id`) REFERENCES `personeller` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `satis_detay`
--
ALTER TABLE `satis_detay`
  ADD CONSTRAINT `fk_detay_satis` FOREIGN KEY (`satis_id`) REFERENCES `satislar` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_detay_urun` FOREIGN KEY (`urun_id`) REFERENCES `urunler` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;

COMMIT;
SET FOREIGN_KEY_CHECKS = 1;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

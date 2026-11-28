-- Panchang, muhurat, and dosha tables. Second database. Charts stay on SQL Server.
-- Create the database, then run this script. Do not run it against NirmalaDB.
-- No seed rows. Import writes import_batch_id on every inserted row.

CREATE DATABASE IF NOT EXISTS nirmala_panchang
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE nirmala_panchang;

CREATE TABLE IF NOT EXISTS import_batch (
  id            BIGINT NOT NULL AUTO_INCREMENT,
  file_name     VARCHAR(260) NOT NULL,
  file_type     VARCHAR(40)  NOT NULL,
  rows_total    INT NOT NULL DEFAULT 0,
  rows_ok       INT NOT NULL DEFAULT 0,
  rows_error    INT NOT NULL DEFAULT 0,
  status        VARCHAR(20) NOT NULL,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS muhurat_type (
  code  VARCHAR(20) NOT NULL,
  title VARCHAR(80) NOT NULL,
  PRIMARY KEY (code)
) ENGINE=InnoDB;

INSERT INTO muhurat_type (code, title) VALUES
  ('GRIH_ARAMBH', 'Grih Arambh'),
  ('NEW_PARVESH', 'New Griha Parvesh'),
  ('OLD_PARVESH', 'Old Griha Parvesh'),
  ('SHOP', 'Shop'),
  ('VIVAH', 'Marriage')
ON DUPLICATE KEY UPDATE title = VALUES(title);

CREATE TABLE IF NOT EXISTS muhurat_special (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  type_code       VARCHAR(20) NOT NULL,
  muhurat_date    DATE NOT NULL,
  from_time       TIME NULL,
  to_time         TIME NULL,
  mode            ENUM('UPTO', 'AFTER', 'RANGE', 'ALL_DAY') NOT NULL,
  remark          VARCHAR(400) NOT NULL DEFAULT '',
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_muhurat_special (type_code, muhurat_date, from_time, to_time),
  KEY ix_muhurat_special_date (muhurat_date),
  KEY ix_muhurat_special_batch (import_batch_id),
  CONSTRAINT fk_muhurat_special_type FOREIGN KEY (type_code) REFERENCES muhurat_type (code),
  CONSTRAINT fk_muhurat_special_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS dosha_period (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  dosha_code      VARCHAR(40) NOT NULL,
  note            VARCHAR(400) NOT NULL DEFAULT '',
  from_date       DATE NOT NULL,
  to_date         DATE NOT NULL,
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  KEY ix_dosha_period_dates (from_date, to_date),
  KEY ix_dosha_period_batch (import_batch_id),
  CONSTRAINT fk_dosha_period_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS chandra_masa_start (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  masa_date       DATE NOT NULL,
  masa_name       VARCHAR(40) NOT NULL,
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_chandra_masa_start (masa_date),
  KEY ix_chandra_masa_batch (import_batch_id),
  CONSTRAINT fk_chandra_masa_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS guru_transit (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  from_date       DATE NOT NULL,
  rashi_no        TINYINT NOT NULL,
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_guru_transit (from_date),
  KEY ix_guru_transit_batch (import_batch_id),
  CONSTRAINT ck_guru_rashi CHECK (rashi_no BETWEEN 1 AND 12),
  CONSTRAINT fk_guru_transit_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS vivah_muhurta_date (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  muhurat_date    DATE NOT NULL,
  rashi_no        TINYINT NOT NULL,
  side            ENUM('BOY', 'GIRL', 'ALL') NOT NULL,
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_vivah_date (muhurat_date, rashi_no, side),
  KEY ix_vivah_date (muhurat_date),
  KEY ix_vivah_date_batch (import_batch_id),
  CONSTRAINT ck_vivah_rashi CHECK (rashi_no BETWEEN 0 AND 12),
  CONSTRAINT fk_vivah_date_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS vivah_muhurta_lagna (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  muhurat_date    DATE NOT NULL,
  slot_no         TINYINT NOT NULL,
  lagna_no        TINYINT NOT NULL,
  remark          VARCHAR(200) NOT NULL DEFAULT '',
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_vivah_lagna (muhurat_date, slot_no),
  KEY ix_vivah_lagna_batch (import_batch_id),
  CONSTRAINT ck_vivah_slot CHECK (slot_no BETWEEN 1 AND 6),
  CONSTRAINT ck_vivah_lagna CHECK (lagna_no BETWEEN 1 AND 13),
  CONSTRAINT fk_vivah_lagna_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS panchang_daily (
  id              BIGINT NOT NULL AUTO_INCREMENT,
  panchang_date   DATE NOT NULL,
  place_key       VARCHAR(80) NOT NULL,
  vaar            TINYINT NULL,
  sunrise         TIME NULL,
  sunset          TIME NULL,
  tithi_no        SMALLINT NULL,
  tithi_name      VARCHAR(40) NULL,
  tithi_end       DATETIME NULL,
  nakshatra_no    SMALLINT NULL,
  nakshatra_name  VARCHAR(40) NULL,
  nakshatra_end   DATETIME NULL,
  yoga_no         SMALLINT NULL,
  yoga_name       VARCHAR(40) NULL,
  yoga_end        DATETIME NULL,
  karan_no        SMALLINT NULL,
  karan_name      VARCHAR(40) NULL,
  karan_end       DATETIME NULL,
  paksha          VARCHAR(20) NULL,
  chandra_masa    VARCHAR(40) NULL,
  saur_masa       VARCHAR(40) NULL,
  samvat          INT NULL,
  ayan            VARCHAR(20) NULL,
  gola            VARCHAR(20) NULL,
  ritu            VARCHAR(20) NULL,
  import_batch_id BIGINT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_panchang_daily (panchang_date, place_key),
  KEY ix_panchang_daily_date (panchang_date),
  KEY ix_panchang_daily_batch (import_batch_id),
  CONSTRAINT fk_panchang_daily_batch FOREIGN KEY (import_batch_id) REFERENCES import_batch (id) ON DELETE CASCADE
) ENGINE=InnoDB;

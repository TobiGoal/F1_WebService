CREATE DATABASE IF NOT EXISTS F1_Database;
USE F1_Database;

CREATE TABLE IF NOT EXISTS f1_races (
  session_key INT PRIMARY KEY,
  season INT NOT NULL,
  race_name VARCHAR(150),
  circuit VARCHAR(100),
  country VARCHAR(100),
  race_date VARCHAR(40)
);

-- A driver's team and number can change, so store drivers for each race.
CREATE TABLE IF NOT EXISTS f1_drivers (
  session_key INT NOT NULL,
  driver_number INT NOT NULL,
  full_name VARCHAR(100),
  team_name VARCHAR(100),
  PRIMARY KEY (session_key, driver_number)
);

CREATE TABLE IF NOT EXISTS f1_results (
  session_key INT NOT NULL,
  driver_number INT NOT NULL,
  position INT,
  laps INT,
  dnf BOOLEAN,
  dns BOOLEAN,
  dsq BOOLEAN,
  PRIMARY KEY (session_key, driver_number)
);

CREATE TABLE IF NOT EXISTS f1_driver_standings (
  session_key INT NOT NULL,
  driver_number INT NOT NULL,
  position INT,
  points DECIMAL(7,2),
  PRIMARY KEY (session_key, driver_number)
);

CREATE TABLE IF NOT EXISTS f1_team_standings (
  session_key INT NOT NULL,
  team_name VARCHAR(100) NOT NULL,
  position INT,
  points DECIMAL(7,2),
  PRIMARY KEY (session_key, team_name)
);

CREATE TABLE IF NOT EXISTS quiz_user (
  user_id INT PRIMARY KEY AUTO_INCREMENT,
  username VARCHAR(50) NOT NULL UNIQUE,
  saison INT NOT NULL,
  quiz_score INT DEFAULT 0
);
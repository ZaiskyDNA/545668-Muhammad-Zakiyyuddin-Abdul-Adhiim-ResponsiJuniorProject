-- =====================================================
-- Database: DeveloperTracker  (jalankan di pgAdmin > Query Tool)
-- Buat dulu database "DeveloperTracker", lalu jalankan file ini.
-- =====================================================

-- STEP 1: Tabel
CREATE TABLE IF NOT EXISTS proyek
(
    id_proyek   SERIAL PRIMARY KEY,
    nama_proyek CHARACTER VARYING(50) NOT NULL UNIQUE
);

CREATE SEQUENCE IF NOT EXISTS dev_id START 2025001;

CREATE TABLE IF NOT EXISTS developer
(
    id_dev         CHARACTER VARYING(20) DEFAULT 'DEV' || nextval('dev_id') PRIMARY KEY,
    nama           CHARACTER VARYING(50) NOT NULL,
    id_proyek      INT NOT NULL REFERENCES proyek (id_proyek),
    status_kontrak CHARACTER VARYING(20) NOT NULL CHECK (status_kontrak IN ('Fulltime', 'Freelance')),
    fitur_selesai  INT NOT NULL DEFAULT 0 CHECK (fitur_selesai >= 0),
    jumlah_bug     INT NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0)
);

INSERT INTO proyek (nama_proyek) VALUES
 ('Web Company Profile'),
 ('Sistem Parkir QR'),
 ('IoT Agriculture App'),
 ('E-Commerce Start Up'),
 ('AI-Fraud Detection')
ON CONFLICT (nama_proyek) DO NOTHING;

-- STEP 2: Fungsi CRUD
-- 1. INSERT
CREATE OR REPLACE FUNCTION dev_insert(
    _nama   character varying,
    _proyek character varying,
    _status character varying,
    _fitur  int,
    _bug    int
)
RETURNS int
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO developer (nama, id_proyek, status_kontrak, fitur_selesai, jumlah_bug)
    VALUES (_nama,
            (SELECT id_proyek FROM proyek WHERE nama_proyek = _proyek),
            _status, _fitur, _bug);
    IF FOUND THEN RETURN 1; ELSE RETURN 0; END IF;
END;
$$;

-- 2. SELECT
CREATE OR REPLACE FUNCTION dev_select()
RETURNS TABLE (
    _id_dev  character varying,
    _nama    character varying,
    _proyek  character varying,
    _status  character varying,
    _fitur   int,
    _bug     int
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT d.id_dev, d.nama, p.nama_proyek, d.status_kontrak, d.fitur_selesai, d.jumlah_bug
    FROM developer d
    INNER JOIN proyek p ON d.id_proyek = p.id_proyek
    ORDER BY d.id_dev;
END;
$$;

-- 3. UPDATE
CREATE OR REPLACE FUNCTION dev_update(
    _id     character varying,
    _nama   character varying,
    _proyek character varying,
    _status character varying,
    _fitur  int,
    _bug    int
)
RETURNS int
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE developer SET
        nama           = _nama,
        id_proyek      = (SELECT id_proyek FROM proyek WHERE nama_proyek = _proyek),
        status_kontrak = _status,
        fitur_selesai  = _fitur,
        jumlah_bug     = _bug
    WHERE id_dev = _id;
    IF FOUND THEN RETURN 1; ELSE RETURN 0; END IF;
END;
$$;

-- 4. DELETE
CREATE OR REPLACE FUNCTION dev_delete(_id character varying)
RETURNS int
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM developer WHERE id_dev = _id;
    IF FOUND THEN RETURN 1; ELSE RETURN 0; END IF;
END;
$$;

-- 5. STATISTIK PER PROYEK (GROUP BY)
CREATE OR REPLACE FUNCTION dev_stat_proyek()
RETURNS TABLE (
    _proyek       character varying,
    _jumlah_dev   bigint,
    _total_fitur  bigint,
    _total_bug    bigint
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT p.nama_proyek,
           COUNT(d.id_dev),
           COALESCE(SUM(d.fitur_selesai), 0),
           COALESCE(SUM(d.jumlah_bug), 0)
    FROM proyek p
    LEFT JOIN developer d ON d.id_proyek = p.id_proyek
    GROUP BY p.id_proyek, p.nama_proyek
    ORDER BY p.id_proyek;
END;
$$;

-- Tes cepat:
-- SELECT * FROM dev_stat_proyek();
-- SELECT dev_insert('Budi', 'Web Company Profile', 'Fulltime', 10, 2);
-- SELECT * FROM dev_select();

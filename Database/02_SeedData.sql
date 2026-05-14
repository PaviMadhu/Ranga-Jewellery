-- ============================================================
-- Ranga Jewellery - Seed Data
-- Run AFTER 01_CreateDatabase.sql
-- ============================================================

USE RangaJewellery;
GO

-- ============================================================
-- GOLD ORNAMENTS (54 types from physical stock count 14-4-26)
-- ============================================================
INSERT INTO tbl_OrnamentMaster (MetalType, OrnamentName, ContainerLabel, Purity, OpeningStock, LowStockAlert, DisplayOrder) VALUES
('Gold', '2gm Kamal Jimiki',              'Box G01', '22K', 24.530, 5, 1),
('Gold', '4gm Kamal Jimiki',              'Box G02', '22K', 25.320, 5, 2),
('Gold', '6gm Kamal Jimiki & Thongal',    'Box G03', '22K', 28.430, 5, 3),
('Gold', 'Maatal',                         'Box G04', '22K', 55.460, 10, 4),
('Gold', '1gm Ladies Mottram',             'Box G05', '22K', 18.990, 5, 5),
('Gold', '2gm Ladies Mottram',             'Box G06', '22K', 48.160, 10, 6),
('Gold', '3,4gm Ladies Mottram',           'Box G07', '22K', 24.130, 5, 7),
('Gold', '916 Casting Mottram (1&2gm)',    'Box G08', '916',  6.280, 2, 8),
('Gold', 'Kal Kambal',                     'Box G09', '22K', 33.780, 5, 9),
('Gold', 'Kal Vanke Mottram',              'Box G10', '22K',  8.890, 2, 10),
('Gold', '1 Savaran Coin',                 'Box G11', '22K',  8.000, 1, 11),
('Gold', '1/2 Savaran Coin',               'Box G12', '22K',  4.000, 1, 12),
('Gold', '1/4 Savaran Coin',               'Box G13', '22K',  4.000, 1, 13),
('Gold', '1gm Coin',                       'Box G14', '22K',  1.000, 1, 14),
('Gold', 'Kal Urul',                       'Box G15', '22K',  7.590, 2, 15),
('Gold', 'All Chains (Box & Cover)',       'Box G16', '22K', 320.663, 50, 16),
('Gold', 'Thale',                          'Box G17', '22K', 26.490, 5, 17),
('Gold', '1gm & 2gm Thale (Achu)',         'Box G18', '22K', 19.240, 5, 18),
('Gold', '2gm Fancy Kambal',               'Box G19', '22K', 41.210, 5, 19),
('Gold', '3,4gm Gents Mottram',            'Box G20', '22K', 25.050, 5, 20),
('Gold', '1gm,1.5gm Gents Mottram',        'Box G21', '22K',  7.000, 2, 21),
('Gold', '2gm Gents Mottram',              'Box G22', '22K', 26.290, 5, 22),
('Gold', '916 Mottram',                    'Box G23', '916', 20.480, 5, 23),
('Gold', '2gm 916 Mottram',                'Box G24', '916',  4.780, 1, 24),
('Gold', '4,1.5gm Kala Kamal',             'Box G25', '22K', 15.590, 3, 25),
('Gold', 'Kala Elar Kambal (small)',        'Box G26', '22K', 12.000, 3, 26),
('Gold', '4gm,5gm Kala Elar Kambal',       'Box G27', '22K', 32.280, 5, 27),
('Gold', 'Small Maatal',                   'Box G28', '22K',  7.810, 2, 28),
('Gold', '2gm Design Coin',                'Box G29', '22K',  9.990, 2, 29),
('Gold', 'Gundu & Thirufadagam',           'Box G30', '22K',  0.000, 1, 30),
('Gold', '1gm Gundu',                      'Box G31', '22K',  0.000, 1, 31),
('Gold', '0.5gm Nyana Kozha',              'Box G32', '22K',  4.000, 1, 32),
('Gold', '300mg Nyana Kozha',              'Box G33', '22K',  1.800, 1, 33),
('Gold', '1gm Uvapu / Bangle Uvapu',       'Box G34', '22K', 18.000, 3, 34),
('Gold', 'Kal Kaasu',                      'Box G35', '22K',  0.000, 1, 35),
('Gold', '1gm Kal Kolu',                   'Box G36', '22K',  0.000, 1, 36),
('Gold', '1/2gm Uvapu',                    'Box G37', '22K',  9.000, 2, 37),
('Gold', '916 Dollar & Mixed Dollar',      'Box G38', '916', 33.940, 5, 38),
('Gold', '4gm Kambal',                     'Box G39', '22K', 18.920, 3, 39),
('Gold', 'Baby Ring',                      'Box G40', '22K', 18.650, 3, 40),
('Gold', '1gm Fancy Kammal',               'Box G41', '22K', 15.960, 3, 41),
('Gold', 'Mathu Kambal',                   'Box G42', '22K', 12.790, 3, 42),
('Gold', 'Casting Kambal',                 'Box G43', '22K', 18.230, 3, 43),
('Gold', '916 5 Set',                      'Box G44', '916', 18.410, 3, 44),
('Gold', 'Casting Gundu & Kozha',          'Box G45', '22K', 18.200, 3, 45),
('Gold', 'Pearl Thale & Chettrian Thale',  'Box G46', '22K', 22.570, 5, 46),
('Gold', 'Koothu Ring',                    'Box G47', '22K', 15.440, 3, 47),
('Gold', 'Kuthu Kambal',                   'Box G48', '22K', 14.570, 3, 48),
('Gold', '4gm Thongal Kamal',              'Box G49', '22K', 47.880, 5, 49),
('Gold', '2gm Thongal Kammal',             'Box G50', '22K', 12.180, 3, 50),
('Gold', '916 Thongal Kammal',             'Box G51', '916', 13.380, 3, 51),
('Gold', '6,8gm Thongal',                  'Box G52', '22K', 18.000, 3, 52),
('Gold', '916 Kambal',                     'Box G53', '916',  5.000, 1, 53),
('Gold', '0.5gm Gundu',                    'Box G54', '22K',  0.000, 1, 54);
GO

-- ============================================================
-- SILVER ORNAMENTS (30 types)
-- ============================================================
INSERT INTO tbl_OrnamentMaster (MetalType, OrnamentName, ContainerLabel, Purity, OpeningStock, LowStockAlert, DisplayOrder) VALUES
('Silver', 'Silver Necklace',        'Box S01', '925', 0, 10, 1),
('Silver', 'Silver Chain',           'Box S02', '925', 0, 10, 2),
('Silver', 'Silver Bangles',         'Box S03', '925', 0, 10, 3),
('Silver', 'Silver Bangle Set',      'Box S04', '925', 0, 10, 4),
('Silver', 'Silver Earrings',        'Box S05', '925', 0, 5,  5),
('Silver', 'Silver Studs',           'Box S06', '925', 0, 5,  6),
('Silver', 'Silver Jhumka',          'Box S07', '925', 0, 5,  7),
('Silver', 'Silver Ring',            'Box S08', '925', 0, 5,  8),
('Silver', 'Silver Toe Ring',        'Box S09', '925', 0, 5,  9),
('Silver', 'Silver Anklet (Silambu)','Box S10', '925', 0, 10, 10),
('Silver', 'Silver Payal',           'Box S11', '925', 0, 10, 11),
('Silver', 'Silver Waist Belt',      'Box S12', '925', 0, 20, 12),
('Silver', 'Silver Bracelet',        'Box S13', '925', 0, 10, 13),
('Silver', 'Silver Kadas',           'Box S14', '925', 0, 10, 14),
('Silver', 'Silver Pendant',         'Box S15', '925', 0, 5,  15),
('Silver', 'Silver Locket',          'Box S16', '925', 0, 5,  16),
('Silver', 'Silver Coin (10g)',      'Box S17', '925', 0, 10, 17),
('Silver', 'Silver Coin (20g)',      'Box S18', '925', 0, 20, 18),
('Silver', 'Silver Coin (50g)',      'Box S19', '925', 0, 50, 19),
('Silver', 'Silver Coin (100g)',     'Box S20', '925', 0, 100,20),
('Silver', 'Silver Baby Bangle',     'Box S21', '925', 0, 5,  21),
('Silver', 'Silver Kids Chain',      'Box S22', '925', 0, 5,  22),
('Silver', 'Silver Kids Earring',    'Box S23', '925', 0, 5,  23),
('Silver', 'Silver Maatal',          'Box S24', '925', 0, 5,  24),
('Silver', 'Silver Nethichutti',     'Box S25', '925', 0, 5,  25),
('Silver', 'Silver Vanki',           'Box S26', '925', 0, 10, 26),
('Silver', 'Silver Haaram',          'Box S27', '925', 0, 20, 27),
('Silver', 'Silver Pooja Items',     'Box S28', '925', 0, 50, 28),
('Silver', 'Silver Glass Set',       'Box S29', '925', 0, 100,29),
('Silver', 'Silver Plate',           'Box S30', '925', 0, 100,30);
GO

PRINT 'Seed data inserted successfully!';
GO

-- Borra los alquileres creados por el flujo basico de las pruebas funcionales (CU3_1_2_3_4_5_BasicFlow)
-- para que los materiales vuelvan a tener todas sus unidades disponibles
DELETE FROM [dbo].[MaterialesAlquilados] WHERE [Descripcion]=N'Entrenamiento'
-- Borra los alquileres que se han quedado vacios (sin materiales)
DELETE FROM [dbo].[Alquileres] WHERE [IdAlquiler] NOT IN (SELECT [IdAlquiler] FROM [dbo].[MaterialesAlquilados])

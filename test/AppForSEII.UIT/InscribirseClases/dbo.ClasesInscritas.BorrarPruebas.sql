-- Borra las inscripciones a clases creadas por el flujo basico de las pruebas funcionales (CU2_1_2_3_BasicFlow)
DELETE FROM [dbo].[ClasesInscritas] WHERE [Observaciones]=N'Voy con una amiga'
-- Borra las inscripciones que se han quedado vacias (sin competiciones ni clases)
DELETE FROM [dbo].[Inscripciones] WHERE [Id] NOT IN (SELECT [InscripcionId] FROM [dbo].[CompeticionesInscritas]) AND [Id] NOT IN (SELECT [InscripcionId] FROM [dbo].[ClasesInscritas])
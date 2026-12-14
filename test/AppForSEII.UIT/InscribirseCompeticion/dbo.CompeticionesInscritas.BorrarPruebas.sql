-- Borra las inscripciones a competiciones creadas por el flujo basico de las pruebas funcionales (CU1_1_2_3_BasicFlow)
-- para que las competiciones vuelvan a tener plazas disponibles
DELETE FROM [dbo].[CompeticionesInscritas] WHERE [ProblemasFisicos]=N'Lesión de rodilla en recuperación'
-- Borra las inscripciones que se han quedado vacias (sin competiciones ni clases)
DELETE FROM [dbo].[Inscripciones] WHERE [Id] NOT IN (SELECT [InscripcionId] FROM [dbo].[CompeticionesInscritas]) AND [Id] NOT IN (SELECT [InscripcionId] FROM [dbo].[ClasesInscritas])

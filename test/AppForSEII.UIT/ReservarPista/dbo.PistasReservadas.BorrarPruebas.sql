-- Borra las pistas reservadas creadas por el flujo basico de las pruebas funcionales (CU4_1_2_3_BasicFlow)
-- para que las pistas vuelvan a estar disponibles en esas fechas
DELETE FROM [dbo].[PistasReservadas] WHERE [Observaciones]=N'Reserva de prueba funcional'
-- Borra las reservas que se han quedado vacias (sin pistas)
DELETE FROM [dbo].[Reservas] WHERE [Id] NOT IN (SELECT [ReservaId] FROM [dbo].[PistasReservadas] WHERE [ReservaId] IS NOT NULL)

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.UsuarioTeste') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[UsuarioTeste](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Name] [varchar](20) NULL,
		[Age] [int] NULL,
		[Sexo] [varchar](20) NULL,
		PRIMARY KEY CLUSTERED (	[Id] ASC )
	)
END

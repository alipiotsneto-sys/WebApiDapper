IF OBJECT_ID(N'dbo.UsuarioTeste', N'U') IS NOT NULL
   AND COL_LENGTH('dbo.UsuarioTeste', 'Sexo') IS NULL
BEGIN
    ALTER TABLE [dbo].[UsuarioTeste]
    ADD [Sexo] [varchar](20) NULL;
END

IF OBJECT_ID(N'dbo.UsuarioTeste2', N'U') IS NOT NULL
   AND COL_LENGTH('dbo.UsuarioTeste2', 'Sexo') IS NULL
BEGIN
    ALTER TABLE [dbo].[UsuarioTeste2]
    ADD [Sexo] [varchar](20) NULL;
END

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NOT NULL
   AND COL_LENGTH('dbo.Usuario', 'Sexo') IS NULL
BEGIN
    ALTER TABLE [dbo].[Usuario]
    ADD [Sexo] [varchar](20) NULL;
END

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NOT NULL
   AND COL_LENGTH('dbo.Usuarios', 'Sexo') IS NULL
BEGIN
    ALTER TABLE [dbo].[Usuarios]
    ADD [Sexo] [varchar](20) NULL;
END

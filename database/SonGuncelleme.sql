CREATE TABLE [dbo].[StajyerNotlari] (
    [ID]           INT            IDENTITY (1, 1) NOT NULL,
    [KullaniciID]  INT            NOT NULL,
    [NotIcerigi]   NVARCHAR (MAX) NULL,
    [Tarih]        DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);
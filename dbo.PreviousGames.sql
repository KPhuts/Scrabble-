CREATE TABLE [dbo].[PreviousGames] (
    [GameId]      INT           NOT NULL,
    [Winner]      VARCHAR (MAX) NULL,
    [NoOfPlayers] INT           NULL,
    [WinnerScore] INT           NULL,
    PRIMARY KEY CLUSTERED ([GameId] ASC)
);

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [DisplayName] nvarchar(100) NULL,
        [AvatarUrl] nvarchar(500) NULL,
        [City] nvarchar(100) NULL,
        [Country] nvarchar(100) NULL,
        [Bio] nvarchar(500) NULL,
        [JoinedAt] datetime2 NOT NULL,
        [IsAnonymousByDefault] bit NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Badges] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [IconName] nvarchar(50) NOT NULL,
        [Key] nvarchar(50) NOT NULL,
        [Threshold] int NULL,
        CONSTRAINT [PK_Badges] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Tags] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [Description] nvarchar(200) NULL,
        CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Challenges] (
        [Id] int NOT NULL IDENTITY,
        [CreatorUserId] nvarchar(450) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(3000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [IsExpired] bit NOT NULL,
        CONSTRAINT [PK_Challenges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Challenges_AspNetUsers_CreatorUserId] FOREIGN KEY ([CreatorUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Follows] (
        [Id] int NOT NULL IDENTITY,
        [FollowerUserId] nvarchar(450) NOT NULL,
        [FollowedUserId] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Follows] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Follows_AspNetUsers_FollowedUserId] FOREIGN KEY ([FollowedUserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Follows_AspNetUsers_FollowerUserId] FOREIGN KEY ([FollowerUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Kindos] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(3000) NOT NULL,
        [PhotoUrl] nvarchar(500) NULL,
        [IsAnonymous] bit NOT NULL,
        [City] nvarchar(100) NULL,
        [Country] nvarchar(100) NULL,
        [PostedAt] datetime2 NOT NULL,
        [ParentKindoId] int NULL,
        CONSTRAINT [PK_Kindos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Kindos_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Kindos_Kindos_ParentKindoId] FOREIGN KEY ([ParentKindoId]) REFERENCES [Kindos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Type] int NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [LinkUrl] nvarchar(500) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [UserBadges] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [BadgeId] int NOT NULL,
        [EarnedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserBadges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserBadges_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserBadges_Badges_BadgeId] FOREIGN KEY ([BadgeId]) REFERENCES [Badges] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [ChallengeParticipants] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ChallengeId] int NOT NULL,
        [JoinedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ChallengeParticipants] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChallengeParticipants_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_ChallengeParticipants_Challenges_ChallengeId] FOREIGN KEY ([ChallengeId]) REFERENCES [Challenges] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [ChallengeCompletions] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ChallengeId] int NOT NULL,
        [KindoActId] int NOT NULL,
        [CompletedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ChallengeCompletions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChallengeCompletions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_ChallengeCompletions_Challenges_ChallengeId] FOREIGN KEY ([ChallengeId]) REFERENCES [Challenges] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ChallengeCompletions_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Comments] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [KindoActId] int NOT NULL,
        [Text] nvarchar(1000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Comments_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Comments_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [KindoTags] (
        [KindoActId] int NOT NULL,
        [TagId] int NOT NULL,
        CONSTRAINT [PK_KindoTags] PRIMARY KEY ([KindoActId], [TagId]),
        CONSTRAINT [FK_KindoTags_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_KindoTags_Tags_TagId] FOREIGN KEY ([TagId]) REFERENCES [Tags] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Reactions] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [KindoActId] int NOT NULL,
        [Type] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Reactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reactions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Reactions_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE TABLE [Reports] (
        [Id] int NOT NULL IDENTITY,
        [ReporterUserId] nvarchar(450) NOT NULL,
        [TargetType] int NOT NULL,
        [KindoActId] int NULL,
        [CommentId] int NULL,
        [Reason] int NOT NULL,
        [Details] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [IsResolved] bit NOT NULL,
        CONSTRAINT [PK_Reports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reports_AspNetUsers_ReporterUserId] FOREIGN KEY ([ReporterUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Reports_Comments_CommentId] FOREIGN KEY ([CommentId]) REFERENCES [Comments] ([Id]),
        CONSTRAINT [FK_Reports_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IconName', N'Key', N'Name', N'Threshold') AND [object_id] = OBJECT_ID(N'[Badges]'))
        SET IDENTITY_INSERT [Badges] ON;
    EXEC(N'INSERT INTO [Badges] ([Id], [Description], [IconName], [Key], [Name], [Threshold])
    VALUES (1, N''Your kindo inspired someone else to act'', N''link'', N''chain_starter'', N''Chain Starter'', NULL),
    (2, N''Your ripple chain spans 3 or more countries'', N''globe'', N''global_ripple'', N''Global Ripple'', 3),
    (3, N''Posted a kindo every day for 7 days straight'', N''flame'', N''streak_7'', N''Week of Kindness'', 7),
    (4, N''Posted a kindo every day for 30 days straight'', N''zap'', N''streak_30'', N''30-Day Streak'', 30),
    (5, N''One of your kindos inspired 10+ others'', N''sparkles'', N''kindness_catalyst'', N''Kindness Catalyst'', 10),
    (6, N''You have 50+ followers'', N''users'', N''community_builder'', N''Community Builder'', 50),
    (7, N''Posted your very first kindo'', N''footprints'', N''first_kindo'', N''First Step'', NULL),
    (8, N''Created your first kindness challenge'', N''trophy'', N''challenger'', N''Challenger'', NULL),
    (9, N''Completed your first challenge'', N''check-circle'', N''challenge_completer'', N''Challenge Accepted'', NULL),
    (10, N''Your ripple chain has reached depth 5'', N''waves'', N''ripple_5'', N''Ripple Effect'', 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IconName', N'Key', N'Name', N'Threshold') AND [object_id] = OBJECT_ID(N'[Badges]'))
        SET IDENTITY_INSERT [Badges] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Tags]'))
        SET IDENTITY_INSERT [Tags] ON;
    EXEC(N'INSERT INTO [Tags] ([Id], [Description], [Name])
    VALUES (1, N''Unexpected acts of kindness to strangers'', N''Random Kindness''),
    (2, N''Acts that strengthen local communities'', N''Community''),
    (3, N''Eco-friendly and environmental kindness'', N''Environment''),
    (4, N''Teaching, guiding, or mentoring someone'', N''Mentorship''),
    (5, N''Giving time, money, or resources'', N''Generosity''),
    (6, N''Listening, comforting, being there for someone'', N''Emotional Support''),
    (7, N''Acts related to health and wellness'', N''Healthcare''),
    (8, N''Helping someone learn or access education'', N''Education''),
    (9, N''Kindness toward animals'', N''Animal Welfare''),
    (10, N''Making the world more accessible'', N''Accessibility'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Tags]'))
        SET IDENTITY_INSERT [Tags] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Badges_Key] ON [Badges] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChallengeCompletions_ChallengeId] ON [ChallengeCompletions] ([ChallengeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChallengeCompletions_KindoActId] ON [ChallengeCompletions] ([KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChallengeCompletions_UserId_ChallengeId] ON [ChallengeCompletions] ([UserId], [ChallengeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChallengeParticipants_ChallengeId] ON [ChallengeParticipants] ([ChallengeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChallengeParticipants_UserId_ChallengeId] ON [ChallengeParticipants] ([UserId], [ChallengeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Challenges_CreatorUserId] ON [Challenges] ([CreatorUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Challenges_ExpiresAt] ON [Challenges] ([ExpiresAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comments_KindoActId] ON [Comments] ([KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comments_UserId] ON [Comments] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Follows_FollowedUserId] ON [Follows] ([FollowedUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Follows_FollowerUserId_FollowedUserId] ON [Follows] ([FollowerUserId], [FollowedUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_City] ON [Kindos] ([City]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_Country] ON [Kindos] ([Country]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_ParentKindoId] ON [Kindos] ([ParentKindoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_PostedAt] ON [Kindos] ([PostedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_UserId] ON [Kindos] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Kindos_UserId_PostedAt] ON [Kindos] ([UserId], [PostedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_KindoTags_TagId] ON [KindoTags] ([TagId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reactions_KindoActId] ON [Reactions] ([KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Reactions_UserId_KindoActId_Type] ON [Reactions] ([UserId], [KindoActId], [Type]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reports_CommentId] ON [Reports] ([CommentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reports_KindoActId] ON [Reports] ([KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reports_ReporterUserId] ON [Reports] ([ReporterUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserBadges_BadgeId] ON [UserBadges] ([BadgeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserBadges_UserId_BadgeId] ON [UserBadges] ([UserId], [BadgeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260311073525_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260311073525_InitialCreate', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313125600_AddUserPrivacyAndDarkModeSettings'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [IsDarkModeEnabled] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313125600_AddUserPrivacyAndDarkModeSettings'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ShowFollowersToOthers] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313125600_AddUserPrivacyAndDarkModeSettings'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ShowFollowingToOthers] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260313125600_AddUserPrivacyAndDarkModeSettings'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260313125600_AddUserPrivacyAndDarkModeSettings', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    DECLARE @var sysname;
    SELECT @var = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Kindos]') AND [c].[name] = N'PhotoUrl');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Kindos] DROP CONSTRAINT [' + @var + '];');
    ALTER TABLE [Kindos] DROP COLUMN [PhotoUrl];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    ALTER TABLE [Kindos] ADD [MediaUrls] nvarchar(max) NOT NULL DEFAULT N'[]';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    CREATE TABLE [SavedKindos] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [KindoActId] int NOT NULL,
        [SavedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_SavedKindos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SavedKindos_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SavedKindos_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    CREATE INDEX [IX_SavedKindos_KindoActId] ON [SavedKindos] ([KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SavedKindos_UserId_KindoActId] ON [SavedKindos] ([UserId], [KindoActId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314091709_AddMediaUrlsAndSavedKindos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260314091709_AddMediaUrlsAndSavedKindos', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314110405_AddVisibilityToKindo'
)
BEGIN
    ALTER TABLE [Kindos] ADD [Visibility] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314110405_AddVisibilityToKindo'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260314110405_AddVisibilityToKindo', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314154713_FixSavedKindoCascadeDelete'
)
BEGIN
    ALTER TABLE [SavedKindos] DROP CONSTRAINT [FK_SavedKindos_Kindos_KindoActId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314154713_FixSavedKindoCascadeDelete'
)
BEGIN
    ALTER TABLE [SavedKindos] ADD CONSTRAINT [FK_SavedKindos_Kindos_KindoActId] FOREIGN KEY ([KindoActId]) REFERENCES [Kindos] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260314154713_FixSavedKindoCascadeDelete'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260314154713_FixSavedKindoCascadeDelete', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE TABLE [Conversations] (
        [Id] int NOT NULL IDENTITY,
        [CreatedAt] datetime2 NOT NULL,
        [LastMessageAt] datetime2 NOT NULL,
        [Status] int NOT NULL,
        [InitiatorId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_Conversations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Conversations_AspNetUsers_InitiatorId] FOREIGN KEY ([InitiatorId]) REFERENCES [AspNetUsers] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE TABLE [ConversationParticipants] (
        [ConversationId] int NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_ConversationParticipants] PRIMARY KEY ([ConversationId], [UserId]),
        CONSTRAINT [FK_ConversationParticipants_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_ConversationParticipants_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [Conversations] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE TABLE [Messages] (
        [Id] int NOT NULL IDENTITY,
        [ConversationId] int NOT NULL,
        [SenderId] nvarchar(450) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [AttachmentUrl] nvarchar(max) NULL,
        [Type] int NOT NULL,
        [SentAt] datetime2 NOT NULL,
        [IsRead] bit NOT NULL,
        CONSTRAINT [PK_Messages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Messages_AspNetUsers_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Messages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [Conversations] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE INDEX [IX_ConversationParticipants_UserId] ON [ConversationParticipants] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE INDEX [IX_Conversations_InitiatorId] ON [Conversations] ([InitiatorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE INDEX [IX_Messages_ConversationId] ON [Messages] ([ConversationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    CREATE INDEX [IX_Messages_SenderId] ON [Messages] ([SenderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260321194433_FixCascadeAndAddChat'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260321194433_FixCascadeAndAddChat', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416132804_AddUserLastSeenAtUtc'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastSeenAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416132804_AddUserLastSeenAtUtc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260416132804_AddUserLastSeenAtUtc', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416145600_RemoveUserDarkModeSetting'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'IsDarkModeEnabled');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [AspNetUsers] DROP COLUMN [IsDarkModeEnabled];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416145600_RemoveUserDarkModeSetting'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260416145600_RemoveUserDarkModeSetting', N'9.0.15');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417152922_AddMessageEditedAtUtc'
)
BEGIN
    ALTER TABLE [Messages] ADD [EditedAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260417152922_AddMessageEditedAtUtc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260417152922_AddMessageEditedAtUtc', N'9.0.15');
END;

COMMIT;
GO


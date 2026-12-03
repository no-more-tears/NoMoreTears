using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NoMoreTears.Modules.Dispatch.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialDispatchSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dispatch");

            migrationBuilder.CreateTable(
                name: "Distributions",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    PublicationNumber = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    PolicyId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptanceDeadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CurrentWave = table.Column<int>(type: "integer", nullable: false),
                    WaveOpenedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    NextWaveAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AcceptedMasterId = table.Column<Guid>(type: "uuid", nullable: true),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ExpectedArrivalAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    WithdrawnAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distributions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InboxState",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uuid", nullable: false),
                    LockId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true),
                    Received = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceiveCount = table.Column<int>(type: "integer", nullable: false),
                    ExpirationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Consumed = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Delivered = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastSequenceNumber = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboxState", x => x.Id);
                    table.UniqueConstraint("AK_InboxState_MessageId_ConsumerId", x => new { x.MessageId, x.ConsumerId });
                });

            migrationBuilder.CreateTable(
                name: "Masters",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceArea = table.Column<string>(type: "jsonb", nullable: true),
                    WorkSchedule = table.Column<string>(type: "jsonb", nullable: true),
                    IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    SuspendedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AccessSnapshotAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Reputation = table.Column<double>(type: "double precision", nullable: false),
                    ReputationCalculatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedRequests = table.Column<int>(type: "integer", nullable: false),
                    CooldownUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastAcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsStepUpRequired = table.Column<bool>(type: "boolean", nullable: false),
                    AutomationSuspectedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CategoryIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboxState",
                schema: "dispatch",
                columns: table => new
                {
                    OutboxId = table.Column<Guid>(type: "uuid", nullable: false),
                    LockId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true),
                    Created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Delivered = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastSequenceNumber = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxState", x => x.OutboxId);
                });

            migrationBuilder.CreateTable(
                name: "Policies",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReputationWeight = table.Column<double>(type: "double precision", nullable: false),
                    ProximityWeight = table.Column<double>(type: "double precision", nullable: false),
                    ReliabilityWeight = table.Column<double>(type: "double precision", nullable: false),
                    FairnessWeight = table.Column<double>(type: "double precision", nullable: false),
                    RepublicationBonus = table.Column<double>(type: "double precision", nullable: false),
                    RestrictionPenalty = table.Column<double>(type: "double precision", nullable: false),
                    Waves = table.Column<string>(type: "jsonb", nullable: false),
                    NewcomerShare = table.Column<double>(type: "double precision", nullable: false),
                    NewcomerCompletedRequestsThreshold = table.Column<int>(type: "integer", nullable: false),
                    ActiveRequestsLimit = table.Column<int>(type: "integer", nullable: false),
                    CooldownAfterRefusal = table.Column<TimeSpan>(type: "interval", nullable: false),
                    AcceptanceAttemptsPerMinute = table.Column<int>(type: "integer", nullable: false),
                    ThrottledAcceptanceInterval = table.Column<TimeSpan>(type: "interval", nullable: false),
                    EffectiveFrom = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DistributionCandidates",
                schema: "dispatch",
                columns: table => new
                {
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    DistributionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Wave = table.Column<int>(type: "integer", nullable: false),
                    IsNewcomer = table.Column<bool>(type: "boolean", nullable: false),
                    Reputation = table.Column<double>(type: "double precision", nullable: false),
                    Proximity = table.Column<double>(type: "double precision", nullable: false),
                    Reliability = table.Column<double>(type: "double precision", nullable: false),
                    Fairness = table.Column<double>(type: "double precision", nullable: false),
                    ScoreIsPenalized = table.Column<bool>(type: "boolean", nullable: false),
                    ScoreBonus = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTotal = table.Column<double>(type: "double precision", nullable: false),
                    OfferedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistributionCandidates", x => new { x.DistributionId, x.MasterId });
                    table.ForeignKey(
                        name: "FK_DistributionCandidates_Distributions_DistributionId",
                        column: x => x.DistributionId,
                        principalSchema: "dispatch",
                        principalTable: "Distributions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterAcceptanceAttempts",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AttemptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ReactionTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterAcceptanceAttempts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterAcceptanceAttempts_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "dispatch",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterActiveAssignments",
                schema: "dispatch",
                columns: table => new
                {
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterActiveAssignments", x => new { x.MasterId, x.RequestId });
                    table.ForeignKey(
                        name: "FK_MasterActiveAssignments_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "dispatch",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterFinishedAssignments",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Outcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterFinishedAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterFinishedAssignments_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "dispatch",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterMeasures",
                schema: "dispatch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LiftedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterMeasures", x => new { x.MasterId, x.Id, x.Kind });
                    table.ForeignKey(
                        name: "FK_MasterMeasures_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "dispatch",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessage",
                schema: "dispatch",
                columns: table => new
                {
                    SequenceNumber = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EnqueueTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SentTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Headers = table.Column<string>(type: "text", nullable: true),
                    Properties = table.Column<string>(type: "text", nullable: true),
                    InboxMessageId = table.Column<Guid>(type: "uuid", nullable: true),
                    InboxConsumerId = table.Column<Guid>(type: "uuid", nullable: true),
                    OutboxId = table.Column<Guid>(type: "uuid", nullable: true),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContentType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    MessageType = table.Column<string>(type: "text", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uuid", nullable: true),
                    CorrelationId = table.Column<Guid>(type: "uuid", nullable: true),
                    InitiatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceAddress = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    DestinationAddress = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ResponseAddress = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    FaultAddress = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ExpirationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessage", x => x.SequenceNumber);
                    table.ForeignKey(
                        name: "FK_OutboxMessage_InboxState_InboxMessageId_InboxConsumerId",
                        columns: x => new { x.InboxMessageId, x.InboxConsumerId },
                        principalSchema: "dispatch",
                        principalTable: "InboxState",
                        principalColumns: new[] { "MessageId", "ConsumerId" });
                    table.ForeignKey(
                        name: "FK_OutboxMessage_OutboxState_OutboxId",
                        column: x => x.OutboxId,
                        principalSchema: "dispatch",
                        principalTable: "OutboxState",
                        principalColumn: "OutboxId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DistributionCandidates_MasterId",
                schema: "dispatch",
                table: "DistributionCandidates",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_RequestId",
                schema: "dispatch",
                table: "Distributions",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_RequestId_Open",
                schema: "dispatch",
                table: "Distributions",
                column: "RequestId",
                unique: true,
                filter: "\"Status\" = 'Open'");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_Status_NextWaveAt",
                schema: "dispatch",
                table: "Distributions",
                columns: new[] { "Status", "NextWaveAt" });

            migrationBuilder.CreateIndex(
                name: "IX_InboxState_Delivered",
                schema: "dispatch",
                table: "InboxState",
                column: "Delivered");

            migrationBuilder.CreateIndex(
                name: "IX_MasterAcceptanceAttempts_MasterId",
                schema: "dispatch",
                table: "MasterAcceptanceAttempts",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterFinishedAssignments_MasterId",
                schema: "dispatch",
                table: "MasterFinishedAssignments",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_IsAvailable",
                schema: "dispatch",
                table: "Masters",
                column: "IsAvailable");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_EnqueueTime",
                schema: "dispatch",
                table: "OutboxMessage",
                column: "EnqueueTime");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_ExpirationTime",
                schema: "dispatch",
                table: "OutboxMessage",
                column: "ExpirationTime");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_InboxMessageId_InboxConsumerId_SequenceNumber",
                schema: "dispatch",
                table: "OutboxMessage",
                columns: new[] { "InboxMessageId", "InboxConsumerId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_OutboxId_SequenceNumber",
                schema: "dispatch",
                table: "OutboxMessage",
                columns: new[] { "OutboxId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxState_Created",
                schema: "dispatch",
                table: "OutboxState",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_EffectiveFrom",
                schema: "dispatch",
                table: "Policies",
                column: "EffectiveFrom");

            // Default version of the dispatch parameters (DispatchPolicy.CreateDefault); later versions are created by administrators.
            var defaultPolicyFrom = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

            migrationBuilder.InsertData(
                schema: "dispatch",
                table: "Policies",
                columns: new[]
                {
                    "Id", "ReputationWeight", "ProximityWeight", "ReliabilityWeight", "FairnessWeight",
                    "RepublicationBonus", "RestrictionPenalty", "Waves", "NewcomerShare", "NewcomerCompletedRequestsThreshold",
                    "ActiveRequestsLimit", "CooldownAfterRefusal", "AcceptanceAttemptsPerMinute", "ThrottledAcceptanceInterval",
                    "EffectiveFrom", "CreatedAt", "LastUpdatedAt", "IsDeleted", "DeletedAt"
                },
                columnTypes: new[]
                {
                    "uuid", "double precision", "double precision", "double precision", "double precision",
                    "double precision", "double precision", "jsonb", "double precision", "integer",
                    "integer", "interval", "integer", "interval",
                    "timestamp with time zone", "timestamp with time zone", "timestamp with time zone", "boolean", "timestamp with time zone"
                },
                values: new object[]
                {
                    new Guid("6f1b2c3d-4e5f-4a6b-8c7d-9e0f1a2b3c4d"), 0.35, 0.25, 0.25, 0.15,
                    0.10, 0.20,
                    "[{\"number\":1,\"topShare\":0.2,\"minimumCandidates\":5,\"window\":\"00:10:00\"},"
                        + "{\"number\":2,\"topShare\":0.5,\"minimumCandidates\":0,\"window\":\"00:20:00\"},"
                        + "{\"number\":3,\"topShare\":1,\"minimumCandidates\":0,\"window\":null}]",
                    0.15, 10,
                    3, TimeSpan.FromMinutes(30), 10, TimeSpan.FromMinutes(10),
                    defaultPolicyFrom, defaultPolicyFrom, null, false, null
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DistributionCandidates",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "MasterAcceptanceAttempts",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "MasterActiveAssignments",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "MasterFinishedAssignments",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "MasterMeasures",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "OutboxMessage",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "Policies",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "Distributions",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "Masters",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "InboxState",
                schema: "dispatch");

            migrationBuilder.DropTable(
                name: "OutboxState",
                schema: "dispatch");
        }
    }
}
using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NoMoreTears.Modules.Trust.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialTrustSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "trust");

            migrationBuilder.CreateTable(
                name: "EvidenceUploads",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: true),
                    AttachedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvidenceUploads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InboxState",
                schema: "trust",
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
                name: "Incidents",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubjectRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ComplainantRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    ComplainantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    OpenedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EvidenceDeadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FirstReactionDue = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DecisionDue = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ArbiterId = table.Column<Guid>(type: "uuid", nullable: true),
                    TakenIntoReviewAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DecisionArbiterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecisionOutcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    DecisionJustification = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DecidedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AppealDeadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AppellantRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    AppellantId = table.Column<Guid>(type: "uuid", nullable: true),
                    AppealStatement = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    AppealSubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AppealAdministratorId = table.Column<Guid>(type: "uuid", nullable: true),
                    AppealOutcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    AppealJustification = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    AppealDecidedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboxState",
                schema: "trust",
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
                name: "Reputations",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Score = table.Column<double>(type: "double precision", nullable: false),
                    ReviewCount = table.Column<int>(type: "integer", nullable: false),
                    AverageRating = table.Column<double>(type: "double precision", nullable: true),
                    CompletionRate = table.Column<double>(type: "double precision", nullable: false),
                    NoShowRate = table.Column<double>(type: "double precision", nullable: false),
                    CompletedRequests = table.Column<int>(type: "integer", nullable: false),
                    CalculatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reputations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestRecords",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    State = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Outcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sanctions",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Step = table.Column<int>(type: "integer", nullable: false),
                    LadderStep = table.Column<int>(type: "integer", nullable: false),
                    Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Justification = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ArbiterId = table.Column<Guid>(type: "uuid", nullable: false),
                    ImposedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LiftedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sanctions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemporaryMeasures",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Rule = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubjectRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Explanation = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewDue = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ContestStatement = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    ContestSubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ReviewerRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    ReviewerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewJustification = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemporaryMeasures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IncidentAuditTrail",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentAuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentAuditTrail_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalSchema: "trust",
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncidentEvidence",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedByRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubmittedById = table.Column<Guid>(type: "uuid", nullable: false),
                    Statement = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Files = table.Column<string>(type: "jsonb", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentEvidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentEvidence_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalSchema: "trust",
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessage",
                schema: "trust",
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
                        principalSchema: "trust",
                        principalTable: "InboxState",
                        principalColumns: new[] { "MessageId", "ConsumerId" });
                    table.ForeignKey(
                        name: "FK_OutboxMessage_OutboxState_OutboxId",
                        column: x => x.OutboxId,
                        principalSchema: "trust",
                        principalTable: "OutboxState",
                        principalColumn: "OutboxId");
                });

            migrationBuilder.CreateTable(
                name: "SanctionAuditTrail",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SanctionId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanctionAuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SanctionAuditTrail_Sanctions_SanctionId",
                        column: x => x.SanctionId,
                        principalSchema: "trust",
                        principalTable: "Sanctions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeasureAuditTrail",
                schema: "trust",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorRole = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    MeasureId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasureAuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeasureAuditTrail_TemporaryMeasures_MeasureId",
                        column: x => x.MeasureId,
                        principalSchema: "trust",
                        principalTable: "TemporaryMeasures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EvidenceUploads_OwnerId",
                schema: "trust",
                table: "EvidenceUploads",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_InboxState_Delivered",
                schema: "trust",
                table: "InboxState",
                column: "Delivered");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentAuditTrail_IncidentId",
                schema: "trust",
                table: "IncidentAuditTrail",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentEvidence_IncidentId",
                schema: "trust",
                table: "IncidentEvidence",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ComplainantId",
                schema: "trust",
                table: "Incidents",
                column: "ComplainantId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_RequestId_Open",
                schema: "trust",
                table: "Incidents",
                column: "RequestId",
                unique: true,
                filter: "\"RequestId\" IS NOT NULL AND \"Status\" <> 'Closed'");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Status_AppealDeadline",
                schema: "trust",
                table: "Incidents",
                columns: new[] { "Status", "AppealDeadline" });

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Status_DecisionDue",
                schema: "trust",
                table: "Incidents",
                columns: new[] { "Status", "DecisionDue" });

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_SubjectId",
                schema: "trust",
                table: "Incidents",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_MeasureAuditTrail_MeasureId",
                schema: "trust",
                table: "MeasureAuditTrail",
                column: "MeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_EnqueueTime",
                schema: "trust",
                table: "OutboxMessage",
                column: "EnqueueTime");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_ExpirationTime",
                schema: "trust",
                table: "OutboxMessage",
                column: "ExpirationTime");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_InboxMessageId_InboxConsumerId_SequenceNumber",
                schema: "trust",
                table: "OutboxMessage",
                columns: new[] { "InboxMessageId", "InboxConsumerId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessage_OutboxId_SequenceNumber",
                schema: "trust",
                table: "OutboxMessage",
                columns: new[] { "OutboxId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxState_Created",
                schema: "trust",
                table: "OutboxState",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Reputations_CalculatedAt",
                schema: "trust",
                table: "Reputations",
                column: "CalculatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RequestRecords_ClientId_Outcome_FinishedAt",
                schema: "trust",
                table: "RequestRecords",
                columns: new[] { "ClientId", "Outcome", "FinishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RequestRecords_MasterId_AcceptedAt",
                schema: "trust",
                table: "RequestRecords",
                columns: new[] { "MasterId", "AcceptedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RequestRecords_MasterId_Outcome_FinishedAt",
                schema: "trust",
                table: "RequestRecords",
                columns: new[] { "MasterId", "Outcome", "FinishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RequestRecords_RequestId_AcceptedAt",
                schema: "trust",
                table: "RequestRecords",
                columns: new[] { "RequestId", "AcceptedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ClientId_MasterId",
                schema: "trust",
                table: "Reviews",
                columns: new[] { "ClientId", "MasterId" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_IncidentId",
                schema: "trust",
                table: "Reviews",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_MasterId_Status",
                schema: "trust",
                table: "Reviews",
                columns: new[] { "MasterId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_RequestId",
                schema: "trust",
                table: "Reviews",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SanctionAuditTrail_SanctionId",
                schema: "trust",
                table: "SanctionAuditTrail",
                column: "SanctionId");

            migrationBuilder.CreateIndex(
                name: "IX_Sanctions_IncidentId",
                schema: "trust",
                table: "Sanctions",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_Sanctions_SubjectId_SubjectRole",
                schema: "trust",
                table: "Sanctions",
                columns: new[] { "SubjectId", "SubjectRole" });

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_Status_ExpiresAt",
                schema: "trust",
                table: "TemporaryMeasures",
                columns: new[] { "Status", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_Status_ReviewDue",
                schema: "trust",
                table: "TemporaryMeasures",
                columns: new[] { "Status", "ReviewDue" });

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryMeasures_SubjectId_SubjectRole",
                schema: "trust",
                table: "TemporaryMeasures",
                columns: new[] { "SubjectId", "SubjectRole" });

            // FR-TRS-09: the audit trail is append-only, entries can be neither changed nor deleted.
            migrationBuilder.Sql("""
                CREATE FUNCTION trust.reject_audit_change() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    RAISE EXCEPTION 'The audit trail of Trust is immutable: % on % is not allowed.', TG_OP, TG_TABLE_NAME;
                END;
                $$;
                """);

            migrationBuilder.Sql("""
                CREATE TRIGGER "IncidentAuditTrail_Immutable" BEFORE UPDATE OR DELETE ON trust."IncidentAuditTrail"
                FOR EACH ROW EXECUTE FUNCTION trust.reject_audit_change();
                """);

            migrationBuilder.Sql("""
                CREATE TRIGGER "SanctionAuditTrail_Immutable" BEFORE UPDATE OR DELETE ON trust."SanctionAuditTrail"
                FOR EACH ROW EXECUTE FUNCTION trust.reject_audit_change();
                """);

            migrationBuilder.Sql("""
                CREATE TRIGGER "MeasureAuditTrail_Immutable" BEFORE UPDATE OR DELETE ON trust."MeasureAuditTrail"
                FOR EACH ROW EXECUTE FUNCTION trust.reject_audit_change();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS \"IncidentAuditTrail_Immutable\" ON trust.\"IncidentAuditTrail\";");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS \"SanctionAuditTrail_Immutable\" ON trust.\"SanctionAuditTrail\";");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS \"MeasureAuditTrail_Immutable\" ON trust.\"MeasureAuditTrail\";");

            migrationBuilder.Sql("DROP FUNCTION IF EXISTS trust.reject_audit_change();");

            migrationBuilder.DropTable(
                name: "EvidenceUploads",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "IncidentAuditTrail",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "IncidentEvidence",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "MeasureAuditTrail",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "OutboxMessage",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "Reputations",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "RequestRecords",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "Reviews",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "SanctionAuditTrail",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "Incidents",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "TemporaryMeasures",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "InboxState",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "OutboxState",
                schema: "trust");

            migrationBuilder.DropTable(
                name: "Sanctions",
                schema: "trust");
        }
    }
}
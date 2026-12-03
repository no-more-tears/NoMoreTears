using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Entities;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;

/// <summary>
///     Column mappings of the value objects of Trust. Texts are single columns; a party or an actor is two columns.
/// </summary>
internal static class ValueObjectConversions
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private static readonly ValueComparer<IReadOnlyList<EvidenceFile>> FilesComparer = new(
        (left, right) => left == right || (left != null && right != null && left.SequenceEqual(right)),
        files => files.Aggregate(0, (hash, file) => HashCode.Combine(hash, file)),
        files => files);

    public static PropertyBuilder<Statement> IsStatement(this PropertyBuilder<Statement> property) =>
        property
            .HasConversion(statement => statement.Value, value => Statement.Of(value))
            .HasMaxLength(ColumnLengths.Statement);

    public static PropertyBuilder<Justification> IsJustification(this PropertyBuilder<Justification> property) =>
        property
            .HasConversion(justification => justification.Value, value => Justification.Of(value))
            .HasMaxLength(ColumnLengths.Justification);

    public static PropertyBuilder<Justification?> IsOptionalJustification(this PropertyBuilder<Justification?> property) =>
        property
            .HasConversion(justification => justification!.Value, value => Justification.Of(value))
            .HasMaxLength(ColumnLengths.Justification);

    public static PropertyBuilder<SanctionStep> IsSanctionStep(this PropertyBuilder<SanctionStep> property) =>
        property.HasConversion(step => step.Value, value => SanctionStep.Of(value));

    public static PropertyBuilder<IReadOnlyList<EvidenceFile>> IsEvidenceFiles(this PropertyBuilder<IReadOnlyList<EvidenceFile>> property) =>
        property
            .HasConversion(files => SerializeFiles(files), json => DeserializeFiles(json), FilesComparer)
            .HasColumnType("jsonb");

    public static PropertyBuilder<TEnum> IsEnumText<TEnum>(this PropertyBuilder<TEnum> property) =>
        property.HasConversion<string>().HasMaxLength(ColumnLengths.Enum);

    public static void MapParty<TOwner>(
        this OwnedNavigationBuilder<TOwner, Party> party,
        string prefix)
        where TOwner : class
    {
        party.Property(value => value.Role)
            .HasColumnName($"{prefix}Role")
            .HasConversion<string>()
            .HasMaxLength(ColumnLengths.Enum);

        party.Property(value => value.UserId).HasColumnName($"{prefix}Id");
    }

    public static void MapActor<TOwner>(
        this OwnedNavigationBuilder<TOwner, Actor> actor,
        string prefix)
        where TOwner : class
    {
        actor.Property(value => value.Role)
            .HasColumnName($"{prefix}Role")
            .HasConversion<string>()
            .HasMaxLength(ColumnLengths.Enum);

        actor.Property(value => value.UserId).HasColumnName($"{prefix}Id");
    }

    /// <summary>
    ///     Maps the append-only audit trail of an aggregate to its own table (FR-TRS-09).
    /// </summary>
    public static void MapAuditTrail<TOwner>(
        this OwnedNavigationBuilder<TOwner, AuditEntry> trail,
        string table,
        string ownerColumn)
        where TOwner : class
    {
        trail.ToTable(table);
        trail.WithOwner().HasForeignKey(ownerColumn);
        trail.HasKey(entry => entry.Id);

        trail.Property(entry => entry.Id).ValueGeneratedNever();
        trail.Property(entry => entry.Action).IsEnumText().IsRequired();
        trail.Property(entry => entry.Details);
        trail.Property(entry => entry.OccurredAt).IsRequired();

        trail.OwnsOne(entry => entry.Actor, actor => actor.MapActor("Actor"));
        trail.Navigation(entry => entry.Actor).IsRequired();
    }

    private static string SerializeFiles(IReadOnlyList<EvidenceFile> files) =>
        JsonSerializer.Serialize(files.Select(file => new EvidenceFileData(file.StorageKey, file.ContentType, file.SizeInBytes)).ToArray(), Options);

    private static IReadOnlyList<EvidenceFile> DeserializeFiles(string json) =>
    [
        .. (JsonSerializer.Deserialize<EvidenceFileData[]>(json, Options) ?? [])
            .Select(file => EvidenceFile.Of(file.StorageKey, file.ContentType, file.SizeInBytes))
    ];

    private sealed record EvidenceFileData(string StorageKey, string ContentType, long SizeInBytes);
}
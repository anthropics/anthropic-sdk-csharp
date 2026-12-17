using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Messages;

/// <summary>
/// The request's JSON schemas can't be compiled now, usually because the organization
/// reached its schema compilation limit. Retry after the time in the `retry-after` header.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SchemaCompilationRateLimitExceededErrorDetails,
        SchemaCompilationRateLimitExceededErrorDetailsFromRaw
    >)
)]
public sealed record class SchemaCompilationRateLimitExceededErrorDetails : JsonModel
{
    public JsonElement ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.ErrorCode,
                JsonSerializer.SerializeToElement("schema_compilation_rate_limit_exceeded")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
    }

    public SchemaCompilationRateLimitExceededErrorDetails()
    {
        this.ErrorCode = JsonSerializer.SerializeToElement(
            "schema_compilation_rate_limit_exceeded"
        );
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SchemaCompilationRateLimitExceededErrorDetails(
        SchemaCompilationRateLimitExceededErrorDetails schemaCompilationRateLimitExceededErrorDetails
    )
        : base(schemaCompilationRateLimitExceededErrorDetails) { }
#pragma warning restore CS8618

    public SchemaCompilationRateLimitExceededErrorDetails(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.ErrorCode = JsonSerializer.SerializeToElement(
            "schema_compilation_rate_limit_exceeded"
        );
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SchemaCompilationRateLimitExceededErrorDetails(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SchemaCompilationRateLimitExceededErrorDetailsFromRaw.FromRawUnchecked"/>
    public static SchemaCompilationRateLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SchemaCompilationRateLimitExceededErrorDetailsFromRaw
    : IFromRawJson<SchemaCompilationRateLimitExceededErrorDetails>
{
    /// <inheritdoc/>
    public SchemaCompilationRateLimitExceededErrorDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SchemaCompilationRateLimitExceededErrorDetails.FromRawUnchecked(rawData);
}

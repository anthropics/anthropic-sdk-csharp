using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anthropic.Core;
using Anthropic.Exceptions;

namespace Anthropic.Models.Beta.Sessions;

/// <summary>
/// Mount a GitHub repository into the session's container.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BetaManagedAgentsGitHubRepositoryResourceParams,
        BetaManagedAgentsGitHubRepositoryResourceParamsFromRaw
    >)
)]
public sealed record class BetaManagedAgentsGitHubRepositoryResourceParams : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Github URL of the repository
    /// </summary>
    public required string Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// GitHub authorization token used to clone the repository. Required for private
    /// repositories; optional for public ones.
    /// </summary>
    public string? AuthorizationToken
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("authorization_token");
        }
        init
        {
            if (value == null)
            {
                this._rawData.Remove("authorization_token");
                return;
            }

            this._rawData.Set("authorization_token", value);
        }
    }

    /// <summary>
    /// Branch or commit to check out. Defaults to the repository's default branch.
    /// </summary>
    public Checkout? Checkout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Checkout>("checkout");
        }
        init { this._rawData.Set("checkout", value); }
    }

    /// <summary>
    /// Mount path in the container. Defaults to `/workspace/&lt;repo-name&gt;`.
    /// </summary>
    public string? MountPath
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("mount_path");
        }
        init { this._rawData.Set("mount_path", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("github_repository")
            )
        )
        {
            throw new AnthropicInvalidDataException("Invalid value given for constant");
        }
        _ = this.Url;
        _ = this.AuthorizationToken;
        this.Checkout?.Validate();
        _ = this.MountPath;
    }

    internal override string Redact(string json) =>
        FriendlyJsonPrinter.Redact(json, "authorization_token");

    public BetaManagedAgentsGitHubRepositoryResourceParams()
    {
        this.Type = JsonSerializer.SerializeToElement("github_repository");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BetaManagedAgentsGitHubRepositoryResourceParams(
        BetaManagedAgentsGitHubRepositoryResourceParams betaManagedAgentsGitHubRepositoryResourceParams
    )
        : base(betaManagedAgentsGitHubRepositoryResourceParams) { }
#pragma warning restore CS8618

    public BetaManagedAgentsGitHubRepositoryResourceParams(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("github_repository");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BetaManagedAgentsGitHubRepositoryResourceParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BetaManagedAgentsGitHubRepositoryResourceParamsFromRaw.FromRawUnchecked"/>
    public static BetaManagedAgentsGitHubRepositoryResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BetaManagedAgentsGitHubRepositoryResourceParams(string url)
        : this()
    {
        this.Url = url;
    }
}

class BetaManagedAgentsGitHubRepositoryResourceParamsFromRaw
    : IFromRawJson<BetaManagedAgentsGitHubRepositoryResourceParams>
{
    /// <inheritdoc/>
    public BetaManagedAgentsGitHubRepositoryResourceParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BetaManagedAgentsGitHubRepositoryResourceParams.FromRawUnchecked(rawData);
}

/// <summary>
/// Branch or commit to check out. Defaults to the repository's default branch.
/// </summary>
[JsonConverter(typeof(CheckoutConverter))]
public record class Checkout : ModelBase
{
    public object? Value { get; } = null;

    LazyJsonElement _element;

    public JsonElement Json
    {
        get { return this._element.Get(this.Value); }
    }

    public ApiEnum<string, CheckoutType> Type
    {
        get
        {
            return this.Value switch
            {
                BetaManagedAgentsBranchCheckout _ => CheckoutType.Branch,
                BetaManagedAgentsCommitCheckout _ => CheckoutType.Commit,
                _ => WrappedJsonSerializer.GetNotNullClassProperty<ApiEnum<string, CheckoutType>>(
                    this.Json,
                    "type"
                ),
            };
        }
    }

    public Checkout(BetaManagedAgentsBranchCheckout value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Checkout(BetaManagedAgentsCommitCheckout value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Checkout(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsBranchCheckout"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsBranch(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsBranchCheckout`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsBranch(
        [NotNullWhen(true)] out BetaManagedAgentsBranchCheckout? value
    )
    {
        value = this.Value as BetaManagedAgentsBranchCheckout;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BetaManagedAgentsCommitCheckout"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBetaManagedAgentsCommit(out var value)) {
    ///     // `value` is of type `BetaManagedAgentsCommitCheckout`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBetaManagedAgentsCommit(
        [NotNullWhen(true)] out BetaManagedAgentsCommitCheckout? value
    )
    {
        value = this.Value as BetaManagedAgentsCommitCheckout;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (BetaManagedAgentsBranchCheckout value) =&gt; {...},
    ///     (BetaManagedAgentsCommitCheckout value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<BetaManagedAgentsBranchCheckout> betaManagedAgentsBranch,
        Action<BetaManagedAgentsCommitCheckout> betaManagedAgentsCommit
    )
    {
        switch (this.Value)
        {
            case BetaManagedAgentsBranchCheckout value:
                betaManagedAgentsBranch(value);
                break;
            case BetaManagedAgentsCommitCheckout value:
                betaManagedAgentsCommit(value);
                break;
            default:
                throw new AnthropicInvalidDataException(
                    "Data did not match any variant of Checkout"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (BetaManagedAgentsBranchCheckout value) =&gt; {...},
    ///     (BetaManagedAgentsCommitCheckout value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<BetaManagedAgentsBranchCheckout, T> betaManagedAgentsBranch,
        Func<BetaManagedAgentsCommitCheckout, T> betaManagedAgentsCommit
    )
    {
        return this.Value switch
        {
            BetaManagedAgentsBranchCheckout value => betaManagedAgentsBranch(value),
            BetaManagedAgentsCommitCheckout value => betaManagedAgentsCommit(value),
            _ => throw new AnthropicInvalidDataException(
                "Data did not match any variant of Checkout"
            ),
        };
    }

    public static implicit operator Checkout(BetaManagedAgentsBranchCheckout value) => new(value);

    public static implicit operator Checkout(BetaManagedAgentsCommitCheckout value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="AnthropicInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new AnthropicInvalidDataException("Data did not match any variant of Checkout");
        }
        this.Switch(
            (betaManagedAgentsBranch) => betaManagedAgentsBranch.Validate(),
            (betaManagedAgentsCommit) => betaManagedAgentsCommit.Validate()
        );
    }

    public virtual bool Equals(Checkout? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    internal override bool OwnsJson() => this._element.OwnsJson(this.Value);

    internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options) =>
        this._element.WriteTo(this.Value, writer, options);

    int VariantIndex()
    {
        return this.Value switch
        {
            BetaManagedAgentsBranchCheckout _ => 0,
            BetaManagedAgentsCommitCheckout _ => 1,
            _ => -1,
        };
    }
}

sealed class CheckoutConverter : JsonConverter<Checkout?>
{
    public override Checkout? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "branch":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsBranchCheckout>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "commit":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<BetaManagedAgentsCommitCheckout>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new Checkout(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        Checkout? value,
        JsonSerializerOptions options
    )
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        value.WriteTo(writer, options);
    }
}

[JsonConverter(typeof(CheckoutTypeConverter))]
public enum CheckoutType
{
    Branch = 0,
    Commit = 1,
}

sealed class CheckoutTypeConverter : JsonConverter<CheckoutType>
{
    public override CheckoutType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "branch" => CheckoutType.Branch,
            "commit" => CheckoutType.Commit,
            _ => (CheckoutType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutType.Branch => "branch",
                CheckoutType.Commit => "commit",
                _ => throw new AnthropicInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

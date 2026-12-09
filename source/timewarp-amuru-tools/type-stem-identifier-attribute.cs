#region Purpose
// Reasoned opt-out from TWA0023 (type-stem identifier) for a public name this package keeps.
#endregion

#region Design
// TimeWarp.SourceGenerators matches TWA0023's opt-out attribute by simple name, so this internal
// copy works without a package reference to TimeWarp.Architecture.Attributes. The analyzer honors
// it only when the reason is non-empty. It marks shipped public names (public properties and the
// parameters of public methods) that consumers already bind to, so the type-stem cleanup does not
// break source that uses named arguments or these members.
#endregion

namespace TimeWarp.Amuru;

[AttributeUsage(
  AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter,
  AllowMultiple = false,
  Inherited = false)]
internal sealed class TypeStemIdentifierAttribute : Attribute
{
  public TypeStemIdentifierAttribute(string reason)
  {
    Reason = reason;
  }

  public string Reason { get; }
}

namespace TimeWarp.Amuru.Analyzers;

#region Purpose
// Reports Shell.Builder and Shell.Run calls on dotnet, gh, or git where a typed Amuru builder exists.
#endregion

#region Design
// The trigger is an invocation of TimeWarp.Amuru.Shell.Builder or Shell.Run whose executable
// argument is a compile-time constant. A non-constant executable is never reported: the analyzer
// cannot know what runs.
//
// The arguments come from every WithArguments call on the same fluent chain, in order
// (ShellBuilder.WithArguments appends), or from the arguments array (Shell.Run). Each element is a
// ShellArgument: a constant, or a non-constant with its known literal start and end (plus its
// variable name when it is a plain reference, and the final hole's name for `{head}/{name}`, which
// SetUpstreamAsync's row compares). A spread or
// an array that is not written out ends the read. The list is complete only when nothing can add
// to it later: every array was written out and, for Shell.Builder, the chain ends in a call that
// does not return ShellBuilder (Build(), CaptureAsync(), ...). A builder stored in a variable and
// given arguments later reads as incomplete, so dotnet gets the generic AMURU0001 message.
//
// dotnet reads only the leading constants. A table row gives AMURU0001 naming the builder. A verb the table knows with a sub-verb it
// does not recognize gives AMURU0001 with DotNet.Builder(). An unreadable verb gets generic AMURU0001.
// A DLL first argument counts as exec. A known-gap SDK verb or
// an unknown verb (most likely a local tool) gives AMURU0002. A `.cs` first argument is a
// file-based app run and maps to DotNet.Run().WithFile().
// gh (task 152): only a GhRows match reports, as AMURU0001 naming the Gh builder. A gh command no
// row covers, or one whose first two arguments are not constants, is left alone.
// git: only a complete argument list that has exactly the shape a Git helper runs reports, as
// AMURU0003 (info). Every other git call is left alone (GitHelperTable).
// - ReadChain: Walks up the fluent chain from Shell.Builder(...) and appends the arguments of every.
//   ShellBuilder.WithArguments call. Returns true when the list is complete.
// - ReadChain: A chain that still yields a ShellBuilder can be given more arguments later.
// - AppendArguments: Appends the elements of a written-out array. Returns false when the array is not
//   written out or holds a spread, which leaves the argument list incomplete.
// - ReferenceName: The name of a plain local, parameter, field or property reference, otherwise null. Two
//   arguments with the same name read the same value.
// - SlashTail: For an interpolation {head}/{name} with a non-empty head and no alignment or format on the
//   final hole: the final hole's reference name. Otherwise null.
// - KnownPrefix: The literal text a string expression starts with: the first part of an interpolated
//   string, or the left operand of a concatenation. Empty when not known.
// - KnownSuffix: The literal text a string expression ends with. Empty when not known.
#endregion

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ShellBuilderAnalyzer : DiagnosticAnalyzer
{
  public const string DotNetBuilderId = "AMURU0001";

  public const string DotNetGapId = "AMURU0002";

  public const string GitHelperId = "AMURU0003";

  private const string BuilderFallback = "DotNet.Builder() until a typed builder exists";
  private const string Category = "Usage";
  private const string ToolsPackage = "TimeWarp.Amuru.Tools";
  private const string HelpLink = "https://github.com/TimeWarpEngineering/timewarp-amuru#analyzers";
  private const string ShellNamespace = "TimeWarp.Amuru";

  private static readonly DiagnosticDescriptor DotNetBuilderRuleDiagnosticDescriptor = new(
    DotNetBuilderId,
    "Use the typed DotNet or Gh builder",
    "Use {0} (" + ToolsPackage + ") instead of {1}{2}",
    Category,
    DiagnosticSeverity.Error,
    isEnabledByDefault: true,
    description: "The typed DotNet and Gh builders carry telemetry (build tags, gh spans), TRACEPARENT propagation, and argument validation. A raw Shell call on dotnet or gh bypasses all of it.",
    helpLinkUri: HelpLink);

  private static readonly DiagnosticDescriptor DotNetGapRuleDiagnosticDescriptor = new(
    DotNetGapId,
    "dotnet verb has no typed builder",
    "{0} with \"{1}\" has no typed builder: {2}",
    Category,
    DiagnosticSeverity.Warning,
    isEnabledByDefault: true,
    description: "Use " + BuilderFallback + ". File a task in timewarp-amuru for one.",
    helpLinkUri: HelpLink);

  private static readonly DiagnosticDescriptor GitHelperRuleDiagnosticDescriptor = new(
    GitHelperId,
    "Use the typed Git helper",
    "Use {0} (" + ToolsPackage + ") instead of {1} with \"{2}\"",
    Category,
    DiagnosticSeverity.Info,
    isEnabledByDefault: true,
    description: "A typed Git helper performs this git command. Raise this rule per repository in .editorconfig.",
    helpLinkUri: HelpLink);

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
    [DotNetBuilderRuleDiagnosticDescriptor, DotNetGapRuleDiagnosticDescriptor, GitHelperRuleDiagnosticDescriptor];

  public override void Initialize(AnalysisContext context)
  {
    if (context is null)
    {
      throw new ArgumentNullException(nameof(context));
    }

    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterOperationAction(AnalyzeInvocation, OperationKind.Invocation);
  }

  private static void AnalyzeInvocation(OperationAnalysisContext operationAnalysisContext)
  {
    var invocationOperation = (IInvocationOperation)operationAnalysisContext.Operation;
    IMethodSymbol methodSymbol = invocationOperation.TargetMethod;
    if (!IsShellEntry(methodSymbol))
    {
      return;
    }

    string? executable = ConstantString(ArgumentFor(invocationOperation, 0));
    if (executable is null)
    {
      return;
    }

    string call = $"Shell.{methodSymbol.Name}(\"{executable}\")";
    List<ShellArgument> arguments = [];
    bool complete = methodSymbol.Name == "Run"
      ? AppendArguments(ArgumentFor(invocationOperation, 1), arguments)
      : ReadChain(invocationOperation, arguments);

    string tool = ToolName(executable);
    if (string.Equals(tool, "dotnet", StringComparison.OrdinalIgnoreCase))
    {
      ReportDotNet(operationAnalysisContext, invocationOperation, call, LeadingConstants(arguments));
    }
    else if (string.Equals(tool, "gh", StringComparison.OrdinalIgnoreCase))
    {
      TypedBuilderRow? typedBuilderRow = TypedBuilderTable.FindAtSecond(TypedBuilderTable.GhRows, LeadingConstants(arguments));
      if (typedBuilderRow is not null)
      {
        operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(
          DotNetBuilderRuleDiagnosticDescriptor,
          invocationOperation.Syntax.GetLocation(),
          typedBuilderRow.Replacement,
          call,
          $" with \"{Describe(typedBuilderRow)}\""));
      }
    }
    else if (string.Equals(tool, "git", StringComparison.OrdinalIgnoreCase) && complete)
    {
      GitHelperRow? gitHelperRow = GitHelperTable.Find(arguments);
      if (gitHelperRow is not null)
      {
        operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(
          GitHelperRuleDiagnosticDescriptor,
          invocationOperation.Syntax.GetLocation(),
          gitHelperRow.Replacement,
          call,
          gitHelperRow.Label));
      }
    }
  }

  private static void ReportDotNet(
    OperationAnalysisContext operationAnalysisContext,
    IInvocationOperation invocationOperation,
    string call,
    List<string> arguments)
  {
    Location location = invocationOperation.Syntax.GetLocation();
    if (arguments.Count == 0)
    {
      operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(DotNetBuilderRuleDiagnosticDescriptor, location, "the DotNet.* builders", call, string.Empty));
      return;
    }

    string verb = arguments[0];
    TypedBuilderRow? typedBuilderRow = TypedBuilderTable.Find(TypedBuilderTable.DotNetRows, arguments);
    if (typedBuilderRow is not null)
    {
      operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(DotNetBuilderRuleDiagnosticDescriptor, location, typedBuilderRow.Replacement, call, $" with \"{Describe(typedBuilderRow)}\""));
      return;
    }

    if (verb.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
    {
      operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(DotNetBuilderRuleDiagnosticDescriptor, location, "DotNet.Run().WithFile()", call, $" with \"{verb}\""));
      return;
    }

    if (TypedBuilderTable.HasVerb(TypedBuilderTable.DotNetRows, verb))
    {
      operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(DotNetBuilderRuleDiagnosticDescriptor, location, BuilderFallback, call, $" with \"{verb}\""));
      return;
    }

    if (verb.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
    {
      verb = "exec";
    }

    const string gapAdvice = "use " + BuilderFallback + " and file a task in timewarp-amuru for one";
    string advice = TypedBuilderTable.IsDotNetGap(verb)
      ? gapAdvice
      : $"for a local tool use DotNet.Tool().Run(\"{verb}\") ({ToolsPackage}), otherwise {gapAdvice}";
    operationAnalysisContext.ReportDiagnostic(Diagnostic.Create(DotNetGapRuleDiagnosticDescriptor, location, call, verb, advice));
  }

  private static string Describe(TypedBuilderRow typedBuilderRow) =>
    typedBuilderRow.SubVerb is null ? typedBuilderRow.Verb : $"{typedBuilderRow.Verb} {typedBuilderRow.SubVerb}";

  private static bool IsShellEntry(IMethodSymbol methodSymbol)
  {
    if (!methodSymbol.IsStatic || methodSymbol.Name is not ("Builder" or "Run") || methodSymbol.Parameters.Length == 0)
    {
      return false;
    }

    INamedTypeSymbol namedTypeSymbol = methodSymbol.ContainingType;
    return namedTypeSymbol.Name == "Shell" &&
      namedTypeSymbol.ContainingType is null &&
      namedTypeSymbol.ContainingNamespace.ToDisplayString() == ShellNamespace &&
      methodSymbol.Parameters[0].Type.SpecialType == SpecialType.System_String;
  }

  private static string ToolName(string executable)
  {
    int slash = Math.Max(executable.LastIndexOf('/'), executable.LastIndexOf('\\'));
    string name = slash >= 0 ? executable.Substring(slash + 1) : executable;
    if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
    {
      name = name.Substring(0, name.Length - 4);
    }

    return name;
  }

  private static IOperation? ArgumentFor(IInvocationOperation invocationOperation, int ordinal)
  {
    foreach (IArgumentOperation argumentOperation in invocationOperation.Arguments)
    {
      if (argumentOperation.Parameter?.Ordinal == ordinal)
      {
        return argumentOperation.Value;
      }
    }

    return null;
  }

  private static bool ReadChain(IInvocationOperation builderInvocationOperation, List<ShellArgument> arguments)
  {
    bool complete = true;
    IOperation currentOperation = builderInvocationOperation;
    while (currentOperation.Parent is IInvocationOperation nextInvocationOperation && ReferenceEquals(Unwrap(nextInvocationOperation.Instance), currentOperation))
    {
      if (complete && nextInvocationOperation.TargetMethod.Name == "WithArguments" && nextInvocationOperation.TargetMethod.ContainingType.Name == "ShellBuilder")
      {
        complete = AppendArguments(ArgumentFor(nextInvocationOperation, 0), arguments);
      }

      currentOperation = nextInvocationOperation;
    }

    return complete && currentOperation.Type?.Name != "ShellBuilder";
  }

  private static bool AppendArguments(IOperation? operation, List<ShellArgument> arguments)
  {
    IOperation? unwrappedOperation = Unwrap(operation);
    ImmutableArray<IOperation> elements;
    if (unwrappedOperation is IArrayCreationOperation { Initializer: { } arrayInitializerOperation })
    {
      elements = arrayInitializerOperation.ElementValues;
    }
    else if (unwrappedOperation is ICollectionExpressionOperation collectionExpressionOperation)
    {
      elements = collectionExpressionOperation.Elements;
    }
    else
    {
      return false;
    }

    foreach (IOperation elementOperation in elements)
    {
      if (elementOperation is ISpreadOperation)
      {
        return false;
      }

      arguments.Add(ReadArgument(elementOperation));
    }

    return true;
  }

  private static List<string> LeadingConstants(List<ShellArgument> arguments)
  {
    List<string> result = [];
    foreach (ShellArgument shellArgument in arguments)
    {
      if (shellArgument.Text is null)
      {
        break;
      }

      result.Add(shellArgument.Text);
    }

    return result;
  }

  private static ShellArgument ReadArgument(IOperation elementOperation)
  {
    string? text = ConstantString(elementOperation);
    return text is not null
      ? ShellArgument.Constant(text)
      : ShellArgument.Computed(KnownPrefix(elementOperation), KnownSuffix(elementOperation), ReferenceName(elementOperation), SlashTail(elementOperation));
  }

  private static string? ReferenceName(IOperation? operation) =>
    Unwrap(operation) switch
    {
      ILocalReferenceOperation localReferenceOperation => localReferenceOperation.Syntax.ToString(),
      IParameterReferenceOperation parameterReferenceOperation => parameterReferenceOperation.Syntax.ToString(),
      IFieldReferenceOperation fieldReferenceOperation => fieldReferenceOperation.Syntax.ToString(),
      IPropertyReferenceOperation { Arguments.Length: 0 } propertyReferenceOperation => propertyReferenceOperation.Syntax.ToString(),
      _ => null,
    };

  private static string? SlashTail(IOperation? operation)
  {
    if (Unwrap(operation) is not IInterpolatedStringOperation interpolatedStringOperation || interpolatedStringOperation.Parts.Length < 2)
    {
      return null;
    }

    int count = interpolatedStringOperation.Parts.Length;
    if (interpolatedStringOperation.Parts[count - 1] is not IInterpolationOperation { Alignment: null, FormatString: null } lastInterpolationOperation ||
      interpolatedStringOperation.Parts[count - 2] is not IInterpolatedStringTextOperation separatorInterpolatedStringTextOperation)
    {
      return null;
    }

    string? text = ConstantString(separatorInterpolatedStringTextOperation.Text);
    bool headPresent = count > 2 || text?.Length > 1;
    return text is not null && text.EndsWith("/", StringComparison.Ordinal) && headPresent
      ? ReferenceName(lastInterpolationOperation.Expression)
      : null;
  }

  private static string KnownPrefix(IOperation? operation)
  {
    IOperation? unwrappedOperation = Unwrap(operation);
    string? text = ConstantString(unwrappedOperation);
    if (text is not null)
    {
      return text;
    }

    return unwrappedOperation switch
    {
      IInterpolatedStringOperation interpolatedStringOperation when interpolatedStringOperation.Parts.Length > 0 &&
        interpolatedStringOperation.Parts[0] is IInterpolatedStringTextOperation firstInterpolatedStringTextOperation => ConstantString(firstInterpolatedStringTextOperation.Text) ?? string.Empty,
      IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } binaryOperation => KnownPrefix(binaryOperation.LeftOperand),
      _ => string.Empty,
    };
  }

  private static string KnownSuffix(IOperation? operation)
  {
    IOperation? unwrappedOperation = Unwrap(operation);
    string? text = ConstantString(unwrappedOperation);
    if (text is not null)
    {
      return text;
    }

    return unwrappedOperation switch
    {
      IInterpolatedStringOperation interpolatedStringOperation when interpolatedStringOperation.Parts.Length > 0 &&
        interpolatedStringOperation.Parts[interpolatedStringOperation.Parts.Length - 1] is IInterpolatedStringTextOperation lastInterpolatedStringTextOperation => ConstantString(lastInterpolatedStringTextOperation.Text) ?? string.Empty,
      IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } binaryOperation => KnownSuffix(binaryOperation.RightOperand),
      _ => string.Empty,
    };
  }

  private static string? ConstantString(IOperation? operation)
  {
    IOperation? unwrappedOperation = Unwrap(operation);
    return unwrappedOperation is not null && unwrappedOperation.ConstantValue.HasValue && unwrappedOperation.ConstantValue.Value is string text
      ? text
      : null;
  }

  private static IOperation? Unwrap(IOperation? operation)
  {
    while (operation is IConversionOperation conversionOperation && conversionOperation.IsImplicit)
    {
      operation = conversionOperation.Operand;
    }

    return operation;
  }
}

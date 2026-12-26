#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for FzfBuilder layout options - validates height, layout, border settings
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: FzfBuilder (the builder class)
// Action: WithLayout (layout-related methods: WithHeight, WithLayout, WithBorder, etc.)
// Tests verify layout flags are added correctly
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace FzfBuilder_
{
  [TestTag("FzfCommand")]
  public class WithLayout_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WithLayout_Given_>();

    public static async Task HeightLayoutBorder_Should_AddFlags()
    {
      string command = Fzf.Builder()
        .WithHeight(50)
        .WithLayout("reverse")
        .WithBorder()
        .FromInput("option1", "option2", "option3")
        .Build()
        .ToCommandString();

      command.ShouldBe(
        "fzf --height=50 --layout=reverse --border",
        $"Expected 'fzf --height=50 --layout=reverse --border', got '{command}'"
      );

      await Task.CompletedTask;
    }
  }
}

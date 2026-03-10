namespace ProfileMod.Utils;

public static class UIInputGuard
{
  public static bool IsTypingInUI { get; private set; }
    
  internal static void SetTyping(bool value)
  {
    IsTypingInUI = value;
  }
}
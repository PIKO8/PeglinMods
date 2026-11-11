using System;
using System.IO;

namespace ProfileMod.Utils;

public static class FileUtilities
{

  public static void TempReplaceWithBackup(string temp, string target, string backup)
  {
    if (!File.Exists(target))
    {
      File.Move(temp, target);
      return;
    }

    try
    {
      File.Replace(temp, target, backup, true);
    }
    catch (Exception)
    {
      File.Copy(target, backup, true);
      File.Delete(target);
      File.Move(temp, target);
    }
  }
  
}
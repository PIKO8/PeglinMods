using Peglin.OdinSerializer;
using ProfileMod.Api.Files.Type;

[assembly: RegisterFormatter(typeof(CustomSaveTypeFormatter))]

// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices
{
  using System.ComponentModel;
  [EditorBrowsable(EditorBrowsableState.Never)]
  internal static class IsExternalInit { }
}
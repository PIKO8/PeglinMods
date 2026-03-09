using System.Text;

namespace ProfileMod.Utils;

public static class IdUtils
{
  public static char ValidateIdInput(string text, int charIndex, char addedChar)
  {
    if (charIndex > 0 && IsNumberOrUnder(addedChar)) return addedChar;
    if (IsLatinLower(addedChar)) return addedChar;
    if (IsLatinUpper(addedChar)) return char.ToLower(addedChar);
    return '\0';
  }

  public static bool IsLatinLower(char c) => c is >= 'a' and <= 'z';
  public static bool IsLatinUpper(char c) => c is >= 'A' and <= 'Z';
  public static bool IsNumberOrUnder(char c) => c is >= '0' and <= '9' or '_';
  
  public static string ValidateIdFromName(string text)
  {
    if (string.IsNullOrWhiteSpace(text)) return "";

    var result = new StringBuilder();
    
    foreach (char sym in text)
    {
      // 1. Обработка пробела: превращаем в '_', если это не начало
      if (char.IsWhiteSpace(sym))
      {
        if (result.Length > 0) result.Append('_');
        continue;
      }

      // 2. Транслитерация
      string translated = Transliterate(sym);

      foreach (char c in translated)
      {
        // 3. Используем ValidateIdInput для фильтрации
        // Передаем текущую длину StringBuilder как индекс
        char validated = ValidateIdInput(result.ToString(), result.Length, c);
            
        if (validated != '\0')
        {
          result.Append(validated);
        }
      }
    }

    return result.ToString().TrimEnd('_'); // Убираем '_' в конце, если он там остался
  }

  public static string Transliterate(char c)
  {
    return char.ToLower(c) switch
    {
      'а' => "a", 'б' => "b", 'в' => "v", 'г' => "g", 'д' => "d",
      'е' => "e", 'ё' => "yo", 'ж' => "zh", 'з' => "z", 'и' => "i",
      'й' => "j", 'к' => "k", 'л' => "l", 'м' => "m", 'н' => "n",
      'о' => "o", 'п' => "p", 'р' => "r", 'с' => "s", 'т' => "t",
      'у' => "u", 'ф' => "f", 'х' => "h", 'ц' => "c", 'ч' => "ch",
      'ш' => "sh", 'щ' => "shch", 'ы' => "y", 'э' => "e", 'ю' => "yu",
      'я' => "ya", 'ь' => "", 'ъ' => "",
      _ => c.ToString()
    };
  }

  
}
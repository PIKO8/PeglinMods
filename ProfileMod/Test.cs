using System;
using System.Collections.Generic;

namespace ProfileMod;

public class Test
{
  string some = "some";

  void TestMethod()
  {
    var list = new List<string> { some, "other" };
    var i = new Random().Next(0, list.Count);
    var i2 = new Random().Next(0, 100);
    var s = list[i];
    if (s == "some" && i2 == 1000)
    {
      System.Console.WriteLine("Some string");
    }
    else
    {
      System.Console.WriteLine("Other string");
    }

    Test.TestMethod2(true, 1000, 1.1D, "test");
    this.TestMethod3(Test.TestMethod2);
  }

  private void TestMethod3(Action<bool, long, double, string> testMethod2)
  {
  }

  static void TestMethod2(bool b, long num, double d, string s)
  {
  }
}
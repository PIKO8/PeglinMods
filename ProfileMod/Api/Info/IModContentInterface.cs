namespace ProfileMod.Api.Info;

public interface IModContentInterface
{
  // TODO на отображение всего добавленного контента (занимается не каждый плагин а библиотека)
}

public class CombinationContentInterface(params IModContentInterface[] interfaces) : IModContentInterface
{
  private readonly IModContentInterface[] _interfaces = interfaces;
  // TODO Этот класс если будет несколько библиотек добавляющих разные типы контента (например одна добавляет достижения а другая релики)
}
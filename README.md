# Homework 5 — Level 3

## Відповіді

### 1. NuGet і вразливості

`Humanizer.Core` з'явився автоматично, тому що `Humanizer.Core.uk` залежить від нього. Це транзитивна залежність.

Для `Newtonsoft.Json 12.0.3` рівень небезпеки був **High**. Команда `dotnet package update --vulnerable` оновила його до версії **13.0.1**, після чого пакет було видалено.

### 2. Винятки та колекції

- `throw;` зберігає початковий StackTrace.
- `throw ex;` змінює StackTrace, через що з'являється попередження **CA2200**.
- `FormatException` обгортається в `InvalidOperationException`, щоб додати інформацію про некоректний запис, а початкову помилку зберегти в `InnerException`.
- Для `withinLimit` створюється копія `allUsers`, щоб `ExceptWith` не змінював початкову множину користувачів.

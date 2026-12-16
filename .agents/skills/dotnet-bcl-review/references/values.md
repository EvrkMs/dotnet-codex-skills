# Текст, числа, даты и идентификаторы

## Строки и форматы

| Потребность | Что взять | Где ошибаются |
|---|---|---|
| Сравнение ключей внутри программы | `string.Equals(a, b, StringComparison.Ordinal)` | Правило регистра должен задать контракт. Для нечувствительных ключей используй OrdinalIgnoreCase и соответствующий StringComparer у словаря |
| Поиск суффикса, префикса, фрагмента | `EndsWith`, `StartsWith`, `Contains` с явным StringComparison | Не создавай два временных результата ToLower. Лингвистическое сравнение и сравнение кодовых единиц дают разные ответы |
| Сортировка для человека | `StringComparer.Create(culture, ignoreCase)` | Текущая культура фонового процесса может отличаться от языка пользователя |
| Числа внутри названий | `CompareInfo.Compare` с `CompareOptions.NumericOrdering` | Для числовой версии или цены разбери поля. Сортировка текста не валидирует формат |
| Значение отсутствует | `IsNullOrEmpty` или `IsNullOrWhiteSpace` | Пробелы могут быть частью значения. Не вызывай Trim автоматически во всех DTO |
| Один разделитель | `IndexOf`, проверка -1, срезы span | Уточни смысл пустой левой части и второго разделителя |
| Короткий список значений | `Split` и `StringSplitOptions.TrimEntries` | RemoveEmptyEntries теряет позицию пустого поля. Форматы с кавычками и экранированием требуют полноценного разбора |
| Разбор без массива строк | `MemoryExtensions.Split` по диапазонам для ReadOnlySpan<char> | Представления живут в пределах допустимого срока исходного буфера |
| Постоянный набор разделителей | `SearchValues.Create` и `IndexOfAny` | Переиспользуй подготовленный набор. Для одного символа обычно достаточно IndexOf |
| Строка из нескольких значений | Интерполяция, `string.Concat`, `string.Join` | Для машинного формата задай культуру через `string.Create(CultureInfo.InvariantCulture, …)` |
| Накопление в цикле | `StringBuilder.Append`, `AppendJoin` | Для вывода прямо в поток рассмотри TextWriter. Финальный ToString создаёт строку |
| Запись в готовый буфер | `TryFormat`, `Span<char>.TryWrite` | Проверяй успех и используй только заполненную часть. Не отбрасывай хвост при нехватке места |
| Часто используемый постоянный шаблон | `GeneratedRegex` | Для динамического шаблона учитывай цену подготовки. Для недоверенного ввода ограничивай объём и время. NonBacktracking поддерживает не все конструкции |

### Unicode и байты

- `string.Length` считает кодовые единицы UTF-16. `EnumerateRunes` читает скалярные значения. Для видимых пользователю элементов выбирай `StringInfo.GetTextElementEnumerator`. Даже один эмодзи может состоять из нескольких Rune.
- Для сравнения канонически эквивалентных написаний заранее договорись о `Normalize(NormalizationForm.FormC)`. Нормализация не делает все визуально похожие символы одинаковыми. Для подписанных данных сохраняй исходные байты.
- `Encoding.UTF8.GetByteCount` определяет размер в байтах. `GetBytes` и `GetString` подходят для полного блока. Для нескольких чтений используй один `Decoder.Convert`, иначе многобайтовый символ на границе частей может испортиться. Для протокола с запретом ошибок выбери `new UTF8Encoding(false, true)`.
- Для постоянного UTF-8 маркера пригоден литерал `"OK"u8`. Для шестнадцатеричного представления есть `Convert.ToHexString` и `FromHexString`. Для Base64 используй `Convert.ToBase64String` и `TryFromBase64String`. Для URL-алфавита есть `System.Buffers.Text.Base64Url`. Выбор задаёт протокол.

## Числа

| Смысл | API | Проверки |
|---|---|---|
| Внешний идентификатор из цифр | `int.TryParse` с NumberStyles.None и InvariantCulture | Знак, пробелы, переполнение, пустой ввод. Если ведущие нули важны, оставь строку |
| Десятичное значение | `decimal.TryParse` с явными NumberStyles и CultureInfo | Допустимая шкала, валюта и момент округления задаются предметной областью. `decimal.Round` вызывай с выбранным MidpointRounding |
| Физическая величина | `double.TryParse` и `double.IsFinite` | Успех разбора не исключает бесконечность и NaN. Допуск сравнения задаётся единицами измерения |
| Размер или смещение | `checked(count * size)` | Также проверь верхнюю границу до выделения. `Math.Clamp` годится только когда контракт разрешает усечение |
| Большое целое | `BigInteger` | Ограничь длину входа. Для типового диапазона удобнее long или Int128 |
| Общий парсер | `IParsable<TSelf>`, `ISpanParsable<TSelf>` | Точный формат даты или кода всё равно проверяется отдельным правилом |
| Общая числовая операция | `INumber<TSelf>`, `CreateChecked` | `CreateSaturating` и `CreateTruncating` выбирай только при явном требовании такого преобразования |
| Биты | `BitOperations.PopCount`, `LeadingZeroCount`, `IsPow2` | Договорись о разрядности и обработке нуля |
| Случайная выборка | `Random.Shared.Next`, `Shuffle`, `GetItems` | GetItems допускает повторы. Shuffle меняет вход. Для воспроизводимого теста передавай свой генератор и контролируй версию среды |

## Время

| Вопрос | Выбор | Дополнительные условия |
|---|---|---|
| Когда произошло событие? | `DateTimeOffset`, `TimeProvider.GetUtcNow` | Храни момент в UTC. Смещение не определяет часовую зону и её будущие правила |
| Какой рабочий день у клуба? | `TimeZoneInfo.ConvertTime` в зону клуба, затем `DateOnly.FromDateTime` | Для смены, переходящей через полночь, нужна явная граница дня. Не используй дату сервера |
| Повторять каждый день в 02:30 | `TimeOnly`, дата, идентификатор зоны | Через `IsInvalidTime` и `IsAmbiguousTime` различай пропуск и повтор локального времени. Задай правило и тесты |
| Сколько длился вызов? | `Stopwatch.GetTimestamp` и `GetElapsedTime` либо пара методов TimeProvider | Не вычитай настенные часы при коррекции системного времени |
| Проверить истечение срока | Один `now` от TimeProvider, интервал `[start, end)` | Тестируй ровно end. Одинаковое время в двух проверках не гарантирует порядок событий |
| Время в сообщении | `DateTimeOffset.TryParseExact` и формат O при строгом round-trip | Если протокол допускает несколько форматов, укажи набор. Для Unix-времени не смешивай FromUnixTimeSeconds и FromUnixTimeMilliseconds |
| Отчёт по неделям | `ISOWeek.GetYear` и `GetWeekOfYear` | Первые дни января могут относиться к последней неделе предыдущего ISO-года |

## Ключи и значения

`Guid.TryParseExact(text, "D", out …)` фиксирует форму записи. `Guid.NewGuid` подходит для обычного случайного идентификатора. `Guid.CreateVersion7` включает время. Если нужна строгая последовательность, назначь отдельный номер и проверь порядок в хранилище. `HashCode.Combine` служит для хеш-таблиц в процессе. Не сохраняй его как постоянный ключ между перезапусками.

Справка по [строкам](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-strings), [регулярным выражениям](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-regex), [датам](https://learn.microsoft.com/en-us/dotnet/standard/datetime/choosing-between-datetime), [общей математике](https://learn.microsoft.com/dotnet/standard/generics/math) и [дополнениям библиотек .NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/libraries).

# Алгоритмы и анализ сложности

[English](README.md) · **Русский**

Здесь я собрал реализации алгоритмов и структур данных на C# и 29 задач из трёх домашних работ по курсу «Алгоритмы и анализ сложности». Для проверки решений есть тесты, для измерения времени выполнения — бенчмарки на BenchmarkDotNet.

## По одной задаче из каждой работы

| Работа | Задача | Проверка |
| --- | --- | --- |
| [№ 1 · 9 задач](Homework1/) | [Проверить, задаёт ли массив минимальную двоичную кучу](Homework1/Tasks/Task25.cs) | [Тесты](Homework1/Tests/Task25Tests.cs) · [Замер](Homework1/Benchmarks/Task25Benchmark.cs) · [Отчёт (DOCX)](docs/Homework1.docx) |
| [№ 2 · 10 задач](Homework2/) | [Объединять капиталы попарно с помощью очереди с приоритетом](Homework2/Tasks/Task2.cs) | [Тесты](Homework2/Tests/Task2Tests.cs) · [Замер](Homework2/Benchmarks/Task2Benchmark.cs) · [Отчёт (DOCX)](docs/Homework2.docx) |
| [№ 3 · 10 задач](Homework3/) | [Упорядочить участников так, чтобы родители шли раньше детей](Homework3/Tasks/Task32.cs) | [Тесты](Homework3/Tests/Task32Tests.cs) · [Замер](Homework3/Benchmarks/Task32Benchmark.cs) · [Отчёт (DOCX)](docs/Homework3.docx) |

У всех трёх работ одинаковая структура. В [Tasks](Homework1/Tasks) лежат решения, в [TestCases](Homework1/TestCases) — входные данные, в [Tests](Homework1/Tests) — тесты, в [Benchmarks](Homework1/Benchmarks) — замеры производительности.

### Почему проверка кучи занимает O(n)

В массиве `[1, 3, 2, 7, 5]` достаточно проверить два элемента. Корень `1` не больше своих детей `3` и `2`, а `3` не больше `7` и `5`. Остальные элементы — листья. Если заменить `5` на `2`, проверка остановится на паре `3 > 2`.

Метод [Solve(int\[\])](Homework1/Tasks/Task25.cs) сравнивает каждого родителя максимум с двумя детьми. В худшем случае он проходит по всем родителям за **O(n)** времени и использует **O(1)** дополнительной памяти.

## Реализации на C#

- **Сортировки** — [MergeSort](Algorithms/Algorithms/Sorters/MergeSort.cs) · [QuickSortInPlace](Algorithms/Algorithms/Sorters/QuickSortInPlace.cs) · [HeapSort](Algorithms/Algorithms/Sorters/HeapSort.cs) · [CountingSort](Algorithms/Algorithms/Sorters/CountingSort.cs) · [RadixSort](Algorithms/Algorithms/Sorters/RadixSort.cs)
- **Стек и очереди** — [Stack](Algorithms/Structures/Stack.cs) · [Queue](Algorithms/Structures/Queue.cs) · [PriorityQueue](Algorithms/Structures/PriorityQueue.cs)
- **Дерево поиска и куча** — [Bst](Algorithms/Structures/Bst.cs) · [BinaryHeap](Algorithms/Structures/BinaryHeap.cs)
- **Хеширование** — [HashSet](Algorithms/Structures/HashSet.cs) · [HashTableChaining](Algorithms/Structures/HashTableChaining.cs)
- **Графы** — [обходы в ширину и глубину, матрица смежности](Algorithms/Structures/Graph.cs)

## Сборка и тесты

Установите .NET 10 SDK и выполните команды из корня репозитория.

```sh
dotnet build AlgorithmsAndComplexity.sln
dotnet test AlgorithmsAndComplexity.sln
```

## Замеры производительности

Для запуска замера по задаче 25 из первой работы выполните

```sh
dotnet run -c Release --project Homework1
```

В каждом проекте конкретный класс для запуска задаётся в `BenchmarkRunner.Run<T>()`. Чтобы измерить другую задачу, поменяйте тип `T` в соответствующем файле.

[Homework1/Program.cs](Homework1/Program.cs) · [Homework2/Program.cs](Homework2/Program.cs) · [Homework3/Program.cs](Homework3/Program.cs)

Для проверки только первой работы выполните `dotnet test Homework1`. Отдельный проект [Benchmark](Benchmark/) запускает замеры сортировок.
